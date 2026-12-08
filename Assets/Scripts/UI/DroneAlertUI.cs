
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class DroneAlertUI : MonoBehaviour
{
    [Header("Alert Panel")]
    public GameObject alertPanel;

    [Header("Drone Counter")]
    public TMP_Text droneCountText;

    // Tracks currently active drones
    private HashSet<GameObject> activeDrones = new HashSet<GameObject>();

    private void Start()
    {
        UpdateAlert();
    }

    // Called when a drone successfully spawns
    public void RegisterDrone(GameObject drone)
    {
        if (drone == null)
            return;

        if (activeDrones.Add(drone))
        {
            UpdateAlert();
        }
    }

    // Called when a drone is disabled or returned to the pool
    public void UnregisterDrone(GameObject drone)
    {
        if (drone == null)
            return;

        if (activeDrones.Remove(drone))
        {
            UpdateAlert();
        }
    }

    // Updates only the number
    private void UpdateAlert()
    {
        if (alertPanel == null || droneCountText == null)
        {
            Debug.LogWarning(
                "DroneAlertUI: Assign Alert Panel and Drone Count Text."
            );
            return;
        }

        int count = activeDrones.Count;

        if (count > 0)
        {
            droneCountText.text = count.ToString();
            alertPanel.SetActive(true);
        }
        else
        {
            alertPanel.SetActive(false);
        }
    }
}
