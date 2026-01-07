using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;
using SuspicionMeterEnums;

public class EnemyBehaviour : MonoBehaviour
{
    
    public NavMeshAgent agent;
    public float patrollingSpeed=2;
    public float chaseSpeed=5;
    public float investigateSpeed=1;
    [SerializeField] SuspicionMeterState state = SuspicionMeterState.Cool;
    private List<PatrolPointsController> _patrolPoints;
    private IEnemyState _currentState;
    private GameObject _player;
    private PlayerSoundController _playerSoundController;
    private FlashlightManager _flashlightManager;
    private SuspicionMeterController _suspicionMeterController;
    
    private void Start()
    {
        _suspicionMeterController = GetComponent<SuspicionMeterController>();
        _flashlightManager = FindFirstObjectByType<FlashlightManager>();
        agent = GetComponent<NavMeshAgent>();
        _patrolPoints = FindObjectsByType<PatrolPointsController>(FindObjectsSortMode.None).ToList();
        _player = FindFirstObjectByType<PlayerMovementController>().gameObject;
        _playerSoundController = _player.GetComponent<PlayerSoundController>();
        _currentState = new PatrolState(this);
        StartCoroutine(_suspicionMeterController.UpdateSuspicion(_player,_flashlightManager,_playerSoundController));
    }

    private void Update()
    {
        _currentState.Execute();
        UpdateState();
    }

    private void UpdateState()
    {
        state = _suspicionMeterController.GetState();
        switch (state)
        {
            case SuspicionMeterState.Chase:
                if (_currentState is not FollowPlayerState)
                {
                    ChangeState(new FollowPlayerState(this));
                }

                break;

            case SuspicionMeterState.Investigate:
                if (_currentState is not InvestigateState)
                {
                    ChangeState(new InvestigateState(this));
                }

                break;

            case SuspicionMeterState.Cool:
                if (_currentState is not PatrolState)
                {
                    ChangeState(new PatrolState(this));
                }

                break;
        }
    }


    public void FollowPlayer()
    {
        agent.SetDestination(_player.transform.position);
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

    public void Investigate()
    {
        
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