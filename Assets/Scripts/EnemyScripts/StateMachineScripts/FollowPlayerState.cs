public class FollowPlayerState : IEnemyState
{
    private EnemyBehaviour _enemy;

    public FollowPlayerState(EnemyBehaviour enemy)
    {
        _enemy = enemy;
    }
    public void Enter()
    {
        _enemy.agent.speed = 4;
    }

    public void Execute()
    {
        _enemy.FollowPlayer();
    }

    public void Exit()
    {
        
    }
}
