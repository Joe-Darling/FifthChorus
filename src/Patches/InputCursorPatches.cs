using HarmonyLib;
using FifthChorus.UI;
using UnityEngine;
using FifthChorus.Util;

namespace FifthChorus.Patches
{
    internal static class InputCursorPatches
    {
        [HarmonyPatch(typeof(InputHandler), "SetCursorEnabled")]
        internal static class Patch_SetCursorEnabled
        {
            [HarmonyPrefix]
            private static bool Prefix(ref bool isEnabled)
            {
                if (FifthChorusMenu.MenuVisible)
                {
                    isEnabled = true;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(InputHandler), "Update")]
        internal static class Patch_InputHandler_Update
        {
            [HarmonyPostfix]
            private static void Postfix()
            {
                if (FifthChorusMenu.MenuVisible)
                {
                    Cursor.visible = true;
                    Cursor.lockState = CursorLockMode.None;
                }
            }
        }
    }
}
