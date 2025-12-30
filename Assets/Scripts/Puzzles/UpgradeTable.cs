using UnityEngine;

public class UpgradeTable : MonoBehaviour
{
    public Transform itemPlaceHolder;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Item"))
        {
            if (other.TryGetComponent<DamagedCrowbar>(out var _) && !other.attachedRigidbody.isKinematic)
            {
                other.attachedRigidbody.isKinematic = true;
                other.transform.SetParent(transform);
                other.transform.SetPositionAndRotation(itemPlaceHolder.position, itemPlaceHolder.rotation);
                
            }
        }
    }
}
