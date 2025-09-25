using System;
using System.Collections;
using System.Collections.Generic;
using SuspicionMeterEnums;
using UnityEngine;
using UnityEngine.Serialization;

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
        public float range;
        public float amountToAdd;
        [HideInInspector] public float rangeMultiplier;

        public Value(float range, float amountToAdd)
        {
            this.range = range;
            this.amountToAdd = amountToAdd;
            this.rangeMultiplier = 1;
        }

        public float GetRange()
        {
            return range*rangeMultiplier;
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
    
    public IEnumerator UpdateSuspicion(GameObject player,FlashlightManager flashlightManager, PlayerSoundController soundController)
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

            SetMultipliers(soundController);
            bool suspicionIncreased = false;
            if (distance < spottingRange.GetRange())
            {
                AddSuspicion(spottingRange.amountToAdd);
                suspicionIncreased = true;
            }
            if (angle < (spottingAngle / 2))
            {
                if (distance < spottingDetectionInSight.GetRange())
                {
                    AddSuspicion(spottingDetectionInSight.amountToAdd);
                    suspicionIncreased = true;
                }
            }
            if (flashlightManager.isFlashlightEnabled)
            {
                if (distance < spottingRangeWithFlashlight.GetRange())
                {
                    AddSuspicion(spottingRangeWithFlashlight.amountToAdd);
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

    private void SetMultipliers(PlayerSoundController soundController)
    {
        spottingRange.rangeMultiplier = soundController.GetSoundMultiplier();
        spottingRangeWithFlashlight.rangeMultiplier = soundController.GetSoundMultiplier();
        spottingDetectionInSight.rangeMultiplier = soundController.GetSoundMultiplier();
    }
}