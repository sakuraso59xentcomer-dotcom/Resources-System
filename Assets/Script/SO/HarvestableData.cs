using UnityEngine;
[CreateAssetMenu(fileName = "Harvestable", menuName = "Mining/Harvestable Obj")]
public class HarvestableData : ScriptableObject
{
    public int maxHealth;
    public int numbersDrop;
    public float TimeRestartResources;
    // Note: ItemData is included here for demonstration purposes only. 
    // Feel free to replace it with your own item data class or ScriptableObject.
    [Tooltip("Demo ItemData placeholder. Replace with your own item class if needed.")]
    public ItemData itemDrop;

    public GameObject prefabObj;
}
