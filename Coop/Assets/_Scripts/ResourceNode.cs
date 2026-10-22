using UnityEngine;
using Unity.Netcode;
using NUnit.Framework;
using System.Collections.Generic;
using Unity.Netcode.Components;
using System;
public class ResourceNode : NetworkBehaviour,IInteractable
{
    [SerializeField] private SelectionOutline m_selectionOutline;
    [SerializeField]
    private ComponentController m_componentController;
    [SerializeField]
    private List<ObjectType> m_toolTypeRequired;
    [SerializeField]
    private ObjectType m_producedObjectType;
    [SerializeField] private int m_amountToSpawn = 3;
    [SerializeField]
    private ItemsAudio m_itemsAudio;
    [SerializeField]
    private InteractAnimation m_interactAnimation;

    private NetworkVariable<int> m_health = new(3);
    private ResourceSpawner m_resourceSpawner;
    private void Awake()
    {
        m_resourceSpawner = FindAnyObjectByType<ResourceSpawner>();
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        if (IsServer)
        {
            m_health.Value = 3;
        }
    }
    public void Harvest(ObjectType toolType)
    {
        if (!IsServer) { return; }
        if (m_toolTypeRequired.Contains(toolType))
        {
            m_health.Value--;
            PlayAudioClientRpc();
            if (m_health.Value > 0)
            {
                PlayAniamtionClientRpc();
            } else
            {
                m_componentController.SetEnabled(false);
                for(int i = 0;i<m_amountToSpawn; i++)
                {
                    Vector3 pos = transform.position;
                    pos.y = 0;
                    Vector2 offset = UnityEngine.Random.insideUnitCircle;
                    pos.x += offset.x;
                    pos.z += offset.y;
                    m_resourceSpawner.SpawnResource(m_producedObjectType,pos);
                }
            }
        }
    }
    [Rpc(SendTo.ClientsAndHost)]
    private void PlayAniamtionClientRpc()
    {
        if (m_interactAnimation != null)
        {
            m_interactAnimation.Shake();
        }
    }
    [Rpc(SendTo.ClientsAndHost)]
    private void PlayAudioClientRpc()
    {
        if(m_itemsAudio != null)
        {
            if (m_health.Value > 0)
            {
                m_itemsAudio.PlaySound();
            } else
            {
                m_itemsAudio.PlaySoundSeparate();
            }
        }
    }

    public void ToggleSelection(bool isSelected)
    {
        if(m_selectionOutline != null)
        {
            m_selectionOutline.ToggleOutline(isSelected);
        }
    }
}
