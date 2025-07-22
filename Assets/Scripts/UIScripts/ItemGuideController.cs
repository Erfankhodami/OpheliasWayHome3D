using System;
using TMPro;
using UnityEngine;

public class ItemGuideController : MonoBehaviour
{
    private TextMeshProUGUI _text;
    public bool isGuideHided = true;
    private void Start()
    {
        _text=GetComponent<TextMeshProUGUI>();
    }

    public void ShowGuide(string text)
    {
        isGuideHided = false;
        _text.text = text;
    }

    public void HideGuide()
    {
        isGuideHided = true;
        _text.text="";
    }
}
