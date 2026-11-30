
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMine: MonoBehaviour
{
    
    private Coroutine mineCoroutine;
    [SerializeField]private float mineCooldown = 0.5f;
    [SerializeField]private float interactRange = 10f;
    private GameObject currentTarget;
    private float mineTimer;
    [SerializeField]private float mineDamage = 10f;
    [SerializeField]private LayerMask mineLayer;
    [SerializeField] private Transform mineRoot;

    [SerializeField] private LaserBeam laserBeam;
    
    [SerializeField] private Image chargeBar;
    [SerializeField] private GameObject chargeDepletedUI;
    
    public float maxCharge = 100f;
    public float chargeCostPerMineTick = 1f;
    private float _charge;
    public float Charge => _charge;
    
    private void Start()
    {
        if(mineRoot == null) mineRoot = transform;
        mineTimer = mineCooldown;
        
        _charge = maxCharge;
        if(chargeBar == null) Debug.LogError("No charge bar found");    
        
        chargeDepletedUI.SetActive(false);
        chargeBar.fillMethod = Image.FillMethod.Horizontal;
        chargeBar.fillAmount = _charge / maxCharge;
    }

    private void Update()
    {
        if (InputManager.Instance.PrimaryFireInput)
        {
            if (_charge - chargeCostPerMineTick <= 0)
            {
                Debug.Log("Not enough charge");
                StartCoroutine(ShowChargeDepletedUI());
                return;
            }
            
            var didHit = PhysicsHelper.Raycast(mineRoot, mineRoot.forward, interactRange, out RaycastHit hit, mineLayer);
            laserBeam.SetActive(true);
            laserBeam.UpdateSpline(mineRoot.position, mineRoot.position + mineRoot.forward * interactRange);
            
            if (didHit)
            {
                currentTarget = hit.collider.gameObject;
            }
            else
            {
                currentTarget = null;
            }
            
            if (currentTarget != null)
            {
                mineTimer -= Time.deltaTime;
                if (mineTimer <= 0)
                {
                    mineTimer += mineCooldown;
                    var resource = currentTarget.GetComponentInParent<BasicBody>();
                    if (resource != null)
                    {
                        resource.TakeDamage(mineDamage);
                        resource.OnDeath += () => { currentTarget = null; };
                        _charge -= chargeCostPerMineTick;
                        if (_charge <= 0) _charge = 0;
                        chargeBar.fillAmount = _charge / maxCharge;
                    }
                }
            }
            else
            {
                mineTimer = mineCooldown;
            }
        }
        else
        {
            currentTarget = null;
            mineTimer = mineCooldown;
            laserBeam.SetActive(false);
        }
    }
    
    IEnumerator ShowChargeDepletedUI()
    {
        chargeDepletedUI.SetActive(true);
        yield return new WaitForSeconds(2f);
        chargeDepletedUI.SetActive(false);
    }

    public bool ChangeCharge(float delta)
    {
        if(_charge + delta <= 0)
        {
            Debug.LogError("Not enough charge");
            return false;
        };
        
        _charge += delta;
        if (_charge > maxCharge) _charge = maxCharge;
        if (_charge < 0) _charge = 0;
        if(chargeBar)
            chargeBar.fillAmount = _charge / maxCharge;
        return true;
    }

    
}
