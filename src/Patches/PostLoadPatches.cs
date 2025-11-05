using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FifthChorus.Patches
{
    // Patches that need to be applied after game data is loaded as the game hangs otherwise
    internal static class PostLoadPatches
    {
        private static Harmony _lateHarmony;

        internal static void Initialize()
        {
            _lateHarmony = new Harmony("com.prodigg.silksongtestmod.late");
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(GameManager), "SetLoadedGameData", typeof(SaveGameData), typeof(int))]
        private static void OnGameLoaded(GameManager __instance)
        {
            __instance.GetSaveStatsForSlot(PlayerData.instance.profileID, (stats, _) =>
            {
                _lateHarmony.PatchAll(typeof(LanguagePatches));
            });
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(GameManager), nameof(GameManager.ReturnToMainMenu))]
        private static System.Collections.IEnumerator OnReturnToMenu(System.Collections.IEnumerator result)
        {
            while (result.MoveNext())
                yield return result.Current;

            _lateHarmony.UnpatchSelf();
        }
    }
}
