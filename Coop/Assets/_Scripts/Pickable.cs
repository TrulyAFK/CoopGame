using System;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;

public abstract class PickableBase : NetworkBehaviour, IInteractable
{
    protected NetworkVariable<bool> m_isAvailable = new(true,NetworkVariableReadPermission.Everyone,NetworkVariableWritePermission.Server);
    [SerializeField] private SelectionOutline m_outline;
    [SerializeField] private ObjectType m_objectType;
    public bool CanBePickedUp=>m_isAvailable.Value;
    public ObjectType objectType =>m_objectType;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        m_isAvailable.OnValueChanged+=OnAvalibleChange;
        ApplyAvailablilityState(m_isAvailable.Value);
    }
    public override void OnNetworkDespawn()
    {
        m_isAvailable.OnValueChanged-=OnAvalibleChange;
        base.OnNetworkDespawn();
    }

    private void OnAvalibleChange(bool previousValue, bool newValue)
    {
        ApplyAvailablilityState(newValue); 
    }
    protected abstract void ApplyAvailablilityState(bool newValue);
    public void PickUp()
    {
        if(!IsServer){return;}
        m_isAvailable.Value=false;
        onPickUP();
    }
    protected abstract void onPickUP();
    public void ToggleSelection(bool isSelected)
    {
        if (m_outline != null)
        {
            m_outline.ToggleOutline(isSelected);
        }
    }
    
}
