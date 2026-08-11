using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace HideBetaRework.Patches
{
    // Na 4.1.2, "PreloaderUI.Awake()" configura o campo público
    // "_alphaVersionLabel" (LocalizedText) e nunca o desativa — por isso
    // basta um Postfix aqui para o esconder assim que o ecrã carrega.
    internal class HideVersionPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(PreloaderUI), nameof(PreloaderUI.Awake));
        }

        [PatchPostfix]
        static void Postfix(PreloaderUI __instance)
        {
            __instance._alphaVersionLabel.gameObject.SetActive(false);
        }
    }
}

