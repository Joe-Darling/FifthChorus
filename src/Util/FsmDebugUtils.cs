using HutongGames.PlayMaker.Actions;
using HutongGames.PlayMaker;
using SilksongTestMod.Actions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FifthChorus.Util;

namespace FifthChorus.Util
{
    internal static class FsmDebugUtils
    {
        internal static void LogAllDataInFSM(Fsm fsm)
        {
            ModLog.Debug(typeof(FsmDebugUtils), $"Logging all states in FSM: {fsm.Name}");
            foreach (var state in fsm.States)
            {
                ModLog.Debug(typeof(FsmDebugUtils), $"State: {state.Name}");
                foreach (var action in state.Actions)
                {
                    ModLog.Debug(typeof(FsmDebugUtils), $"  Action: {action.GetType().Name}");
                    if (action is SetParent setParent)
                    {
                        ModLog.Debug(typeof(FsmDebugUtils), $"    GameObject: {setParent.gameObject.GameObject.Name}");
                        ModLog.Debug(typeof(FsmDebugUtils), $"    Parent: {setParent.parent.Name}");
                    }
                    if (action is SendEventByName sendEventByName)
                    {
                        ModLog.Debug(typeof(FsmDebugUtils), $"    Event Target GameObject Name: {sendEventByName.eventTarget.gameObject.GameObject.Name}");
                        ModLog.Debug(typeof(FsmDebugUtils), $"    Event: {sendEventByName.sendEvent.Value}");
                        ModLog.Debug(typeof(FsmDebugUtils), $"    Delay: {sendEventByName.delay.Value}");
                    }
                    if (action is ActivateGameObject activateGameObject)
                    {
                        ModLog.Debug(typeof(FsmDebugUtils), $"    GameObject: {activateGameObject.gameObject.GameObject.Name}");
                        ModLog.Debug(typeof(FsmDebugUtils), $"    Activate: {activateGameObject.activate.Value}");
                    }
                    if (action is ActivateGameObjectDelay activateGameObjectDelay)
                    {
                        ModLog.Debug(typeof(FsmDebugUtils), $"    GameObject: {activateGameObjectDelay.gameObject.GameObject.Name}");
                        ModLog.Debug(typeof(FsmDebugUtils), $"    Activate: {activateGameObjectDelay.activate.Value}");
                        ModLog.Debug(typeof(FsmDebugUtils), $"    Delay: {activateGameObjectDelay.delay.Value}");
                    }
                    if (action is PlayParticleEmitter playParticleEmitter)
                    {
                        ModLog.Debug(typeof(FsmDebugUtils), $"    GameObject: {playParticleEmitter.gameObject.GameObject.Name}");
                    }
                    if (action is PlayParticleEmitterChildren playParticleEmitterChildren)
                    {
                        ModLog.Debug(typeof(FsmDebugUtils), $"    GameObject: {playParticleEmitterChildren.gameObject.GameObject.Name}");
                    }
                    if (action is AnimatePositionTo apt)
                    {
                        ModLog.Debug(typeof(FsmDebugUtils), $"    GameObject: {apt.gameObject.GameObject?.Value?.name}");
                        ModLog.Debug(typeof(FsmDebugUtils), $"    OwnerOption: {apt.gameObject.OwnerOption}");
                        ModLog.Debug(typeof(FsmDebugUtils), $"    ToValue: {apt.toValue.Value}");
                        ModLog.Debug(typeof(FsmDebugUtils), $"    Time: {apt.time.Value}");
                        ModLog.Debug(typeof(FsmDebugUtils), $"    EaseType: {apt.easeType}");
                    }
                    if (action is SetPosition setPosition)
                    {
                        ModLog.Debug(typeof(FsmDebugUtils), $"    GameObject: {setPosition.gameObject.GameObject?.Value?.name}");
                        ModLog.Debug(typeof(FsmDebugUtils), $"    OwnerOption: {setPosition.gameObject.OwnerOption}");
                        ModLog.Debug(typeof(FsmDebugUtils), $"    Vector: ({setPosition.x}, {setPosition.y}, {setPosition.z})");
                        ModLog.Debug(typeof(FsmDebugUtils), $"    Space: {setPosition.space}");
                        ModLog.Debug(typeof(FsmDebugUtils), $"    EveryFrame: {setPosition.everyFrame}");
                        ModLog.Debug(typeof(FsmDebugUtils), $"    LateUpdate: {setPosition.lateUpdate}");
                    }
                    if (action is AimSlamSelectAndSend aimSlam)
                    {
                        ModLog.Debug(typeof(FsmDebugUtils), $"    Hero X Variable: {aimSlam.heroX?.Name}");
                        ModLog.Debug(typeof(FsmDebugUtils), $"    Last Slam Variable: {aimSlam.lastSlam?.Name}");
                    }
                    if (action is Wait w)
                    {
                        ModLog.Debug(typeof(FsmDebugUtils), $"    Wait: time={w.time}, finishEvent={(w.finishEvent != null ? w.finishEvent.Name : "<null>")}");
                    }
                }
                if (state.Transitions != null)
                {
                    foreach (var transition in state.Transitions)
                    {
                        ModLog.Debug(typeof(FsmDebugUtils), $"  Transition: Event '{transition.FsmEvent?.Name ?? "<null>"}' -> State '{transition.ToState}' (ToFsmState={transition.ToFsmState?.Name ?? "null"})");
                    }
                }
            }

            ModLog.Debug(typeof(FsmDebugUtils), "FSM Variables:");
            foreach (var variable in fsm.Variables.GetAllNamedVariables())
            {
                ModLog.Debug(typeof(FsmDebugUtils), $"- {variable.Name} (Type: {variable.GetType().Name})");
            }
        }
    }
}
