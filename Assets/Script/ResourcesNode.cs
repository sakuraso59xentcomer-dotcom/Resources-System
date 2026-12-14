using UnityEngine;

public class ResourcesNode : MonoBehaviour
{
    [SerializeField] public HarvestableData _harvestableData;
    private int _currentHealth;
    private void Awake() => _currentHealth = _harvestableData.maxHealth;
    public void Damage(int damage)
    {
        int countDrop = _harvestableData.numbersDrop * damage;
        _currentHealth -= damage;
        InventoryController_new.Instance.itemContainer.AddListItem(_harvestableData.itemDrop, countDrop);
        InventoryController_new.Instance.UpdateSlot();
        PickupFeed.Instance.Add(_harvestableData.itemDrop, _harvestableData.numbersDrop);
        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            DeleteRec();
        }
    }
    private void DeleteRec()
    {
        RestartRecourceNew.Instance.ResourcesData(transform.position, transform.rotation, _harvestableData);
        GameObject parentObj = transform.parent.gameObject;
        Destroy(parentObj, 0.1f);
    }
}