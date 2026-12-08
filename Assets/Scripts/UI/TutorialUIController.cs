using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class TutorialUIController : MonoBehaviour
{
    [Header("Tutorial UI")]
    public GameObject tipPanel;
    public TMP_Text tutorialText;

    [Header("Hold Settings")]
    public float holdDuration = 1f;
    [SerializeField] private Image closeProgress;

    private float holdTimer = 0f;
    private bool isShowingTutorial = false;

    // Stores additional tutorials if one is already showing.
    private Queue<string> tutorialQueue = new Queue<string>();

    private void Start()
    {
        // Display the first tutorial when the level starts.
        tipPanel.SetActive(true);

        isShowingTutorial = true;
        holdTimer = 0f;

        InputManager.Instance.SetPlayerCanMove(false);
    }

    private void Update()
    {
        if (!isShowingTutorial)
            return;

        if (InputManager.Instance.PrimaryFireInput)
        {
            holdTimer += Time.deltaTime;

            if (holdTimer >= holdDuration)
            {
                CloseTutorial();
            }
        }
        else
        {
            holdTimer -= Time.deltaTime;
            holdTimer = Mathf.Max(0f, holdTimer);
        }

        if (closeProgress != null)
        {
            closeProgress.fillAmount = holdTimer / holdDuration;
        }
    }

    // Called by tutorial trigger zones.
    public void ShowTutorial(string message)
    {
        // If another tutorial is already showing, queue this one.
        if (isShowingTutorial)
        {
            tutorialQueue.Enqueue(message);
            return;
        }

        DisplayTutorial(message);
    }

    private void DisplayTutorial(string message)
    {
        tutorialText.text = message;

        tipPanel.SetActive(true);

        isShowingTutorial = true;
        holdTimer = 0f;

        InputManager.Instance.SetPlayerCanMove(false);
    }

    private void CloseTutorial()
    {
        // Show the next queued tutorial if one exists.
        if (tutorialQueue.Count > 0)
        {
            string nextMessage = tutorialQueue.Dequeue();

            DisplayTutorial(nextMessage);
            return;
        }

        tipPanel.SetActive(false);

        isShowingTutorial = false;
        holdTimer = 0f;

        InputManager.Instance.SetPlayerCanMove(true);

        if (closeProgress != null)
        {
            closeProgress.fillAmount = 0f;
        }
    }
}
