using UnityEngine;

public class ItemBehaviour : MonoBehaviour
{
    public bool isGuideShowedOnce = false;
    public virtual void Interact() {}

    public virtual void ShowGuide(GameObject inSightGameObject)
    {
        isGuideShowedOnce = true;
    }
    
}
