using System.Collections;
using UnityEngine;

public class CraftingTerminal : MonoBehaviour
{
    Interactable interactable;
    CraftingTerminalUI craftingUI;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interactable = GetComponent<Interactable>();
        craftingUI = FindAnyObjectByType<CraftingTerminalUI>();
        Debug.Log(craftingUI);
        craftingUI.onCraftingWindowClosed += CloseCraftingUI;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenCraftingUI(bool open)
    {
        craftingUI.OpenCraftingUI(open);
    }
    
    void CloseCraftingUI()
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
