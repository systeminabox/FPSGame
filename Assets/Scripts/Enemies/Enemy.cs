
using UnityEngine;
using UnityEngine.AI;

public class Enemy : PoolableObject
{
    public EnemyMovement Movement;
    public NavMeshAgent Agent;
    public BasicBody Body;
    public EnemyScriptableObject Config;
    public AttackRadius AttackRadius;

    // Drone alert tracking
    private DroneAlertUI droneAlertUI;
    private bool registeredInAlert = false;

    public virtual void OnEnable()
    {
        SetupAgentFromConfig();
    }

    public override void OnDisable()
    {
        // Remove enemy from the drone counter
        if (registeredInAlert && droneAlertUI != null)
        {
            droneAlertUI.UnregisterDrone(gameObject);
        }

        registeredInAlert = false;
        droneAlertUI = null;

        base.OnDisable();

        Agent.enabled = false;
    }

    // Register enemy when successfully spawned
    public void RegisterDroneAlert()
    {
        if (registeredInAlert)
            return;

        droneAlertUI = FindFirstObjectByType<DroneAlertUI>();

        if (droneAlertUI != null)
        {
            droneAlertUI.RegisterDrone(gameObject);
            registeredInAlert = true;
        }
        else
        {
            Debug.LogWarning("No DroneAlertUI found in the scene.");
        }
    }

    public virtual void SetupAgentFromConfig()
    {
        Agent.speed = Config.Speed;
        Agent.acceleration = Config.acceleration;
        Agent.angularSpeed = Config.angularSpeed;
        Agent.areaMask = Config.areaMask;
        Agent.avoidancePriority = Config.avoidancePriority;
        Agent.baseOffset = Config.BaseOffset;
        Agent.height = Config.Height;
        Agent.obstacleAvoidanceType = Config.ObstacleAvoidanceType;
        Agent.radius = Config.Radius;
        Agent.stoppingDistance = Config.StoppingDistance;

        Movement.updateSpeed = Config.AIPathUpdateInterval;
        AttackRadius.damage = Config.damage;
        AttackRadius.sphereCollider.radius = Config.attackRange;

        Body.Initialize(Config.health);
    }
}
