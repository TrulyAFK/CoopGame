using Unity.Netcode.Components;
using UnityEngine;

public class PickableTool : PickableBase
{
    [SerializeField]
    private ComponentController m_componentController;
    protected override void ApplyAvailablilityState(bool newValue)
    {
        if(IsServer)
            m_componentController.SetEnabled(newValue);
    }

    protected override void onPickUP()
    {
        if(!IsServer){return;}
        m_isAvailable.Value=false;
    }
    public void Drop(Vector3 pos)
    {
        if(!IsServer){return;}
        transform.position = new Vector3(pos.x,transform.position.y,pos.z);
        m_isAvailable.Value=true;
    }
}
