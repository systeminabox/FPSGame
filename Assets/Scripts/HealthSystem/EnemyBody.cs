using System;
using Inventory;
using UnityEngine;
using UnityEngine.VFX;

[Serializable]
public struct DroppedItem
{
    public ItemDefinition item;
    public int quantity;
    public VisualEffect effectPrefab;
}

public class EnemyBody : BasicBody
{
    [SerializeField]
    DroppedItem[] itemsDroppedOnDeath;
    public VisualEffect deathEffectPrefab;
    

    protected override void HandleDeath()
    {
        foreach (var item in itemsDroppedOnDeath)
        {
            InventoryManager.Instance.playerInventoryContainer.AddItem(item.item, item.quantity);
            if (item.effectPrefab)
            {
                var effect = Instantiate(item.effectPrefab, transform.position, transform.rotation);
                effect.SetVector3("Target", transform.position);
            }
        }

        if (deathEffectPrefab)
        {
            var effect = Instantiate(deathEffectPrefab, transform.position, transform.rotation);
            effect.SetVector3("Target", transform.position);
        }
        
        base.HandleDeath();
    }
}
