using UnityEngine;
using UnityEngine.UIElements;
using Slider = UnityEngine.UI.Slider;

public class FlashlightUIController : MonoBehaviour
{
    [SerializeField] private GameObject flashlightUI;
    [SerializeField] private Slider _chargeSlider;
    public void UpdateFlashlightChargeSlider(float percent)
    {
        _chargeSlider.value = percent / 100f;
    }
    
    public void EnableFlashlightUI()
    {
        flashlightUI.SetActive(true);
    }

    public void DisableFlashlightUI()
    {
        flashlightUI.SetActive(false);
    }
}
