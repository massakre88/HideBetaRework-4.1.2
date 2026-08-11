using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace HideBetaRework.Patches
{
    // Na 4.1.2, "MenuScreen.ChangeToReconnectionAvailable(bool)" é o método
    // que controla a visibilidade do aviso de alpha (via campo público
    // "_alphaWarningGameObject") sempre que o menu principal é mostrado.
    internal class HideBetaReworkPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(MenuScreen), nameof(MenuScreen.ChangeToReconnectionAvailable));
        }

        [PatchPostfix]
        static void Postfix(MenuScreen __instance)
        {
            __instance._alphaWarningGameObject.SetActive(false);
        }
    }
}

