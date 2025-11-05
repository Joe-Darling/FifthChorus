using FifthChorus.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FifthChorus.Patches.FSM
{
    internal static class FifthChorusEnvironmentPatcher
    {
        public static void TryPatch(PlayMakerFSM __instance)
        {
            try
            {
                RemoveUpdraftRegion(__instance);
            }
            catch (Exception e)
            {
                ModLog.Error(typeof(FifthChorusEnvironmentPatcher), $"Exception while patching environment FSMs: {e}");
            }
        }

        // Deactivates the Updraft Region Control GO. This forces player to pogo on bosses head in order to reach the rock.
        private static void RemoveUpdraftRegion(PlayMakerFSM __instance)
        {
            var owner = __instance?.gameObject;
            if (owner == null) return;

            if (!owner.name.Equals("Updraft Region", StringComparison.OrdinalIgnoreCase) &&
                !owner.name.Equals("Updraft Region (1)", StringComparison.OrdinalIgnoreCase)) return;
            if (!string.Equals(__instance.FsmName, "Control", StringComparison.OrdinalIgnoreCase)) return;

            ModLog.Info(typeof(FifthChorusCameraControlPatcher), $"Patching {owner.name}");
            owner.SetActive(false);
            ModLog.Info(typeof(FifthChorusCameraControlPatcher), $"Patched {owner.name}");
            return;
        }
    }
}
