using FifthChorus.Util;
using HutongGames.PlayMaker;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SilksongTestMod.Actions
{
    [ActionCategory(ActionCategory.Logic)]
    [Tooltip("Selects slam from Hero X; if it repears LastSlam, nudge to the nearest neighbor; then sends the SLAM event")]
    public class AimSlamSelectAndSend : FsmStateAction
    {
        public FsmFloat heroX;
        public FsmString lastSlam;
        public FsmInt aimSlamCount;
        public FsmInt phase;

        private const float EDGE_L_ML = 74.55f;
        private const float EDGE_ML_M = 76.73f;
        private const float EDGE_M_MR = 83.6f;
        private const float EDGE_MR_R = 86.26f;

        // extra runtime state to persist the randomized phase-1 order
        private bool phase1OrderInit;
        private string[] phase1Order; // length 3, permutation of L/R/M

        public override void OnEnter()
        {
            // ensure these exist
            if (aimSlamCount == null)
                aimSlamCount = new FsmInt { Value = 0 };
            if (lastSlam == null)
                lastSlam = new FsmString();

            // -------- PHASE 1: first 3 strikes are all 3 slams, random order --------
            if (phase != null && phase.Value == 1 && aimSlamCount.Value < 3)
            {
                // build the random order once
                if (!phase1OrderInit)
                {
                    // start with the 3 slams, but SLAM M cannot be first
                    var list = new List<string> { "SLAM L", "SLAM R" };
                    // shuffle the first two
                    int j = UnityEngine.Random.Range(0, 2);
                    (list[0], list[j]) = (list[j], list[0]);
                    // insert SLAM M at a random position that is not first (index 1 or 2)
                    int mIndex = UnityEngine.Random.Range(1, 3);
                    list.Insert(mIndex, "SLAM M");
                    phase1Order = list.ToArray();
                    phase1OrderInit = true;
                    ModLog.Info(typeof(AimSlamSelectAndSend), $"Phase 1 slam order initialized: {string.Join(", ", phase1Order)}");
                }

                string state = phase1Order[aimSlamCount.Value];

                // save + send
                lastSlam.Value = state;
                var eventToSend = base.Fsm.Events.FirstOrDefault(e => string.Equals(e.Name, state, StringComparison.Ordinal));
                if (eventToSend != null)
                {
                    base.Fsm.Event(eventToSend);
                }

                // advance counter for next time
                aimSlamCount.Value += 1;
                Finish();
                return;
            }

            // -------- NORMAL / PHASE != 1 or after 3 strikes --------
            float x = heroX.Value;

            // 1) Base banding → state name
            string picked = PickBaseState(x);

            // 2) If repeating, nudge to nearest neighbor closest to player position
            string last = lastSlam.Value ?? "";
            if (!string.IsNullOrEmpty(last) && string.Equals(picked, last, StringComparison.Ordinal))
            {
                picked = Nudge(picked, x);
            }

            // 3) Save the selected slam as LastSlam
            lastSlam.Value = picked;

            // 4) Emit the event
            var fsmEvents2 = base.Fsm.Events;
            var evt = fsmEvents2.FirstOrDefault(e => string.Equals(e.Name, picked, StringComparison.Ordinal));
            if (evt == null)
            {
                ModLog.Error(typeof(AimSlamSelectAndSend), $"Could not find event for slam state '{picked}'");
                Finish();
                return;
            }

            base.Fsm.Event(evt);
            Finish();
        }

        private static string PickBaseState(float x)
        {
            if (x < EDGE_L_ML) return "SLAM L";
            if (x < EDGE_ML_M) return "SLAM ML";
            if (x < EDGE_M_MR) return "SLAM M";
            if (x < EDGE_MR_R) return "SLAM MR";
            return "SLAM R";
        }

        private static string Nudge(string cand, float x)
        {
            float midML = 0.5f * (EDGE_L_ML + EDGE_ML_M);
            float midM = 0.5f * (EDGE_ML_M + EDGE_M_MR);
            float midMR = 0.5f * (EDGE_M_MR + EDGE_MR_R);

            switch (cand)
            {
                case "SLAM L": return "SLAM ML";
                case "SLAM R": return "SLAM MR";
                case "SLAM ML": return (x < midML) ? "SLAM L" : "SLAM M";
                case "SLAM M": return (x < midM) ? "SLAM ML" : "SLAM MR";
                case "SLAM MR": return (x < midMR) ? "SLAM M" : "SLAM R";
                default: return cand;
            }
        }

        public override string ErrorCheck()
        {
            if (heroX == null)
                return "Hero X is not set.";
            if (lastSlam == null)
                return "LastSlam is not set.";
            return "";
        }
    }
}
