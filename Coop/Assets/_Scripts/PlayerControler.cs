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
    private bool m_isInteracting;
    private void OnEnable()
    {
        m_playerInput.OnPickUpPressed+=HandlePickUpPressed;
    }
    private void OnDisable()
    {
        m_playerInput.OnPickUpPressed-=HandlePickUpPressed;
    }
    private void HandlePickUpPressed()
    {
        if(m_isInteracting){return;}
        if(m_interactionDetector.ClosetInteractable==null){return;}
        m_animator.SetBool("Interact",true);
        m_isInteracting=true;
    }
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        m_interactionDetector.Initialize(IsOwner);
        if (IsOwner)
        {
            m_animationEvents.OnInteract+=HandleInteractionAction;
            m_animationEvents.OnAnimationDone+=HandleAnimationDone;
        }
    }
    public override void OnNetworkDespawn()
    {
        if (IsOwner)
        {
            m_animationEvents.OnInteract-=HandleInteractionAction;
            m_animationEvents.OnAnimationDone-=HandleAnimationDone;
        }
        base.OnNetworkDespawn();
    }

    private void HandleInteractionAction()
    {
        if(m_interactionDetector.ClosetInteractable is PickableBase)
        {
            RequestPickUPServerRpc(m_interactionDetector.ClosetInteractable.NetworkObject.NetworkObjectId);
        }
    }
    [Rpc(SendTo.Server)]
    private void RequestPickUPServerRpc(ulong networkObjectId)
    {
        if(!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(networkObjectId,out NetworkObject target)){return;}
        if(!target.TryGetComponent(out PickableBase pickableItem)){return;}
        if(!pickableItem.CanBePickedUp){return;}
        pickableItem.PickUp();

    }

    private void HandleAnimationDone()
    {
        m_isInteracting=false;
    }

    private void Update()
    {
        if (!IsOwner){return;}
        Vector2 movementInput = m_playerInput.MovementInput;
        m_agentMover.Move(movementInput);
    }
}
