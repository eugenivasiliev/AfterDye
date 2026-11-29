using System.Collections.Generic;
using UnityEngine;

public class RespawnManager : MonoBehaviour
{
    [SerializeField] private static RespawnManager instance;
    public static RespawnManager Instance => instance;

    [SerializeField] private PlayerController player;
    [SerializeField] private List<Transform> respawnPoints;
    [SerializeField] private int currentRespawn;

    void Awake()
    {
        if(instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    public void Respawn()
    {
        player.transform.position = respawnPoints[currentRespawn].position;
        player.Combat.FullHeal();
    }

    public void SetRespawn(int index) => 
        currentRespawn = 0 <= index && index < respawnPoints.Count ? index : currentRespawn;
    public void SetRespawn(Transform transform) =>
        currentRespawn = respawnPoints.Contains(transform) ? respawnPoints.IndexOf(transform) : currentRespawn;
}
