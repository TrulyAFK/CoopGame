using System;
using UnityEngine;

public class InteractionDetector : MonoBehaviour
{
    [SerializeField] private float m_detectionRadius=3f;
    [SerializeField] private float m_detectionAngle=60f;
    [SerializeField] private LayerMask m_pickupLayer;
    private IInteractable m_closetInteractable;
    public IInteractable ClosestInteractable =>m_closetInteractable;
    private bool m_isOwner;
    public void Initialize(bool IsOwner){m_isOwner=IsOwner;}
    private void Update()
    {
        if(!m_isOwner){return;}
        DetectInteractables();
    }

    private void DetectInteractables()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position,m_detectionRadius,m_pickupLayer);
        float closetDistance = float.MaxValue;
        IInteractable canidate = null;

        foreach(Collider hit in hits)
        {
            IInteractable pickable = hit.GetComponent<IInteractable>();
            if(pickable==null){continue;}
            Vector3 dirToPickable=(hit.transform.position-transform.position).normalized;
            float angleToPickable = Vector3.Angle(transform.forward,dirToPickable);
            if(angleToPickable>m_detectionAngle*0.5f){continue;}
            float distance = Vector3.Distance(transform.position,hit.transform.position);
            if (distance < closetDistance)
            {
                closetDistance=distance;
                canidate=pickable;
            }
        }
        if (canidate != m_closetInteractable)
        {
            if(m_closetInteractable!=null){m_closetInteractable.ToggleSelection(false);}
            m_closetInteractable=canidate;
            if(m_closetInteractable!=null){m_closetInteractable.ToggleSelection(true);}
        }
    }
}
