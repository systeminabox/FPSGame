
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class TutorialUIController : MonoBehaviour
{
    [Header("Tutorial UI")]
    public GameObject tipPanel;
    public TMP_Text tutorialText;

    [Header("Hold Settings")]
    public float holdDuration = 1f;

    private float holdTimer = 0f;

    private void Start()
    {
        // Display the first tutorial when the level starts.
        tipPanel.SetActive(true);

        holdTimer = 0f;
    }

    private void Update()
    {
        // Do nothing if the tutorial panel is not available.
        if (tipPanel == null || !tipPanel.activeSelf)
            return;

        // Check if the player is holding the Left Mouse Button.
        if (Mouse.current != null &&
            Mouse.current.leftButton.isPressed)
        {
            holdTimer += Time.deltaTime;

            // Close the tutorial after the required hold duration.
            if (holdTimer >= holdDuration)
            {
                CloseTutorial();
            }
        }
        else
        {
            // Reset the timer if the player releases the mouse.
            holdTimer = 0f;
        }
    }

    public void ShowTutorial(string message)
    {
        if (tipPanel == null || tutorialText == null)
            return;

        // Change the tutorial message.
        tutorialText.text = message;

        // Reset the hold timer.
        holdTimer = 0f;

        // Display the tutorial panel.
        tipPanel.SetActive(true);
    }

    public void CloseTutorial()
    {
        holdTimer = 0f;

        // Hide only the tutorial panel.
        tipPanel.SetActive(false);
    }
}
