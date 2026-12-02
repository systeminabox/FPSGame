
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

public class TutorialUIController : MonoBehaviour
{
    [Header("Tutorial UI")]
    public GameObject tipPanel;
    public TMP_Text tutorialText;

    [Header("Hold Settings")]
    public float holdDuration = 1f;
    [SerializeField] private Image closeProgress;


    private float holdTimer = 0f;

    private void Start()
    {
        // Display the first tutorial when the level starts.
        tipPanel.SetActive(true);
        InputManager.Instance.SetPlayerCanMove(false);

        holdTimer = 0f;
    }

    private void Update()
    {
        if (InputManager.Instance.PrimaryFireInput)
        {
            holdTimer += Time.deltaTime;
            
            if (holdTimer >= holdDuration)
            {
                tipPanel.SetActive(false);
                InputManager.Instance.SetPlayerCanMove(true);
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

        
        
        closeProgress.fillAmount = holdTimer / holdDuration;
    }

    
}
