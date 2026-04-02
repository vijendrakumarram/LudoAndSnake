using UnityEngine;
using Photon.Pun;

public class CharacterSpawner : MonoBehaviourPunCallbacks
{
    [Header("Player Prefab")]
    public GameObject playerPrefab;

    public override void OnJoinedRoom()
    {
        SpawnPlayer();
    }

    void SpawnPlayer()
    {
        if (playerPrefab == null)
        {
            Debug.LogError("Player Prefab not assigned!");
            return;
        }

        GameObject player = PhotonNetwork.Instantiate(
            playerPrefab.name,
            Vector3.zero,
            Quaternion.identity
        );

        Debug.Log("Player Spawned: " + player.name);
    }
}