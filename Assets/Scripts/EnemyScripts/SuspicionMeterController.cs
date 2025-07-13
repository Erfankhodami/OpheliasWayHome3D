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
    [SerializeField] private SuspicionMeterState _state = SuspicionMeterState.Cool;
    [SerializeField] private float suspicion; //from 0 to 100
    [SerializeField] private float minimumSuspicionToInvestigate = 20;
    [SerializeField] private float minimumSuspicionToChase = 80;
    [SerializeField] private float suspicionMax = 100;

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