using UnityEngine;

public class InvestigateState : IEnemyState
{
    private EnemyBehaviour _enemy;
    public InvestigateState(EnemyBehaviour enemy)
    {
        _enemy = enemy;
    }
    public void Enter()
    {
        Debug.Log("InvestigateState Enter");
        _enemy.agent.speed = _enemy.investigateSpeed;
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        
    }
}