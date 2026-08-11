using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace HideBetaRework.Patches
{
    // Mesmo método que o HideBetaReworkPatch — "ChangeToReconnectionAvailable"
    // também controla o botão de troca de modo de jogo (campo público
    // "_toggleGameModeButton") sempre que o menu principal é mostrado.
    internal class HideGameModePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(MenuScreen), nameof(MenuScreen.ChangeToReconnectionAvailable));
        }

        [PatchPostfix]
        static void Postfix(MenuScreen __instance)
        {
            __instance._toggleGameModeButton.gameObject.SetActive(false);
        }
    }
}

