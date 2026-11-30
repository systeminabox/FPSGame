using System.Collections;
using UnityEngine;

public class RechargePlayerTool : MonoBehaviour
{
    
    public float chargePerSecond = 1f;
    
    private PlayerMine playerMine;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMine = GameManager.Instance.Player.GetComponent<PlayerMine>();
        if(!playerMine) Debug.LogError("Player does not have a mine script!");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void StartRecharge()
    {
        StartCoroutine(Recharge());
    }
    public void StopRecharge()
    {
        StopCoroutine(Recharge());
    }

    public IEnumerator Recharge()
    {
        if(!playerMine) yield break;
        while (true)
        {
            playerMine.ChangeCharge(chargePerSecond * Time.deltaTime);
            yield return null;
        }
    }
}
