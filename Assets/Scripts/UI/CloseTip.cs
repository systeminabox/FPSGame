using UnityEngine;
using UnityEngine.UI;

public class CloseTip : MonoBehaviour
{
    [SerializeField] private float maxHoldTime = 2f;
    private float holdTime;
    [SerializeField] private Image closeProgress;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        holdTime = maxHoldTime;
    }

    // Update is called once per frame
    void Update()
    {
        if (InputManager.Instance.PrimaryFireInput)
        {
            holdTime -= Time.deltaTime;
            closeProgress.fillAmount = holdTime / maxHoldTime;
            if (holdTime <= 0)
            {
                Destroy(gameObject);
            }
        }
        else
        {
            holdTime = maxHoldTime;
        }
    }
}
