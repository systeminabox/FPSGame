using Inventory;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReactorController : MonoBehaviour
{
    public FuelCellObject fuelCellObject;
    public int fuelCellToWin = 2;
    
    public int FullFuelCellCount { get; private set; } = 0;

    public GameObject leftCell;
    public GameObject rightCell;
    InventoryContainer inventoryContainer;
    public string fuelCellItemName = "fuelCell";

    public AudioClip fuelCellPlaceSound;
    public AudioClip noFuelCellSound;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventoryContainer = GameManager.Instance.Player.GetComponent<InventoryContainer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    
    
    public void AddFuelCell()
    {
        if (inventoryContainer)
        {
            if (inventoryContainer.RemoveItem(fuelCellItemName))
            {
                FullFuelCellCount++;
                
                if(fuelCellPlaceSound) AudioManager.Instance.PlaySfx(fuelCellPlaceSound);
                if (FullFuelCellCount >= fuelCellToWin)
                {
                    Debug.Log("You win!");
                    rightCell.SetActive(false);
                    var rfc = Instantiate(fuelCellObject.fullFuelCell, rightCell.transform.parent, false);
                    rfc.transform.position = rightCell.transform.position;
                    
                    SceneManager.LoadScene(3);
                    
                       


                    return;
                }

                if (FullFuelCellCount == fuelCellToWin / 2)
                {
                    leftCell.SetActive(false);
                    var lfc = Instantiate(fuelCellObject.fullFuelCell, leftCell.transform.parent, false);
                    lfc.transform.position = leftCell.transform.position;
                    
                }
            }
            else
            {
                if(noFuelCellSound) AudioManager.Instance.PlaySfx(noFuelCellSound);
            }
        }
        
        
        
    }
}
