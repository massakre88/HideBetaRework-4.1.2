using BepInEx;
using BepInEx.Logging;
using HideBetaRework.Patches;

namespace HideBetaRework
{
    [BepInPlugin("teuNome.HideBetaRework", "HideBetaRework", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static ManualLogSource LogSource;

        private void Awake() // Awake() corre uma vez quando o plugin carrega
        {
            LogSource = Logger;
            LogSource.LogInfo("HideBetaRework carregado!");

            new HideBetaReworkPatch().Enable();
            new HideVersionPatch().Enable();
            new HideGameModePatch().Enable();
            // new HideTopGlowPatch().Enable(); // opcional, ver README
        }
    }
}
