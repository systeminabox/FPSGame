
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
    [SerializeField] private LayerMask mineVfxLayer;
    [SerializeField] private Transform mineRoot;
    
    [SerializeField] private Crosshair crosshair;

    [SerializeField] private LaserBeam laserBeam;
    
    [SerializeField] private Image chargeBar;
    [SerializeField] private GameObject chargeDepletedUI;

    [SerializeField] private GameObject impactEffectPrefab;
    [SerializeField] private float impactOffset = 0.1f;
    [SerializeField] private AudioClip impactSound;
    
    private GameObject _impactEffect;
    public float maxCharge = 100f;
    public float chargeCostPerMineTick = 1f;
    private float _charge;
    public float Charge => _charge;
    
    private bool canPlaySFX = true;

    private Vector2 _crosshairStartPos;
    
    private void Start()
    {
        if(mineRoot == null) mineRoot = transform;
        mineTimer = mineCooldown;
        
        _charge = maxCharge;
        if(chargeBar == null) Debug.LogError("No charge bar found");    
        
        _crosshairStartPos = crosshair.transform.position;
        
        chargeDepletedUI.SetActive(false);
        chargeBar.fillMethod = Image.FillMethod.Horizontal;
        chargeBar.fillAmount = _charge / maxCharge;
        
        _impactEffect = Instantiate(impactEffectPrefab, Vector3.zero, Quaternion.identity);
        _impactEffect.SetActive(false);
    }

    IEnumerator ResetAudio()
    {
        var introLength = (double)impactSound.samples / (double)impactSound.frequency;
        yield return new WaitForSeconds((float)introLength);
        canPlaySFX = true;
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

            
            
            var didHit = PhysicsHelper.Raycast(mineRoot, mineRoot.forward, interactRange, out RaycastHit hit, mineLayer, QueryTriggerInteraction.Ignore);
            
            var didVfxHit = PhysicsHelper.Raycast(mineRoot, mineRoot.forward, interactRange, out RaycastHit vfxHit, mineVfxLayer, QueryTriggerInteraction.Ignore);
            //Debug.Log(vfxHit.point);
            
            laserBeam.SetActive(true);
            if (didVfxHit)
            {
                if (impactSound)
                {
                    if (canPlaySFX)
                    {
                        canPlaySFX = false;
                        StartCoroutine(ResetAudio());
                        AudioManager.Instance.PlaySfx(impactSound);
                    }
                    
                }
            }
            
            var maxRange = mineRoot.position + mineRoot.forward * interactRange;
            var pos = vfxHit.point - (mineRoot.forward * impactOffset);
            if (!didVfxHit) pos = maxRange;
            var v = pos - mineRoot.position;
            var length = v.magnitude;
            var rotation = Quaternion.LookRotation((v/length).normalized);
            _impactEffect.SetActive(didVfxHit);
            _impactEffect.transform.position = pos;
            _impactEffect.transform.rotation = rotation;
            laserBeam.UpdateSpline(mineRoot.position, pos);
            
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
            StopCoroutine(ResetAudio());
            canPlaySFX = true;
            AudioManager.Instance.StopSfx(impactSound);
            _impactEffect.SetActive(false);
            mineTimer = mineCooldown;
            laserBeam.SetActive(false);
            
            
            
        }
        
        //place crosshair 
        
        var didCrosshairHit = PhysicsHelper.Raycast(mineRoot, mineRoot.forward, interactRange, out RaycastHit crosshairHit, mineVfxLayer, QueryTriggerInteraction.Ignore);
        Vector2? crossHairPos = PhysicsHelper.GetScreenSpaceFromWorldSpace(crosshairHit.point);
        if(crossHairPos.HasValue && didCrosshairHit)
        {
            crosshair.transform.position = crossHairPos.Value;
        }
        else
        {
            crosshair.transform.position = _crosshairStartPos;
            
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
