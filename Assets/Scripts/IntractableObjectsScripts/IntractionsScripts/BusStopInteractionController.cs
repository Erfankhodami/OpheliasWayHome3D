using UnityEngine;

public class BusStopInteractionController : IntractableObjectController
{
    private BusStopCutscene2Controller _busStopCutscene2Controller;
    private Collider _collider;
    protected override void Start()
    {
        base.Start();
        _collider = GetComponent<Collider>();
        _busStopCutscene2Controller = FindFirstObjectByType<BusStopCutscene2Controller>();
    }
    public override void Interact()
    {
        _busStopCutscene2Controller.StartCutscene();
        _collider.enabled = false;
    }
}