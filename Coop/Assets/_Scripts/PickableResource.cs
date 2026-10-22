using UnityEngine;
using UnityEngine.Tilemaps;

public class PickableResource : PickableBase
{
    protected override void ApplyAvailablilityState(bool newValue)
    {
        //pass
    }
    protected override void onPickUP()
    {
        if(!IsServer){return;}
        NetworkObject.Despawn();
    }
}
