using HutongGames.PlayMaker.Actions;
using HutongGames.PlayMaker;
using FifthChorus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using SilksongTestMod.Actions;
using FifthChorus.Util;
using FifthChorus.Patches.FSM.Fourth_Chorus;

namespace FifthChorus.Patches.FSM
{
    internal static class FifthChorusHeadPatcher
    {
        public static void TryPatch(PlayMakerFSM __instance)
        {
            var owner = __instance?.gameObject;
            if (owner == null) return;

            if (!owner.name.StartsWith("SG_head", StringComparison.OrdinalIgnoreCase)) return;

            ModLog.Info(typeof(FifthChorusHeadPatcher), "Patching song_golem_head object");

            var healthManager = owner.GetComponent<HealthManager>();
            if (healthManager == null) return;

            healthManager.hp = 515; // Adds slightly more health to boss to extend phase 1. Original is 500.
            ModLog.Error(typeof(FifthChorusCameraControlPatcher), $"HealthManager found: Starting Health = {healthManager.hp}");

            // The boss by default has invincibilityDirection set to 4, which makes it invincible to damage from above
            // We want to activate this as otherwise the boss is vulenarble to the player pogoing on its head and avoiding all attacks
            // However, in order for the invincibilityDirection to actually apply, we need to also set IsInvincible to true
            healthManager.IsInvincible = true;
            
            ModLog.Info(typeof(FifthChorusHeadPatcher), $"Patched song_golem_head HealthManager: InvincibleFromDirection = {healthManager.InvincibleFromDirection}, IsInvincible = {healthManager.IsInvincible}");

            try
            {
                ModLog.Info(typeof(FifthChorusHeadPatcher), "Patching song_golem_head FSMs");
                var fsm = __instance.Fsm;

                // FSM Patches
                PatchFourthChorusHeadExplosionFSM(fsm);
                PatchFourthChorusHeadPhaseControl(fsm);

                FsmDebugUtils.LogAllDataInFSM(fsm);
                ModLog.Info(typeof(FifthChorusCameraControlPatcher), "Patched song_golem_head FSMs");
            }
            catch (Exception e)
            {
                ModLog.Error(typeof(FifthChorusCameraControlPatcher), $"Exception while patching FSM: {e}");
            }
        }

        // Patches the Phase Control FSM to enable the rock and walls when entering Stun 3 state.
        // This ensures they are only active during phase 4, which prevents sequence breaking.
        private static void PatchFourthChorusHeadPhaseControl(Fsm fsm)
        {
            if (!string.Equals(fsm.Name, "Phase Control", StringComparison.OrdinalIgnoreCase)) return;
            ModLog.Info(typeof(FifthChorusCameraControlPatcher), "Patching song_golem_head Control FSM");
            var rock = GameObject.Find("DropBomb Rock SG");
            var wall = GameObject.Find("explode_wall");
            var wall2 = GameObject.Find("explode_wall (1)");
            var listOfObjectsToEnable = new List<GameObject>();
            AddToEnableListIfNotNull(listOfObjectsToEnable, rock, "Rock");
            AddToEnableListIfNotNull(listOfObjectsToEnable, wall, "Wall");
            AddToEnableListIfNotNull(listOfObjectsToEnable, wall2, "Wall 2");

            var stun3State = fsm.GetState("Stun 3");

            foreach (var obj in listOfObjectsToEnable)
            {
                var enableObjectAction = new ActivateGameObject
                {
                    gameObject = new FsmOwnerDefault
                    {
                        OwnerOption = OwnerDefaultOption.SpecifyGameObject,
                        GameObject = obj
                    },
                    activate = true,
                    recursive = false,
                    resetOnExit = false,
                    everyFrame = false
                };
                var actionsList = stun3State.Actions.ToList();
                actionsList.Add(enableObjectAction);
                stun3State.Actions = actionsList.ToArray();
                ModLog.Info(typeof(FifthChorusCameraControlPatcher), $"Added ActivateGameObject action in Stun 3 state");
            }

            ModLog.Debug(typeof(FifthChorusCameraControlPatcher), $"Found rock: {rock != null}");
            ModLog.Info(typeof(FifthChorusCameraControlPatcher), "Patched song_golem_head Control FSM");
        }

        private static void AddToEnableListIfNotNull(List<GameObject> list, GameObject obj, string textForWarning)
        {
            if (obj == null)
            {
                ModLog.Warn(typeof(FifthChorusCameraControlPatcher), $"Object {textForWarning} to enable is null, skipping.");
                return;
            }
            list.Add(obj);
            obj.SetActive(false); // Start disabled
        }

        // Patches the Receive Explosion Dmg FSM to prevent the rock from insta-killing the boss and instead trigger phase 5.
        private static void PatchFourthChorusHeadExplosionFSM(Fsm fsm)
        {
            if (!string.Equals(fsm.Name, "Receive Explosion Dmg", StringComparison.OrdinalIgnoreCase)) return;

            ModLog.Info(typeof(FifthChorusCameraControlPatcher), "Patching song_golem_head Recieve Explosion Dmg FSM");

            var takeDamageState = fsm.GetState("Take Damage");
            var takeDamageAction = takeDamageState.Actions.OfType<TakeDamage>().FirstOrDefault();
            takeDamageAction.DamageDealt = 0;

            // Once the rock drops on the boss we want to set the invincibility direction back to 4 (upwards) to prevent pogoing.
            var setInvincibilityAction = new SetInvincibilityDirection
            {
                gameObject = new FsmOwnerDefault { OwnerOption = OwnerDefaultOption.UseOwner },
                invincibilityDirection = new FsmInt { Value = 4 }
            };

            // Add SetFsmInt action to move to phase 5
            var songGolemVar = fsm.Variables.GetFsmGameObject("Golem");

            var setPhase5Action = new SetFsmInt
            {
                gameObject = new FsmOwnerDefault
                {
                    OwnerOption = OwnerDefaultOption.SpecifyGameObject,
                    GameObject = songGolemVar
                },
                fsmName = "Control",
                variableName = "Phase",
                setValue = new FsmInt { Value = 5 }
            };

            // Find the Camera Control FSM in the Boss Scene to send the Lock Camera event to.
            var cameraFSM = GameObject.Find("Boss Scene")?
                .GetComponents<PlayMakerFSM>()
                .FirstOrDefault(f => f.FsmName == "Camera Control");

            ModLog.Info(typeof(FifthChorusCameraControlPatcher), $"Found Camera Control FSM: {cameraFSM != null}");

            var sendEventAction = new SendEventByName
            {
                eventTarget = new FsmEventTarget
                {
                    target = FsmEventTarget.EventTarget.FSMComponent,
                    fsmComponent = cameraFSM
                },
                sendEvent = new FsmString { Value = FifthChorusConstants.LOCK_CAMERA_VARIABLE_NAME },
                delay = new FsmFloat { Value = 0f },
                everyFrame = false
            };

            var actionsList = takeDamageState.Actions.ToList();
            actionsList.Add(setInvincibilityAction);
            actionsList.Add(setPhase5Action);
            actionsList.Add(sendEventAction);
            takeDamageState.Actions = actionsList.ToArray();

            ModLog.Info(typeof(FifthChorusCameraControlPatcher), "Patched song_golem_head Recieve Explosion Dmg FSM");
        }
    }
}
