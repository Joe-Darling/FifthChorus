using System;
using FifthChorus.Util;
using HutongGames.PlayMaker;
using UnityEngine;

namespace FifthChorus.Systems
{
    internal static class PlayerStateUtils
    {
        public static void SetMasks(int newMax)
        {
            var pd = PlayerData.instance;
            int currentMax = pd.maxHealth;

            if (newMax > currentMax)
            {
                int toAdd = newMax - currentMax;
                for (int i = 0; i < toAdd; i++)
                {
                    pd.MaxHealth();
                    pd.AddToMaxHealth(1);
                }
            }
            else if (newMax < currentMax)
            {
                int toRemove = currentMax - newMax;
                for (int i = 0; i < toRemove; i++)
                {
                    pd.maxHealth--;
                    pd.maxHealthBase--;
                    pd.health = Math.Min(pd.health, pd.maxHealth);
                }
            }

            RefreshMasks();
        }

        // Refreshes the health mask display to reflect changes in max health.
        // TODO: Fix bug where health UI stops updating properly. (Low prio as this is just a visual issue)
        public static void RefreshMasks()
        {
            Transform hudCanvas = GameCameras.instance.hudCanvasSlideOut.transform;

            GameObject health = null;
            for (int i = 0; i < hudCanvas.childCount; i++)
            {
                var child = hudCanvas.GetChild(i).gameObject;
                if (child.name == "Health") { health = child; break; }
            }
            if (health == null) return;

            // Reset low health FX anchor
            var lowFx = health.LocateMyFSM("Low Health FX");
            lowFx.FsmVariables.FindFsmGameObject("Health 1").Value.transform.localPosition =
                lowFx.FsmVariables.FindFsmVector3("H1 Initial Pos").Value;
            lowFx.SetState("Check Health");

            foreach (var fsm in health.GetComponentsInChildren<PlayMakerFSM>())
            {
                if (fsm.FsmName != "health_display") continue;

                if (fsm.gameObject.activeSelf) fsm.Fsm.OnEnable();
                else fsm.gameObject.SetActive(true);

                fsm.FsmVariables.FindFsmBool("Initialised").Value = true;
                fsm.SetState("Check Max HP");
            }
        }

        public static void SetSilk(int newMax)
        {
            var pd = PlayerData.instance;
            var hc = HeroController.instance;

            int currentMax = pd.silkMax;
            if (newMax > currentMax)
            {
                int toAdd = newMax - currentMax;
                for (int i = 0; i < toAdd; i++) hc.AddToMaxSilk(1);
            }
            else if (newMax < currentMax)
            {
                int toRemove = currentMax - newMax;
                for (int i = 0; i < toRemove; i++)
                {
                    pd.silkMax--;
                    pd.silk = Math.Min(pd.silk, pd.silkMax);
                }
            }

            RefreshSpool();
            pd.IsSilkSpoolBroken = false;
            EventRegister.SendEvent("SPOOL UNBROKEN");
        }

        public static void RefreshSpool()
        {
            SilkSpool spool = GameCameras.instance.silkSpool;
            spool.DrawSpool();
        }

        public static void DisableUpgrades()
        {
            var pd = PlayerData.instance;
            pd.ToolKitUpgrades = 0;
            pd.ToolPouchUpgrades = 0;
            pd.nailUpgrades = 0;
            PlayMakerFSM.BroadcastEvent("UPDATE NAIL DAMAGE");
        }

        public static void DisableSilkSkills()
        {
            var pd = PlayerData.instance;
            pd.hasHarpoonDash = false;
            pd.hasWalljump = false;
            pd.hasDoubleJump = false;
            pd.hasSuperJump = false;
            pd.silkRegenMax = 1;
        }

        public static void RemoveAllTools()
        {
            // This removes all tools from the crest, as auto-equipping a crest (even the one already equipped) will unequip existing tools
            var pd = PlayerData.instance;
            var crest = ToolItemManager.GetCrestByName(pd.CurrentCrestID);
            ToolItemManager.AutoEquip(crest, false, true);

            // Clear out any extra tool equips the player may have had, this doesn't update the UI unfortunately.
            // TODO: Find a way to refresh the tool equip UI after doing this. (Low prio as this is just a visual issue)
            pd.ExtraToolEquips = new FloatingCrestSlotsData();
        }
    }
}
