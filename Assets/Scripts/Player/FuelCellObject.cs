using UnityEngine;

[CreateAssetMenu(fileName = "FuelCellObject", menuName = "Scriptable Objects/FuelCellObject")]
public class FuelCellObject : ScriptableObject
{
    public GameObject depletedFuelCell;
    public GameObject fullFuelCell;
}
