using GenericVariableExtension;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using FifthChorus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FifthChorus.Util;
using FifthChorus.Patches.FSM.Fourth_Chorus;
using SilksongTestMod.Actions;

namespace FifthChorus.Patches.FSM
{
    internal static class FifthChorusControlPatcher
    {
        public static void TryPatch(PlayMakerFSM __instance)
        {
            var owner = __instance?.gameObject;
            if (owner == null) return;
            if (!owner.name.StartsWith("song_golem", StringComparison.OrdinalIgnoreCase)) return;
            if (!string.Equals(__instance.FsmName, "Control", StringComparison.OrdinalIgnoreCase)) return;

            ModLog.Info(typeof(FifthChorusControlPatcher), "Patching song_golem Control FSM");

            try
            {
                var fsm = __instance.Fsm;

                // Ensure Variables
                FsmUtils.EnsureVariable(fsm, typeof(FsmString), FifthChorusConstants.LAST_SLAM_VARIABLE_NAME);
                FsmUtils.EnsureVariable(fsm, typeof(FsmInt), FifthChorusConstants.AIM_SLAM_COUNT_VARIABLE_NAME);

                // Ensure Events
                FsmUtils.EnsureEvent(fsm, FifthChorusConstants.PHASE_5_EVENT_NAME);
                FsmUtils.EnsureEvent(fsm, FifthChorusConstants.LOCK_CAMERA_VARIABLE_NAME, true);

                // Create Phases
                CreatePhase5(fsm);

                // FSM State Patches
                PatchPunchState(fsm);
                PatchPhaseCheck(fsm);
                PatchPhase1(fsm);
                PatchPhase2(fsm);
                PatchPhase3(fsm);
                PatchPhase4(fsm);
                PatchHandSlamAntic(fsm);
                PatchAimSlam(fsm);
                PatchSummon2(fsm);

                FsmDebugUtils.LogAllDataInFSM(fsm);
                ModLog.Info(typeof(FifthChorusControlPatcher), "Patched song_golem Control FSM");
            }
            catch (Exception e)
            {
                ModLog.Error(typeof(FifthChorusControlPatcher), $"Exception while patching FSM: {e}");
            }
        }

        private static SendEventByName DuplicateSendEventByNameAction(SendEventByName original, FsmFloat newDelay)
        {
            return new SendEventByName
            {
                eventTarget = original.eventTarget,
                sendEvent = original.sendEvent,
                delay = newDelay,
                everyFrame = original.everyFrame
            };
        }

        // In the Punch state, duplicate each DROP event 3 times with 0 delay, and set wait time to 0.9f so that the boss animation is exactly 2 punches
        private static void PatchPunchState(Fsm fsm)
        {
            var punch = fsm.GetState("Punch");
            if (punch == null)
            {
                ModLog.Warn(typeof(FifthChorusControlPatcher), "There was no state named Punch. Aborting patch");
                return;
            }

            var sendEventByNameActions = punch.Actions.OfType<SendEventByName>()
                .Where(a => a.sendEvent.Value == "DROP").ToList();

            var newActions = new List<FsmStateAction>();
            int idx = 0;
            while (idx < punch.Actions.Length &&
                   !(punch.Actions[idx] is SendEventByName s && s.sendEvent.Value == "DROP"))
            {
                newActions.Add(punch.Actions[idx]);
                idx++;
            }

            foreach (var a in sendEventByNameActions)
            {
                newActions.Add(DuplicateSendEventByNameAction(a, 0f));
                newActions.Add(DuplicateSendEventByNameAction(a, 0f));
                newActions.Add(DuplicateSendEventByNameAction(a, 0f));
            }

            idx += sendEventByNameActions.Count;
            while (idx < punch.Actions.Length)
            {
                newActions.Add(punch.Actions[idx]);
                idx++;
            }

            punch.Actions = newActions.ToArray();

            var wait = punch.Actions.OfType<Wait>().FirstOrDefault();
            if (wait != null) wait.time = 0.9f;

            ModLog.Info(typeof(FifthChorusControlPatcher), "Successfully patched Punch state.");
        }

        private static void PatchPhaseCheck(Fsm fsm)
        {
            var s = fsm.GetState("Phase Check");
            if (s == null) { ModLog.Warn(typeof(FifthChorusControlPatcher), "There was no state named Phase Check. Aborting patch"); return; }

            // In the IntSwitch action, add case for P5
            var intSwitch = s.Actions.OfType<IntSwitch>().FirstOrDefault();
            if (intSwitch != null)
            {
                var compareTo = intSwitch.compareTo;
                Array.Resize(ref compareTo, compareTo.Length + 1);
                compareTo[compareTo.Length - 1] = 5;
                intSwitch.compareTo = compareTo;
                var sendEvent = intSwitch.sendEvent;
                Array.Resize(ref sendEvent, sendEvent.Length + 1);
                sendEvent[sendEvent.Length - 1] = FsmEvent.GetFsmEvent(FifthChorusConstants.PHASE_5_EVENT_NAME);
                intSwitch.sendEvent = sendEvent;
            }

            // Add transition from Phase Check to P5
            s.Transitions = FsmUtils.AppendTransition(
                s.Transitions,
                new FsmTransition
                {
                    FsmEvent = FsmEvent.GetFsmEvent(FifthChorusConstants.PHASE_5_EVENT_NAME),
                    ToState = FifthChorusConstants.PHASE_5_STATE_NAME,
                    ToFsmState = fsm.GetState(FifthChorusConstants.PHASE_5_STATE_NAME)
                }
            );
            ModLog.Info(typeof(FifthChorusControlPatcher), "Successfully patched Phase Check.");
        }

        // PHASE ONE: Boss opens with SLAM L, SLAM R, SLAM M in random order, then proceeds to use AIM SLAM normally
        private static void PatchPhase1(Fsm fsm)
        {
            var s = fsm.GetState("P1");
            if (s == null) { ModLog.Warn(typeof(FifthChorusControlPatcher), "There was no state named P1. Aborting patch"); return; }

            var setFloat = s.Actions.OfType<SetFloatValue>().FirstOrDefault(a => a.floatVariable.Name == "Idle Time");
            if (setFloat != null) setFloat.floatValue = 0.1f;

            var sre = s.Actions.OfType<SendRandomEventV4>().FirstOrDefault();
            if (sre != null) sre.weights = new FsmFloat[3] { 1, 0, 0 };

            ModLog.Info(typeof(FifthChorusControlPatcher), "Successfully patched Phase 1.");
        }

        // PHASE TWO: Boss begins with COAL BARRAGE, then alternates between AIM SLAM and COAL BARRAGE
        private static void PatchPhase2(Fsm fsm)
        {
            var s = fsm.GetState("P2");
            if (s == null) { ModLog.Warn(typeof(FifthChorusControlPatcher), "There was no state named P2. Aborting patch"); return; }

            var setFloat = s.Actions.OfType<SetFloatValue>().FirstOrDefault(a => a.floatVariable.Name == "Idle Time");
            if (setFloat != null) setFloat.floatValue = 0.2f;

            var sre = s.Actions.OfType<SendRandomEventV4>().FirstOrDefault();

            // Here we are exploting the SendRandomEventV4 action logic to create an alternating pattern:
            // - Set weights so that AIM SLAM and COAL BARRAGE are the only options
            // - Set eventMax and missedMax so that after 1 AIM SLAM, the next must be COAL BARRAGE, and vice versa
            // Even if the weights are 0, the event will still be chosen if all other options are exhausted due to eventMax/missedMax limits
            if (sre != null)
            {
                sre.weights = new FsmFloat[4] { 1, 0, 0f, 0f };
                sre.eventMax = new FsmInt[4] { 1, 0, 0, 1 };
                sre.missedMax = new FsmInt[4] { 1, 99, 99, 1 };
            }

            ModLog.Info(typeof(FifthChorusControlPatcher), "Successfully patched Phase 2.");
        }

        // PHASE THREE: Same as Phase Two, but Boss uses AIM SLAM twice as often as COAL BARRAGE
        private static void PatchPhase3(Fsm fsm)
        {
            var s = fsm.GetState("P3");
            if (s == null) { ModLog.Warn(typeof(FifthChorusControlPatcher), "There was no state named P3. Aborting patch"); return; }

            var setFloat = s.Actions.OfType<SetFloatValue>().FirstOrDefault(a => a.floatVariable.Name == "Idle Time");
            if (setFloat != null) setFloat.floatValue = 0.15f;

            var sre = s.Actions.OfType<SendRandomEventV4>().FirstOrDefault();
            if (sre != null)
            {
                sre.weights = new FsmFloat[4] { 1, 0, 0f, 0f };
                sre.eventMax = new FsmInt[4] { 2, 0, 0, 1 };
                sre.missedMax = new FsmInt[4] { 1, 99, 99, 2 };
            }

            ModLog.Info(typeof(FifthChorusControlPatcher), "Successfully patched Phase 3.");
        }

        // PHASE FOUR: The boss becomes completely invincible until the player drops the rock on its head. It only uses AIM SLAM since COAL BARRAGE interrupts the vertical climbing.
        // We disable the updrafts normally present in the phase, so the player must pogo on the boss to reach the rock.
        private static void PatchPhase4(Fsm fsm)
        {
            var s = fsm.GetState("P4");
            if (s == null) { ModLog.Warn(typeof(FifthChorusControlPatcher), "There was no state named P4. Aborting patch"); return; }

            var setFloat = s.Actions.OfType<SetFloatValue>().FirstOrDefault(a => a.floatVariable.Name == "Idle Time");
            if (setFloat != null) setFloat.floatValue = 0.15f;

            var sre = s.Actions.OfType<SendRandomEventV4>().FirstOrDefault();

            if (sre != null)
            {
                sre.weights = new FsmFloat[3] { 1, 0, 0f };
                sre.eventMax = new FsmInt[3] { 99, 0, 0 };
                sre.missedMax = new FsmInt[3] { 99, 99, 99 };
            }

            ModLog.Info(typeof(FifthChorusControlPatcher), "Successfully patched Phase 4.");
        }

        // PHASE FIVE: The boss alternates between AIM SLAM and COAL BARRAGE with equal frequency
        // With the added challenge of only 4 platforms do to them being destroyed in phase 4.
        private static void CreatePhase5(Fsm fsm)
        {
            var phase5State = new FsmState(fsm) { Name = FifthChorusConstants.PHASE_5_STATE_NAME };
            fsm.States = fsm.States.Append(phase5State).ToArray();

            // Set Idle Time to 0.15f
            var setFloatAction = new SetFloatValue
            {
                floatVariable = fsm.Variables.GetFsmFloat("Idle Time"),
                floatValue = 0.15f
            };

            // Set up SendRandomEventV4 action
            var sreAction = new SendRandomEventV4
            {
                events = new FsmEvent[]
                {
                    fsm.Events.FirstOrDefault(e => string.Equals(e.Name, "AIM SLAM", StringComparison.Ordinal)),
                    fsm.Events.FirstOrDefault(e => string.Equals(e.Name, "COAL BARRAGE", StringComparison.Ordinal)),
                },
                weights = new FsmFloat[] { 1, 0 },
                eventMax = new FsmInt[] { 2, 1 },
                missedMax = new FsmInt[] { 1, 1 },
                activeBool = false
            };
            phase5State.Actions = new FsmStateAction[] { setFloatAction, sreAction };

            // Wire transitions from P5 to AIM SLAM and COAL BARRAGE
            phase5State.Transitions = new FsmTransition[]
            {
                new FsmTransition
                {
                    FsmEvent = fsm.Events.FirstOrDefault(e => string.Equals(e.Name, "AIM SLAM", StringComparison.Ordinal)),
                    ToState = "Aim Slam",
                    ToFsmState = fsm.GetState("Aim Slam")
                },
                new FsmTransition
                {
                    FsmEvent = fsm.Events.FirstOrDefault(e => string.Equals(e.Name, "COAL BARRAGE", StringComparison.Ordinal)),
                    ToState = "Punch Antic",
                    ToFsmState = fsm.GetState("Punch Antic")
                }
            };
        }

        // We decrease the wait time here to significantly shorten the telegraph for the Hand Slam attack (original is 0.75)
        // Since the attack targets the player's position, they know where to avoid when the boss telegraphs the attack, so the shorter telegraph is acceptable.
        private static void PatchHandSlamAntic(Fsm fsm)
        {
            var s = fsm.GetState("HandSlam Antic");
            if (s == null) { ModLog.Warn(typeof(FifthChorusControlPatcher), "There was no state named Hand Slam Antic. Aborting patch"); }
            var w = s.Actions.OfType<Wait>().FirstOrDefault();
            if (w != null) w.time = 0.4f;

            ModLog.Info(typeof(FifthChorusControlPatcher), "Successfully patched Hand Slam Antic state.");
        }

        // In the Aim Slam state, we remove all existing actions except the first one which gets the Hero X position
        // Then we add our custom AimSlamSelectAndSend action to determine slam based on Hero X position, phase, and last slam
        private static void PatchAimSlam(Fsm fsm)
        {
            var s = fsm.GetState("Aim Slam");
            if (s == null) { ModLog.Warn(typeof(FifthChorusControlPatcher), "There was no state named Aim Slam. Aborting patch"); return; }

            // Remove all actions except the first one
            var firstAction = s.Actions.FirstOrDefault();
            if (firstAction != null)
            {
                s.Actions = new FsmStateAction[] { firstAction };
            }

            // Determine slam based on Hero X position, save to variable, and send event
            var aimSlamSelectAndSend = new AimSlamSelectAndSend
            {
                heroX = s.Actions.OfType<GetPosition>().FirstOrDefault()?.x,
                lastSlam = fsm.GetVariable<FsmString>(FifthChorusConstants.LAST_SLAM_VARIABLE_NAME),
                phase = fsm.Variables.GetFsmInt(FifthChorusConstants.PHASE_VARIABLE_NAME),
                aimSlamCount = fsm.Variables.GetFsmInt(FifthChorusConstants.AIM_SLAM_COUNT_VARIABLE_NAME)
            };
            var actionsList = s.Actions.ToList();
            actionsList.Add(aimSlamSelectAndSend);

            s.Actions = actionsList.ToArray();
            ModLog.Info(typeof(FifthChorusControlPatcher), "Successfully patched Aim Slam state.");
        }

        // When the boss enters phase 4, this state is the beginning of the roar it does. When this roar happens, it triggers invincibility on the boss head.
        private static void PatchSummon2(Fsm fsm)
        {
            var s = fsm.GetState("Summon 2");
            if (s == null)
            {
                ModLog.Warn(typeof(FifthChorusControlPatcher), "There was no state named Summon 2. Aborting patch");
                return;
            }

            // Get head variable from fsm variables list
            var SGHeadVar = fsm.Variables.GetFsmGameObject("Head");

            var setInvincibilityAction = new SetInvincibilityDirection
            {
                gameObject = new FsmOwnerDefault
                {
                    OwnerOption = OwnerDefaultOption.SpecifyGameObject,
                    GameObject = SGHeadVar
                },
                invincibilityDirection = new FsmInt { Value = 0 } // 0 means invincible from all directions
            };
            var actionsList = s.Actions.ToList();
            actionsList.Add(setInvincibilityAction);
            s.Actions = actionsList.ToArray();

            ModLog.Info(typeof(FifthChorusControlPatcher), "Successfully patched Summon 2 state.");
        }
    }
}
