
public class IdleState : IEnemyState
{
    private EnemyBehaviour _enemy;
    public IdleState(EnemyBehaviour enemy)
    {
        _enemy = enemy;
    }
    public void Enter()
    {
        _enemy._agent.isStopped = true;
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        
    }
}