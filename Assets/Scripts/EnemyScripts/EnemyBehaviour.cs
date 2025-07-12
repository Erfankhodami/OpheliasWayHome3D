using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using Random=UnityEngine.Random;

public class EnemyBehaviour : MonoBehaviour
{
    public NavMeshAgent _agent;
    private List<PatrolPointsController> _patrolPoints;
    private IEnemyState _currentState;
    private GameObject _player;
    //states to implement:
    //idle
    //patrol walk
    //run tward player
    private void Start()
    {
        _agent=GetComponent<NavMeshAgent>();
        _patrolPoints = FindObjectsByType<PatrolPointsController>(FindObjectsSortMode.None).ToList();
        _player = FindFirstObjectByType<PlayerMovementController>().gameObject;
        _currentState = new PatrolState(this);
    }

    private void Update()
    {
        _currentState.Execute();
    }

    
    public void Patrol()
    {
        if (CheckIfRechedDest())
        {
            GetNewPatrolPoint();
            ChangeState(new IdleState(this));
            StartCoroutine(StopMovmentForSeconds(2));
        }
    }

    IEnumerator StopMovmentForSeconds(float time)
    {
        yield return new WaitForSeconds(time);
        ChangeState(new PatrolState(this));
    }
    private void GetNewPatrolPoint()
    {
        int randomIndex = Random.Range(0, _patrolPoints.Count);
        _agent.SetDestination(_patrolPoints[randomIndex].transform.position);
    }

    private bool CheckIfRechedDest()
    {
        if (!_agent.pathPending && _agent.remainingDistance <= _agent.stoppingDistance)
        {
            if (!_agent.hasPath || _agent.velocity.sqrMagnitude == 0f)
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