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
        // Or your method of adding a resource:
        // inventory.AddItem(itemData, amount);
        Debug.Log("add: " + _harvestableData.itemDrop.name + " count: " + countDrop);
        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            DeleteRec();
        }
    }
    private void DeleteRec()
    {
        RestartRecourceNew.Instance.ResourcesData(transform.position, transform.rotation, _harvestableData);
        Destroy(gameObject, 0.1f);
    }
}