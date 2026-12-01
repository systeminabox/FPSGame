
using UnityEngine;

public class PlayerSpawnManager : MonoBehaviour
{
    [Header("Player Reference")]
    public Transform player;

    private void Start()
    {
        if (player == null)
        {
            Debug.LogError("Player Spawn Manager: Player is not assigned!");
            return;
        }

        // Get the player's Character Controller.
        CharacterController controller =
            player.GetComponent<CharacterController>();

        // Temporarily disable the Character Controller.
        if (controller != null)
        {
            controller.enabled = false;
        }

        // Move the player to this spawn point.
        player.SetPositionAndRotation(
            transform.position,
            transform.rotation
        );

        // Re-enable the Character Controller.
        if (controller != null)
        {
            controller.enabled = true;
        }

        Debug.Log("Player successfully moved to spawn point!");
    }
}
