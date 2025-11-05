using System.Collections;
using FifthChorus.Util;
using UnityEngine;

namespace FifthChorus.Systems
{
    public enum FifthChorusDifficulty { FreePlay, Easy, Normal, Hard }

    internal static class FifthChorusDifficultyConfig
    {
        private const string FourthChorusScene = "Bone_East_08";
        private const string FourthChorusGate = "right1";

        // snapshot of player state on first use
        public static bool firstInit = true;
        private static int baseNailUpgrades, baseToolPouchUpgrades, baseToolKitUpgrades, baseMaxHealth, baseMaxSilk, baseSilkRegen;
        private static bool baseHasDash, baseHasBrolly, baseHasWallJump, baseHasDoubleJump, baseHasSuperJump, baseHasHarpoonDash;

        public static IEnumerator TeleportToFourthChorus(FifthChorusDifficulty diff)
        {
            ModLog.Info(typeof(FifthChorusDifficultyConfig), $"Warping to Fourth Chorus (diff={diff})");

            if (firstInit)
            {
                var pd = PlayerData.instance;
                pd.ShellShards = 9999; // Give player plenty of shards so they don't run out while fighting
                baseNailUpgrades = pd.nailUpgrades;
                baseToolPouchUpgrades = pd.ToolPouchUpgrades;
                baseToolKitUpgrades = pd.ToolKitUpgrades;
                baseMaxHealth = pd.maxHealth;
                baseMaxSilk = pd.silkMax;
                baseHasDash = pd.hasDash;
                baseHasBrolly = pd.hasBrolly;
                baseHasWallJump = pd.hasWalljump;
                baseHasDoubleJump = pd.hasDoubleJump;
                baseHasSuperJump = pd.hasSuperJump;
                baseHasHarpoonDash = pd.hasHarpoonDash;
                baseSilkRegen = pd.silkRegenMax;
                firstInit = false;
            }

            SetupFourthChorusBase();

            switch (diff)
            {
                case FifthChorusDifficulty.FreePlay: SetupFreePlay(); break;
                case FifthChorusDifficulty.Easy: SetupEasy(); break;
                case FifthChorusDifficulty.Normal: SetupNormal(); break;
                case FifthChorusDifficulty.Hard: SetupHard(); break;
            }

            yield return SceneTransitionUtil.DoTransition(FourthChorusScene, FourthChorusGate);
        }

        private static void SetupFourthChorusBase()
        {
            var pd = PlayerData.instance;
            pd.defeatedSongGolem = false;
            pd.destroyedSongGolemRock = false;
            pd.encounteredSongGolem = false;
        }

        // Free Play: restore everything the player had when first opened the menu
        // TODO: If the player switch save files after fighting once, this will restore the wrong state. (Low prio, unlikely and low impact since we disable saves anyway)
        private static void SetupFreePlay()
        {
            var pd = PlayerData.instance;
            PlayerStateUtils.SetMasks(baseMaxHealth);
            PlayerStateUtils.SetSilk(baseMaxSilk);
            pd.nailUpgrades = baseNailUpgrades;
            pd.ToolPouchUpgrades = baseToolPouchUpgrades;
            pd.ToolKitUpgrades = baseToolKitUpgrades;
            pd.hasDash = baseHasDash;
            pd.hasBrolly = baseHasBrolly;
            pd.hasWalljump = baseHasWallJump;
            pd.hasDoubleJump = baseHasDoubleJump;
            pd.hasSuperJump = baseHasSuperJump;
            pd.hasHarpoonDash = baseHasHarpoonDash;
            pd.silkRegenMax = baseSilkRegen;
            

            PlayMakerFSM.BroadcastEvent("UPDATE NAIL DAMAGE");
            PlayerStateUtils.RefreshMasks();
            PlayerStateUtils.RefreshSpool();
        }

        // Easy: 7 masks, 9 silk, no upgrades
        private static void SetupEasy()
        {
            var pd = PlayerData.instance;
            pd.hasDash = true;
            pd.hasBrolly = true;

            PlayerStateUtils.SetMasks(7);
            PlayerStateUtils.SetSilk(9);
            PlayerStateUtils.DisableUpgrades();
        }

        // Normal: 6 masks, 9 silk, no upgrades, no extra silk skills
        private static void SetupNormal()
        {
            var pd = PlayerData.instance;
            pd.hasDash = true;
            pd.hasBrolly = true;

            PlayerStateUtils.SetMasks(6);
            PlayerStateUtils.SetSilk(9);
            PlayerStateUtils.DisableUpgrades();
            PlayerStateUtils.DisableSilkSkills();
        }

        // Hard: 5 masks, 9 silk, no tools, no upgrades, no extra silk skills
        private static void SetupHard()
        {
            var pd = PlayerData.instance;
            pd.hasDash = true;
            pd.hasBrolly = true;

            PlayerStateUtils.SetMasks(5);
            PlayerStateUtils.SetSilk(9);
            PlayerStateUtils.DisableUpgrades();
            PlayerStateUtils.DisableSilkSkills();
            PlayerStateUtils.RemoveAllTools();
        }
    }
}
