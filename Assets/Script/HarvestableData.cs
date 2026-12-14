using UnityEngine;
[CreateAssetMenu(fileName = "Harvestable", menuName = "Mininng/Harvestable Obj")]
public class HarvestableData : ScriptableObject
{
    public string IDresources;
    public int maxHealth;
    public int numbersDrop;
    public float TimeRestartResources;
    public ItemData itemDrop;
    public GameObject VFXHit;
    public GameObject prefabObj;
}
