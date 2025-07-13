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
    [SerializeField] private float spottingRange = 5;
    [SerializeField] private float spottingDetectionInSight = 15;
    [SerializeField] private float spottingRangeWithFlashlight = 20;
    [SerializeField] private float spottingAngle = 90;
    private List<PatrolPointsController> _patrolPoints;
    private IEnemyState _currentState;
    private GameObject _player;
    private FlashlightModInstaller _flashlightModInstaller;
    private SuspicionMeterController _suspicionMeterController;

    private void Start()
    {
        _suspicionMeterController = GetComponent<SuspicionMeterController>();
        _flashlightModInstaller = FindFirstObjectByType<FlashlightModInstaller>();
        agent = GetComponent<NavMeshAgent>();
        _patrolPoints = FindObjectsByType<PatrolPointsController>(FindObjectsSortMode.None).ToList();
        _player = FindFirstObjectByType<PlayerMovementController>().gameObject;
        _currentState = new PatrolState(this);
        StartCoroutine(UpdateSuspicion());
    }

    private void Update()
    {
        _currentState.Execute();
        UpdateState();
    }

    private void UpdateState()
    {
        SuspicionMeterState state = _suspicionMeterController.GetState();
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

    private IEnumerator UpdateSuspicion()
    {
        while (true)
        {
            Vector3 dirToPlayer = _player.transform.position - transform.position;
            float distance = (dirToPlayer).magnitude;
            float angle = Vector3.Angle(dirToPlayer, transform.forward);

            if (_flashlightModInstaller.isFlashlightEnabled)
            {
                if (distance < spottingRangeWithFlashlight)
                {
                    _suspicionMeterController.AddSuspicion(10);
                }
            }
            else if (distance < spottingRange)
            {
                _suspicionMeterController.AddSuspicion(10);
            }
            else if (angle < (spottingAngle / 2))
            {
                if (distance < spottingDetectionInSight)
                {
                    _suspicionMeterController.AddSuspicion(20);
                }
            }
            else
            {
                _suspicionMeterController.SubtractSuspicion(10);
            }

            yield return new WaitForSeconds(1);
        }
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