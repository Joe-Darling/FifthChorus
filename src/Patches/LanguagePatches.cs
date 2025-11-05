using FifthChorus.Util;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamCherry.Localization;

namespace FifthChorus.Patches
{
    [HarmonyPatch(typeof(Language), nameof(Language.Get), typeof(string), typeof(string))]
    internal static class LanguagePatches
    {
        [HarmonyPostfix]
        private static void PatchText(string key, string sheetTitle, ref string __result)
        {
            ModLog.Debug(typeof(LanguagePatches), $"Language.Get called with key='{key}', sheetTitle='{sheetTitle}', original result='{__result}'");

            if (key == "SONG_GOLEM_SUPER")
            {
                var lang = Language.CurrentLanguage();
                if (lang == LanguageCode.EN)
                {
                    __result = "Fifth";
                    ModLog.Info(typeof(LanguagePatches), $"Patched SONG_GOLEM_SUPER text to '{__result}'");
                }
            }

            if (key == "ARCHITECT_MELODY_GAINED")
            {
                var lang = Language.CurrentLanguage();
                if (sheetTitle != "Under")
                {
                    return;
                }
                if (lang == LanguageCode.EN)
                {
                    __result = "<hpage>Master, in my travels I met a large construct of fine design. Shaped for song and combat both. Their craft bears your mark. Tell me, why were they made?" +
                        "<page>Chorus units, yes. Harmony, purpose, p-p-pattern. Directive demanded their creation not by choice, by code. To b-b-build as commanded, to sing for Pharloom eternal." +
                        "<page>But one failed its song, silenced by a warrior beyond the Citadel’s reach. The loss brought shame, retribution was required." +
                        "<hpage>Retribution? In what sense?" +
                        "<page>Directive: replace. Improve. The next must surpass all before it. Swift, unyielding, p-p-perfect. It would silence what the others could not." +
                        "<page>It was the...";
                }
            }
        }
    }
}
