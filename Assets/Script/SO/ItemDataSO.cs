using UnityEngine;
using System;
[CreateAssetMenu(fileName = "itemName", menuName = "Item/New item")]
public class ItemData : ScriptableObject
{
    [Header("General Settings")] public string ItemName;
    public Sprite icon;
    public string itemID;
}