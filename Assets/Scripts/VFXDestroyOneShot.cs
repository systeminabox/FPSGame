using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

[RequireComponent(typeof(VisualEffect))]
public class VFXDestroyOneShot : MonoBehaviour
{
    private VisualEffect _vfx;
    [SerializeField] private float bufferTime = 1f;
    private Coroutine _coroutine;
    private float _maxLifetime;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _vfx = GetComponent<VisualEffect>();
        _maxLifetime = _vfx.GetFloat("MaxLifetime");
        StartCoroutine(OnStopped());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator OnStopped()
    {
        yield return new WaitForSeconds(bufferTime + _maxLifetime);
        Destroy(gameObject);
    }
}
