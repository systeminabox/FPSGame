using System;
using UnityEngine;

public class RechargeZone : MonoBehaviour
{
    [SerializeField] private RechargePlayerTool rechargePlayerTool;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            rechargePlayerTool.StartRecharge();
            Debug.Log("Player entered recharge zone");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            rechargePlayerTool.StopRecharge();
            Debug.Log("Player exited recharge zone");
        }
    }
}
