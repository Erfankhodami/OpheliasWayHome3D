using Unity.VisualScripting.FullSerializer;
using UnityEngine;
public class PatrolState : IEnemyState
{
    private EnemyBehaviour _enemy;

    public PatrolState(EnemyBehaviour enemy)
    {
        _enemy = enemy;
    }

    public void Enter()
    {
        Debug.Log("entered");
    }

    public void Execute()
    {
        _enemy.Patrol();
    }

    public void Exit()
    {
        Debug.Log("exited");
    }
}