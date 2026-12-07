using UnityEngine;


public class Crosshair : MonoBehaviour
{
    RectTransform _rectTransform;
    
    public RectTransform RectTransform => _rectTransform;


    void Start()
    {
        _rectTransform = GetComponent<RectTransform>();
    }
}
