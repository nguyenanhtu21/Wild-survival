using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public string itemDescription;
    public ItemType itemType;
    public int maxStack = 1;

    [Header("Optional Stats")]
    public FoodStat foodStat;
    public WeaponStat weaponStat;
}
