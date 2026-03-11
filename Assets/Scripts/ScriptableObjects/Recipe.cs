using UnityEngine;


[CreateAssetMenu(fileName = "Recipe", menuName = "Crafting/Recipe", order = 0)]
public class Recipe : ScriptableObject
{
    public Item[] ingredients;
    public ItemInstance outputItem;
}
