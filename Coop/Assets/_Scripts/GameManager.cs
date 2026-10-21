using UnityEngine;
using Unity.Netcode;
using Unity.VisualScripting;
public class GameManager : NetworkBehaviour
{
    [SerializeField]
    private MultiplayerUI m_multiplayerUI;
    private void Start()
    {
        m_multiplayerUI.OnStartHost += StartHost;
        m_multiplayerUI.OnStartClient += StartClient;
        m_multiplayerUI.OnDiconnectClient += DisconnectClient;
    }
    void StartHost()
    {
        m_multiplayerUI.DisableButtons();
        NetworkManager.StartHost();
    }
    void StartClient()
    {
        m_multiplayerUI.DisableButtons();
        NetworkManager.StartClient();
    }
    void DisconnectClient()
    {
        m_multiplayerUI.EnableButtons();
        NetworkManager.Shutdown();
    }
}
