using FifthChorus.Util;
using FifthChorus.Patches.FSM.Fourth_Chorus;
using HutongGames.PlayMaker;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FifthChorus.Patches.FSM
{
    internal class FifthChorusCameraControlPatcher
    {

        // Patches the Camera Control FSM in the Boss Scene to add transitions to the Bot Lock state after the rock drops. 
        public static void TryPatch(PlayMakerFSM __instance)
        {
            var owner = __instance?.gameObject;
            if (owner == null) return;
            if (!owner.name.StartsWith("Boss Scene", StringComparison.OrdinalIgnoreCase)) return;
            if (!string.Equals(__instance.FsmName, "Camera Control", StringComparison.OrdinalIgnoreCase)) return;
            ModLog.Info(typeof(FifthChorusCameraControlPatcher), "Patching Boss Scene Camera Control FSM");

            try
            {
                var fsm = __instance.Fsm;
                var rockLockState = fsm.GetState("Rock Lock");
                if (rockLockState == null)
                {
                    ModLog.Warn(typeof(FifthChorusCameraControlPatcher), "There was no state named Rock Lock. Aborting patch");
                    return;
                }
                // Create transition from rock lock to bot lock on Lock Camera event
                rockLockState.Transitions = rockLockState.Transitions.Append(new FsmTransition
                {
                    FsmEvent = FsmEvent.GetFsmEvent(FifthChorusConstants.LOCK_CAMERA_VARIABLE_NAME),
                    ToState = FifthChorusConstants.BOT_LOCK_VARIABLE_NAME,
                    ToFsmState = fsm.GetState(FifthChorusConstants.BOT_LOCK_VARIABLE_NAME)
                }).ToArray();

                var state1 = fsm.GetState("State 1");
                if (state1 == null)
                {
                    ModLog.Warn(typeof(FifthChorusCameraControlPatcher), "There was no state named State 1. Aborting patch");
                    return;
                }

                // Create transition from state 1 to bot lock on Lock Camera event
                state1.Transitions = state1.Transitions.Append(new FsmTransition
                {
                    FsmEvent = FsmEvent.GetFsmEvent(FifthChorusConstants.LOCK_CAMERA_VARIABLE_NAME),
                    ToState = FifthChorusConstants.BOT_LOCK_VARIABLE_NAME,
                    ToFsmState = fsm.GetState(FifthChorusConstants.BOT_LOCK_VARIABLE_NAME)
                }).ToArray();

                FsmDebugUtils.LogAllDataInFSM(fsm);
                ModLog.Info(typeof(FifthChorusCameraControlPatcher), "Patched Camera Control FSM");
            }
            catch (Exception e)
            {
                ModLog.Error(typeof(FifthChorusCameraControlPatcher), $"Exception while patching FSM: {e}");
            }
        }
    }
}
