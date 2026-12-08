using UnityEngine;

public class TutorialTrigger : MonoBehaviour
{
    [Header("Tutorial Settings")]
    [TextArea(2, 5)]
    public string tutorialMessage;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered)
            return;

        if (other.CompareTag("Player"))
        {
            TutorialUIController tutorialUI =
                FindFirstObjectByType<TutorialUIController>();

            if (tutorialUI != null)
            {
                tutorialUI.ShowTutorial(tutorialMessage);
                hasTriggered = true;
            }
        }
    }
}
