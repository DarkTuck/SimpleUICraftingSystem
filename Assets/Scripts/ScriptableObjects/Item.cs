using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Crafting/Item")]
public class Item : ScriptableObject
{
    public int damage;
    public int range;
    public int recoil;
    public int durability;
    public int value;
    public new string displayName;
    public Sprite sprite;
}
