using Unity.Netcode;
using UnityEngine;

public class CameraFollow : NetworkBehaviour
{
    private Camera m_camera;
    Vector3 m_offsetFromPlayer;
    Vector3 m_originPos;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        if(!IsOwner){return;}
        m_camera = Camera.main;
        m_originPos = m_camera.transform.position;
        m_offsetFromPlayer = transform.position - m_camera.transform.position;
    }
    public override void OnNetworkDespawn()
    {
        if(IsOwner&&m_camera!=null)
        {
            m_camera.transform.position=m_originPos;
        }
        base.OnNetworkDespawn();
    }

    private void LateUpdate()
    {
        if (IsOwner && m_camera != null)
        {
            m_camera.transform.position=transform.position-m_offsetFromPlayer;
        }
    }
}
