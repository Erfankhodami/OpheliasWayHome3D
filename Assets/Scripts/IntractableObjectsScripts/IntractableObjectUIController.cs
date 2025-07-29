using System;
using TMPro;
using UnityEngine;


public class IntractableObjectUIController : MonoBehaviour
{
    [HideInInspector] public bool isEnable;
    private GameObject _panel;
    private TextMeshProUGUI _text;

    private void Start()
    {
        _panel=transform.GetChild(0).gameObject;
        _text = GetComponentInChildren<TextMeshProUGUI>();
        _panel.SetActive(false);
    }

    public void Enable(string text)
    {
        isEnable=true;
        _panel.SetActive(true);
        _text.text = text;
    }

    public void Disable()
    {
        isEnable=false;
        _panel.SetActive(false);
    }
}