using System;
using UnityEngine;

public class BreakableBoxController : MonoBehaviour
{
    private GameObject _defaultGlass;
    private GameObject _shatteredGlass;
    private GameObject _box;
    private void Start()
    {
        _box = GetComponentInChildren<BoxLocator>().gameObject;
        var defaultGlassLocator = GetComponentInChildren<DefaultGlassLocator>();
        _defaultGlass = defaultGlassLocator.gameObject;
        _shatteredGlass = GetComponentInChildren<ShatteredGlassLocator>().gameObject;
        defaultGlassLocator.breakableBoxController = this;
        _shatteredGlass.SetActive(false);
    }

    public void Break()
    {
        _defaultGlass.SetActive(false);
        _shatteredGlass.SetActive(true);
        _box.GetComponent<BoxCollider>().enabled = false;
    }
}
