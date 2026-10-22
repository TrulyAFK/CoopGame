using UnityEngine;
using Unity.Netcode;
using System;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
public class GameManager : NetworkBehaviour
{
    [SerializeField]
    private MultiplayerUI m_multiplayerUI;
    [SerializeField]
    private GameObject m_playerPrefab;
    [SerializeField]
    private List<ResourcePallet> m_pallets;
    private void Start()
    {
        m_multiplayerUI.OnStartHost += StartHost;
        m_multiplayerUI.OnStartClient += StartClient;
        m_multiplayerUI.OnDiconnectClient += DisconnectClient;
    }
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        if(!IsServer){return;}
        NetworkManager.OnClientConnectedCallback+=SpawnPlayer;
        NetworkManager.SceneManager.OnLoadEventCompleted+=HandleSceneLoadCompleted;
        foreach(ResourcePallet pallet in m_pallets)
        {
            pallet.OnPalletFilled+=CheckWinCondition;
        }
    }

    public override void OnNetworkPreDespawn()
    {
        base.OnNetworkSpawn();
        if(!IsServer){
            NetworkManager.OnClientConnectedCallback-=SpawnPlayer;
            NetworkManager.SceneManager.OnLoadEventCompleted-=HandleSceneLoadCompleted;
            foreach(ResourcePallet pallet in m_pallets)
        {
            pallet.OnPalletFilled-=CheckWinCondition;
        }
        }
        
    }

    private void HandleSceneLoadCompleted(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        foreach(ulong clientId in clientsCompleted)
        {
            SpawnPlayer(clientId);
        }
    }
    private void SpawnPlayer(ulong clientId)
    {
        if (NetworkManager.ConnectedClients[clientId].PlayerObject != null){return;}
        GameObject player = Instantiate(m_playerPrefab);
        player.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId,true);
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
    private void CheckWinCondition()
    {
        int points = 0;
        foreach(ResourcePallet pallet in m_pallets)
        {
            points += pallet.StacktecResoures;
        }
        if (points >= m_pallets.Count * 3)
        {
            NetworkManager.SceneManager.LoadScene(SceneManager.GetActiveScene().name,LoadSceneMode.Single);
        }
    }

}
