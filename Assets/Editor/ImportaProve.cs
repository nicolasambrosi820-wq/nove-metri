using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Process = System.Diagnostics.Process;
using ProcessStartInfo = System.Diagnostics.ProcessStartInfo;

namespace Nove.Prova.Editor
{
    public sealed class ImportaProve : AssetPostprocessor
    {
        const string Cartella = "Assets/Sorgenti/Anim/Prova100STYLE/";
        static Process lavoro;
        static string uscita;

        [MenuItem("Nove Metri/Importa 100STYLE da ZIP")]
        static void Importa()
        {
            if (lavoro != null || EditorApplication.isPlayingOrWillChangePlaymode) return;
            var zip = EditorUtility.OpenFilePanel("100STYLE.zip originale", "", "zip");
            if (string.IsNullOrEmpty(zip)) return;
            string blender = @"C:\Program Files\Blender Foundation\Blender 5.0\blender.exe";
            if (!File.Exists(blender)) blender = EditorUtility.OpenFilePanel("Blender", "", "exe");
            if (string.IsNullOrEmpty(blender)) return;
            string script = Path.GetFullPath("Tools/Prova100Style.py");
            uscita = Path.GetFullPath("Library/Prova100STYLE/" + Guid.NewGuid().ToString("N"));
            var info = new ProcessStartInfo(blender,
                $"--background --factory-startup --python-exit-code 1 --python \"{script}\" -- \"{zip}\" \"{uscita}\"")
                { UseShellExecute = false, CreateNoWindow = true };
            lavoro = Process.Start(info);
            EditorApplication.update += Attendi;
            Debug.Log("Conversione in corso. Attendi il messaggio di importazione prima di premere Play.");
        }

        static void Attendi()
        {
            if (!lavoro.HasExited) return;
            EditorApplication.update -= Attendi;
            int esito = lavoro.ExitCode;
            lavoro.Dispose();
            lavoro = null;
            if (esito != 0 || !Directory.Exists(uscita))
            {
                Debug.LogError("Conversione Blender interrotta. Verifica lo ZIP originale 100STYLE.zip e lo spazio libero.");
                return;
            }
            Directory.CreateDirectory(Cartella);
            foreach (string file in Directory.GetFiles(uscita,"*.fbx"))
                File.Copy(file,Cartella + Path.GetFileName(file),true);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            foreach (var id in BancoAnimazioni.Codici)
            {
                var clip = BancoAnimazioni.Leggi(id);
                if (!clip) Debug.LogWarning("Nessuna clip Humanoid utilizzabile per " + id);
                else Debug.Log(id + " · " + clip.length.ToString("F2") + " s · " + clip.frameRate + " fps");
            }
            Debug.Log("Importazione conclusa. Apri ProvaAnimazioni e premi Play.");
        }

        void OnPreprocessModel()
        {
            if (!assetPath.StartsWith(Cartella,StringComparison.Ordinal)) return;
            var model = (ModelImporter)assetImporter;
            model.animationType = ModelImporterAnimationType.Human;
            model.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            model.importAnimation = true;
            model.animationCompression = ModelImporterAnimationCompression.Off;
            model.optimizeGameObjects = false;
            model.materialImportMode = ModelImporterMaterialImportMode.None;
        }

        void OnPreprocessAnimation()
        {
            if (!assetPath.StartsWith(Cartella,StringComparison.Ordinal)) return;
            var model = (ModelImporter)assetImporter;
            var takes = model.defaultClipAnimations;
            foreach (var take in takes)
            {
                take.loopTime = false;
                take.loopPose = false;
                take.lockRootPositionXZ = false;
                take.lockRootRotation = false;
                take.keepOriginalPositionXZ = true;
                take.keepOriginalOrientation = false;
                take.lockRootHeightY = true;
                take.heightFromFeet = false;
                take.keepOriginalPositionY = true;
            }
            if (takes.Length > 0) model.clipAnimations = takes;
        }
    }
}
