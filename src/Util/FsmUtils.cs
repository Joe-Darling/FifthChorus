using FifthChorus.Util;
using HutongGames.PlayMaker;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FifthChorus.Util
{
    internal static class FsmUtils
    {
        internal static FsmEvent EnsureEvent(Fsm fsm, string name, bool isGlobal = false)
        {
            // Reuse existing if present
            var ev = fsm.Events?.FirstOrDefault(e => e != null && e.Name == name);
            if (ev != null) return ev;

            // Otherwise create & register
            ev = new FsmEvent(name);
            ev.IsGlobal = isGlobal;
            var events = fsm.Events ?? Array.Empty<FsmEvent>();
            Array.Resize(ref events, events.Length + 1);
            events[events.Length - 1] = ev;
            fsm.Events = events;
            ModLog.Info(typeof(FsmUtils), $"Created new FSM event '{name}' (IsGlobal={isGlobal})");
            return ev;
        }

        internal static void EnsureVariable(Fsm fsm, Type varType, string name)
        {
            var existing = fsm.Variables.GetVariable(name);
            if (existing != null) return;
            switch (varType.Name)
            {
                case nameof(FsmInt):
                    CreateNewIntVariable(fsm, name);
                    break;
                case nameof(FsmFloat):
                    CreateNewFloatVariable(fsm, name);
                    break;
                case nameof(FsmBool):
                    CreateNewBoolVariable(fsm, name);
                    break;
                case nameof(FsmString):
                    CreateNewStringVariable(fsm, name);
                    break;
                default:
                    ModLog.Error(typeof(FsmUtils), $"Unsupported variable type for EnsureVariable: {varType.Name}");
                    break;
            }

            ModLog.Info(typeof(FsmUtils), $"Created new FSM variable '{name}' of type {varType.Name}");
        }

        internal static void CreateNewIntVariable(Fsm fsm, string name, int defaultValue = 0)
        {
            var existing = fsm.Variables.GetVariable(name);
            if (existing != null) return;
            var newVar = new FsmInt
            {
                Name = name,
                Value = defaultValue,
                UseVariable = false
            };
            fsm.Variables.IntVariables = fsm.Variables.IntVariables.Append(newVar).ToArray();
        }

        internal static void CreateNewFloatVariable(Fsm fsm, string name, float defaultValue = 0f)
        {
            var existing = fsm.Variables.GetVariable(name);
            if (existing != null) return;
            var newVar = new FsmFloat
            {
                Name = name,
                Value = defaultValue,
                UseVariable = false
            };
            fsm.Variables.FloatVariables = fsm.Variables.FloatVariables.Append(newVar).ToArray();
        }

        internal static void CreateNewBoolVariable(Fsm fsm, string name, bool defaultValue = false)
        {
            var existing = fsm.Variables.GetVariable(name);
            if (existing != null) return;
            var newVar = new FsmBool
            {
                Name = name,
                Value = defaultValue,
                UseVariable = false
            };
            fsm.Variables.BoolVariables = fsm.Variables.BoolVariables.Append(newVar).ToArray();
        }

        internal static void CreateNewStringVariable(Fsm fsm, string name, string defaultValue = "")
        {
            var existing = fsm.Variables.GetVariable(name);
            if (existing != null) return;
            var newVar = new FsmString
            {
                Name = name,
                Value = defaultValue,
                UseVariable = false
            };
            fsm.Variables.StringVariables = fsm.Variables.StringVariables.Append(newVar).ToArray();
        }

        internal static FsmTransition[] AppendTransition(FsmTransition[] existing, FsmTransition addition)
        {
            if (existing == null) return new[] { addition };
            var list = existing.ToList();
            list.Add(addition);
            ModLog.Info(typeof(FsmUtils), $"Appending new transition on event '{addition.FsmEvent.Name}' to state transitions (was {existing.Length} transitions)");
            return list.ToArray();
        }
    }
}
