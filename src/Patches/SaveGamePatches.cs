using System;
using HarmonyLib;
using FifthChorus.Util;

namespace FifthChorus.Patches
{
    /// <summary>
    /// Disables GameManager.SaveGame so mod doesn't mess with actual save data and allows players to use any save file they have.
    /// </summary>
    internal static class SaveGamePatches
    {
        [HarmonyPatch(typeof(GameManager), nameof(GameManager.SaveGame),
            new Type[] { typeof(int), typeof(Action<bool>), typeof(bool), typeof(AutoSaveName) })]
        internal static class Patch_SaveGame_Nullify
        {
            [HarmonyPrefix]
            private static bool Prefix(int saveSlot, Action<bool> ogCallback, bool withAutoSave, AutoSaveName autoSaveName)
            {
                ModLog.Warn(typeof(Patch_SaveGame_Nullify),
                    $"Blocked GameManager.SaveGame(slot={saveSlot}, auto={withAutoSave}, name={autoSaveName}). " +
                    "Fifth Chorus mod keeps saves unchanged.");

                // Pretend the save succeeded
                ogCallback?.Invoke(true);

                // Skip original SaveGame
                return false;
            }
        }
    }
}
