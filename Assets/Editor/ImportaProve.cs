using System;
using UnityEditor;

namespace Nove.Prova.Editor
{
    public sealed class ImportaProve : AssetPostprocessor
    {
        const string Cartella = "Assets/Sorgenti/Anim/Prova100STYLE/";
        bool Attacco => assetPath.StartsWith("Assets/Prova/Attacchi/",StringComparison.Ordinal)
            && assetPath.EndsWith(".fbx",StringComparison.OrdinalIgnoreCase);

        void OnPreprocessModel()
        {
            if (assetPath == "Assets/Sorgenti/Sports_Male_02.fbx")
            {
                var atleta = (ModelImporter)assetImporter;
                atleta.animationType = ModelImporterAnimationType.Human;
                atleta.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                atleta.optimizeGameObjects = false;
                atleta.importAnimation = false;
                return;
            }
            if (!Attacco && !assetPath.StartsWith(Cartella,StringComparison.Ordinal)) return;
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
            if (!Attacco && !assetPath.StartsWith(Cartella,StringComparison.Ordinal)) return;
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
                take.lockRootHeightY = !Attacco;
                take.heightFromFeet = false;
                take.keepOriginalPositionY = true;
            }
            if (takes.Length > 0) model.clipAnimations = takes;
        }
    }
}
