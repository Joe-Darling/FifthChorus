using FifthChorus.Util;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FifthChorus.Patches.FSM
{
    internal static class PlayMakerFSMAwakePatch
    {

        [HarmonyPostfix]
        [HarmonyPatch(typeof(PlayMakerFSM), "Awake")]
        private static void Postfix(PlayMakerFSM __instance)
        {
            var owner = __instance?.gameObject;
            if (owner != null && __instance?.FsmName != null)
            {
                ModLog.Debug(typeof(PlayMakerFSMAwakePatch), $"Found FSM: {owner.name} - {__instance.FsmName}");
            }

            FifthChorusControlPatcher.TryPatch(__instance);
            FifthChorusHeadPatcher.TryPatch(__instance);
            FifthChorusCameraControlPatcher.TryPatch(__instance);
            FifthChorusEnvironmentPatcher.TryPatch(__instance);
        }
    }
}
