using FifthChorus.Util;
using HutongGames.PlayMaker;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SilksongTestMod.Actions
{
    [ActionCategory(ActionCategory.GameObject)]
    [Tooltip("Sets the invincibilityDirection of the gameObject")]
    public class SetInvincibilityDirection : FsmStateAction
    {
        [RequiredField, Tooltip("The GameObject to set the invincibility direction on.")]
        public FsmOwnerDefault gameObject;
        [Tooltip("The invincibility direction to set.")]
        public FsmInt invincibilityDirection;

        public override void Reset()
        {
            gameObject = null;
            invincibilityDirection = 4;
        }
        public override void OnEnter()
        {
            var go = Fsm.GetOwnerDefaultTarget(gameObject);
            if (go == null)
            {
                ModLog.Warn(typeof(SetInvincibilityDirection), "SetInvincibilityDirection: GameObject is null");
                Finish();
                return;
            }
            var healthManager = go.GetComponent<HealthManager>();
            if (healthManager == null)
            {
                ModLog.Warn(typeof(SetInvincibilityDirection), "SetInvincibilityDirection: HealthManager component not found on GameObject");
                Finish();
                return;
            }

            healthManager.InvincibleFromDirection = invincibilityDirection.Value;
            if (invincibilityDirection.Value == 4)
            {
                // Once the rock drops on the bosses head, it is no longer invincible at all (4 is the direction sent when rock falls)
                healthManager.IsInvincible = false;
            }
            Finish();
        }
    }
}
