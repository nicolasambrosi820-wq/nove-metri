using UnityEditor; using UnityEngine;
public static class Crea { public static void Info() { Debug.Log("NOVE ok " + Application.unityVersion + " gpu=" + SystemInfo.graphicsDeviceName + " api=" + SystemInfo.graphicsDeviceType + " compute=" + SystemInfo.supportsComputeShaders); } }
