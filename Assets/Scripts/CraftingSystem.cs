using UnityEngine;
using System.Linq;

public class CraftingSystem : MonoBehaviour
{
    public static ItemInstance CraftItem(Item[] items, Recipe recipe,out string outputItemText)
    {
        return !CanCraft(items,recipe,out outputItemText) ? null : recipe.outputItem;
    }

    // check if given items are indigents of recipe if not returns false
    public static bool CanCraft(Item[]items, Recipe recipe,out string outputItemText)
    {
        var checkedIngredients = recipe.ingredients.ToList();
        if(items.Length>checkedIngredients.Count)
        {
            outputItemText="Nothing Crafted";
            return false;
        }
        int containsCount = 0;
        foreach (Item item in items)
        {
            if(checkedIngredients.Contains(item)) 
            {
                checkedIngredients.Remove(item);
                containsCount++;
            }
        }

        if (containsCount == recipe.ingredients.Length)
        {
            outputItemText = $@"{recipe.outputItem.item.displayName} was crafted!";
            return true;
        }
        outputItemText = "Nothing Crafted";
        return false;
    }
}
