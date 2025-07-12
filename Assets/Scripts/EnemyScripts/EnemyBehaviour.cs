using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class EnemyBehaviour : MonoBehaviour
{
    public NavMeshAgent agent;
    [SerializeField] private float spottingRange=5;
    [SerializeField] private float spottingDetectionInSight=15;
    [SerializeField] private float spottingAngle=90;
    private List<PatrolPointsController> _patrolPoints;
    private IEnemyState _currentState;

    private GameObject _player;

    //states to implement:
    //idle
    //patrol walk
    //run tward player
    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        _patrolPoints = FindObjectsByType<PatrolPointsController>(FindObjectsSortMode.None).ToList();
        _player = FindFirstObjectByType<PlayerMovementController>().gameObject;
        _currentState = new PatrolState(this);
    }

    private void Update()
    {
        _currentState.Execute();

        if (_currentState is not FollowPlayerState)
        {
            if (CheckIfInSight())
            {
                ChangeState(new FollowPlayerState(this));
            }
        }
    }


    public void FollowPlayer()
    {
        agent.SetDestination(_player.transform.position);
    }

    private bool CheckIfInSight()
    {
        Vector3 dirToPlayer = _player.transform.position - transform.position;
        float distance = (dirToPlayer).magnitude;
        if (distance < spottingRange)
        {
            return true;
        }
        float angle=Vector3.Angle(dirToPlayer,transform.forward);
        if (angle < (spottingAngle / 2))
        {
            if (distance < spottingDetectionInSight)
            {
                return true;   
            }
        }
        return false;
    }

    public void Patrol()
    {
        if (CheckIfReachedDest())
        {
            GetNewPatrolPoint();
            ChangeState(new IdleState(this));
            StartCoroutine(StopMovementForSeconds(2));
        }
    }

    IEnumerator StopMovementForSeconds(float time)
    {
        yield return new WaitForSeconds(time);
        ChangeState(new PatrolState(this));
    }

    private void GetNewPatrolPoint()
    {
        int randomIndex = Random.Range(0, _patrolPoints.Count);
        agent.SetDestination(_patrolPoints[randomIndex].transform.position);
    }


    private bool CheckIfReachedDest()
    {
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            if (!agent.hasPath || agent.velocity.sqrMagnitude == 0f)
            {
                return true;
            }
        }

        return false;
    }

    private void ChangeState(IEnemyState newState)
    {
        _currentState.Exit();
        _currentState = newState;
        _currentState.Enter();
    }
}