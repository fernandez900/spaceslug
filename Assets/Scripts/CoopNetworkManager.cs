using UnityEngine;

namespace SpaceSlug
{
    /// <summary>
    /// Placeholder Co-op Network Manager.
    /// Install "Netcode for GameObjects" + "Unity Transport" via Unity Package Manager
    /// to bind Host / Client / Relay online sessions.
    /// </summary>
    public class CoopNetworkManager : MonoBehaviour
    {
        public string roomCode = "SLUG01";
        public int maxPlayers = 4;

        public void StartHost()
        {
            Debug.Log($"[SpaceSlug] Starting Online Co-op Host (Max {maxPlayers} players)...");
        }

        public void JoinByCode(string code)
        {
            roomCode = code;
            Debug.Log($"[SpaceSlug] Joining Online Co-op Room: {roomCode}...");
        }
    }
}
