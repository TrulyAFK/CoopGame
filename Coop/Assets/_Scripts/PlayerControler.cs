using System;
using Unity.Netcode;
using UnityEngine;

public class PlayerControler : NetworkBehaviour
{
    [SerializeField]
    private PlayerInput m_playerInput;
    [SerializeField]
    private AgentMover m_agentMover;
    [SerializeField]
    private InteractionDetector m_interactionDetector;
    [SerializeField]
    private Animator m_animator;
    [SerializeField]
    private AnimationEvents m_animationEvents;
    private bool m_isInteracting,m_isChopping;

    [SerializeField]
    private GameObject m_axeModel,m_pickaxeModel,m_woodModel,m_stoneModel;
    private NetworkVariable<ulong> m_heldNetworkObjectID = new(ulong.MaxValue);
    private NetworkVariable<ObjectType> m_heldObjectType = new(ObjectType.None);
    private ResourceSpawner m_resourceSpawner;
    private void Awake()
    {
        m_resourceSpawner=FindAnyObjectByType<ResourceSpawner>();
    }

    private void OnEnable()
    {
        m_playerInput.OnPickUpPressed+=HandlePickUpPressed;
        m_playerInput.OnInteractPressed+=HandleActionPressed;
    }
    private void OnDisable()
    {
        m_playerInput.OnPickUpPressed-=HandlePickUpPressed;
        m_playerInput.OnInteractPressed-=HandleActionPressed;
    }

    private void HandlePickUpPressed()
    {
        if(m_isInteracting){return;}
        if(m_interactionDetector.ClosestInteractable==null){return;}
        m_animator.SetBool("Interact",true);
        m_isInteracting=true;
    }
    private void HandleActionPressed()
    {
        if(!IsOwner){return;}
        if(m_isChopping||m_isInteracting){return;}
        if(m_heldObjectType.Value is ObjectType.Axe or ObjectType.PickAxe)
        {
            m_isChopping=true;
            m_animator.SetTrigger("Chop");
        }
    }
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        m_interactionDetector.Initialize(IsOwner);
        m_heldObjectType.OnValueChanged+=HandleHeldItemChange;
        HandleItemOnJoin();
        if (IsOwner)
        {
            requestDropServerRpc();
            m_animationEvents.OnInteract+=HandleInteractionAction;
            m_animationEvents.OnAnimationDone+=HandleAnimationDone;
            m_animationEvents.OnChop += HandleChopAction;
        }
    }
    private void HandleChopAction()
    {
        if(m_heldObjectType.Value is ObjectType.Axe or ObjectType.PickAxe)
        {
            if(m_interactionDetector.ClosestInteractable is ResourceNode)
            {
                RequestResourceNodeInteractionServerRpc(
                    m_interactionDetector.ClosestInteractable.NetworkObject.NetworkObjectId);
            }
        }
    }
    [Rpc(SendTo.Server)]
    private void RequestResourceNodeInteractionServerRpc(ulong networkObjectId)
    {
        if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(networkObjectId, out NetworkObject target)){return;}
        if (!target.TryGetComponent(out ResourceNode node)){return;}
        node.Harvest(m_heldObjectType.Value);
    }

    public override void OnNetworkPreDespawn()
    {
        m_heldObjectType.OnValueChanged-=HandleHeldItemChange;
        if (IsOwner)
        {
            requestDropServerRpc();
            m_animationEvents.OnInteract-=HandleInteractionAction;
            m_animationEvents.OnAnimationDone-=HandleAnimationDone;
            m_animationEvents.OnChop -= HandleChopAction;
        }
        base.OnNetworkPreDespawn();
    }
    private void HandleItemOnJoin()
    {
        if (m_heldObjectType.Value != ObjectType.None)
        {
            HandleHeldItemChange(ObjectType.None,m_heldObjectType.Value);
        }
    }
    private void HandleHeldItemChange(ObjectType previousValue, ObjectType newValue)
    {
        m_axeModel.SetActive(newValue == ObjectType.Axe);
        m_pickaxeModel.SetActive(newValue==ObjectType.PickAxe);
        m_woodModel.SetActive(newValue==ObjectType.Wood);
        m_stoneModel.SetActive(newValue==ObjectType.Stone);
    }

    private void HandleInteractionAction()
    {
        if(m_interactionDetector.ClosestInteractable is PickableBase)
        {
            RequestPickUPServerRpc(m_interactionDetector.ClosestInteractable.NetworkObject.NetworkObjectId);
        }
        if(m_interactionDetector.ClosestInteractable is ResourcePallet)
        {
            RequestGiveItemServerRpc(m_interactionDetector.ClosestInteractable.NetworkObject.NetworkObjectId);
        }
    }
    [Rpc(SendTo.Server)]
    private void RequestGiveItemServerRpc(ulong networkObjectId)
    {
        if(!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(networkObjectId,out NetworkObject target)){return;}
        if(!target.TryGetComponent(out ResourcePallet resourcePallet)){return;}
        if (resourcePallet.Interact(m_heldObjectType.Value))
        {
            m_heldObjectType.Value = ObjectType.None;
            m_heldNetworkObjectID.Value = ulong.MaxValue;
        }
    }

    [Rpc(SendTo.Server)]
    private void RequestPickUPServerRpc(ulong networkObjectId)
    {
        if(!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(networkObjectId,out NetworkObject target)){return;}
        if(!target.TryGetComponent(out PickableBase pickableItem)){return;}
        if(!pickableItem.CanBePickedUp){return;}
        if (m_heldObjectType.Value != ObjectType.None)
        {
            DropCurrentItem();
        }
        if(pickableItem is PickableTool)
        {
            m_heldNetworkObjectID.Value = networkObjectId;
        }
        m_heldObjectType.Value = pickableItem.objectType;
        pickableItem.PickUp();

    }
    private void DropCurrentItem()
    {
        if(!IsServer){return;}
        if (m_heldObjectType.Value == ObjectType.None)
        {
            m_heldNetworkObjectID.Value = ulong.MaxValue;
            return;
        }
        if(m_heldObjectType.Value is ObjectType.Axe or ObjectType.PickAxe)
        {
            if(NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(m_heldNetworkObjectID.Value,out NetworkObject target))
            {
                if(target.TryGetComponent(out PickableTool pickableItem))
                {
                    pickableItem.Drop(transform.position);
                }
            }
        } else
        {
            m_resourceSpawner.SpawnResource(m_heldObjectType.Value,transform.position);
        }
        m_heldObjectType.Value=ObjectType.None;
        m_heldNetworkObjectID.Value=ulong.MaxValue;

    }
    [Rpc(SendTo.Server)]
    private void requestDropServerRpc()
    {
        DropCurrentItem();
    }

    private void HandleAnimationDone()
    {
        m_isInteracting=false;
        m_isChopping=false;
    }

    private void Update()
    {
        if (!IsOwner){return;}
        Vector2 movementInput = m_playerInput.MovementInput;
        if (m_isChopping || m_isInteracting)
        {
            movementInput=Vector2.zero;
        }
        m_agentMover.Move(movementInput);
    }
}
