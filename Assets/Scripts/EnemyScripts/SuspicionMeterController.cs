using System;
using System.Collections;
using System.Collections.Generic;
using SuspicionMeterEnums;
using UnityEngine;

namespace SuspicionMeterEnums
{
    public enum SuspicionMeterState
    {
        Cool,
        Investigate,
        Chase,
    }
}

public class SuspicionMeterController : MonoBehaviour
{
    [Serializable] private class Value
    {
        public float _range;
        public float _amountToAdd;

        public Value(float range, float amountToAdd)
        {
            _range = range;
            _amountToAdd = amountToAdd;
        }
    }

    [SerializeField] private float suspicion; //from 0 to 100
    [SerializeField] private Value spottingRange = new Value(5,10);
    [SerializeField] private Value spottingDetectionInSight = new Value(30,20);
    [SerializeField] private Value spottingRangeWithFlashlight = new Value(20,10);
    [SerializeField] private float spottingAngle = 90;
    [SerializeField] private float minimumSuspicionToInvestigate = 20;
    [SerializeField] private float minimumSuspicionToChase = 80;
    [SerializeField] private float suspicionMax = 100;
    private SuspicionMeterState _state = SuspicionMeterState.Cool;
    
    public IEnumerator UpdateSuspicion(GameObject player,FlashlightManager flashlightManager)
    {
        while (true)
        {
            yield return new WaitForSeconds(0.5f);
            Vector3 dirToPlayer = player.transform.position - transform.position;
            float distance = (dirToPlayer).magnitude;
            float angle = Vector3.Angle(dirToPlayer, transform.forward);
            Physics.Raycast(transform.position, dirToPlayer, out RaycastHit hit, Mathf.Infinity);
            
            if (!hit.collider.gameObject.CompareTag("Player"))
            {
                SubtractSuspicion(10);
                continue;
            }
            
            bool suspicionIncreased = false;
            if (distance < spottingRange._range)
            {
                AddSuspicion(spottingRange._amountToAdd);
                suspicionIncreased = true;
            }
            if (angle < (spottingAngle / 2))
            {
                if (distance < spottingDetectionInSight._range)
                {
                    AddSuspicion(spottingDetectionInSight._amountToAdd);
                    suspicionIncreased = true;
                }
            }
            if (flashlightManager.isFlashlightEnabled)
            {
                if (distance < spottingRangeWithFlashlight._range)
                {
                    AddSuspicion(spottingRangeWithFlashlight._amountToAdd);
                    suspicionIncreased = true;
                }
            }
            if(!suspicionIncreased)
            {
                SubtractSuspicion(5);
            }

            
        }
    }
    
    
    public void AddSuspicion(float amount)
    {
        if (suspicion >= suspicionMax)
        {
            return;
        }

        suspicion += amount;
    }

    public void SubtractSuspicion(float amount)
    {
        if (suspicion <= 0)
        {
            return;
        }

        suspicion -= amount;
    }

    public SuspicionMeterState GetState()
    {
        if (suspicion > minimumSuspicionToChase)
        {
            return SuspicionMeterState.Chase;
        }

        if (suspicion > minimumSuspicionToInvestigate)
        {
            return SuspicionMeterState.Investigate;
        }

        return SuspicionMeterState.Cool;
    }
}