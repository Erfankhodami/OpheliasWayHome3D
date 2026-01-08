using UnityEngine;

public class BreakableLockBoxController : MonoBehaviour, BreakableInterface
{
    public void Break()
    {
        if (TryGetComponent<LockerController> (out LockerController locker))
        {
            locker.OpenLocker();
        }
    }
}