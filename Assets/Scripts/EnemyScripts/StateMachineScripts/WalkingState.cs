using Unity.VisualScripting.FullSerializer;
using UnityEngine;

namespace EnemyScripts.StateMachineScripts
{
    public class WalkingState : IEnemyState
    {
        private EnemyBehaviour _enemy;
        
        public WalkingState(EnemyBehaviour enemy)
        {
            this._enemy = enemy;
        }
        public void Enter()
        {
            Debug.Log("entered");
        }

        public void Execute()
        {
            
        }

        public void Exit()
        {
            
        }
    }
}