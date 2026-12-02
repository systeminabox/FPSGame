using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CloseTip : MonoBehaviour
{
    [SerializeField] private float maxHoldTime = 2f;
    private float holdTimer;
    [SerializeField] private Image closeProgress;
    [SerializeField] private GameObject panel;
    Interactable interactable;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        holdTimer = 0;
        interactable = GetComponent<Interactable>();
    }

    void OnEnable()
    {
        holdTimer = 0;
        interactable = GetComponent<Interactable>();
    }

    // Update is called once per frame
    void Update()
    {
        if (InputManager.Instance.PrimaryFireInput)
        {
            holdTimer += Time.deltaTime;
            
            if (holdTimer >= maxHoldTime)
            {
                panel.SetActive(false);
                Close();
            }
        }
        else
        {
            
            if (holdTimer <= 0f)
            {
                holdTimer = 0f;
            }
            else
            {
                holdTimer -= Time.deltaTime;
            }
        }

        
        
        closeProgress.fillAmount = holdTimer / maxHoldTime;
    }
    
    void Close()
    {
        Debug.Log("Closing crafting UI after delay");
        StartCoroutine(Delay());
    }

    IEnumerator Delay()
    {
        yield return null;
        Debug.Log("Closing crafting UI");
        yield return null;
        interactable.InteractForceToState(false);
    }
}
