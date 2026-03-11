using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UICrafting : MonoBehaviour
{
    [SerializeField] private List<ItemInstance> items;
    [SerializeField] private List<Recipe> recipes;
    [SerializeField] private CraftingSystem craftingSystem;
    [SerializeField] private UIItem uIItemPrefab;
    [SerializeField] private Vector3 itemsOffset;
    [SerializeField] private RectTransform itemsStartingPosition,uIItemParent;
    
    [SerializeField] private StringEvent uITextEvent;
    
    private List<UIItem> selectedItems = new List<UIItem>();
    private List<UIItem>UIItems = new List<UIItem>(); // list of displayed items

    private void Awake()
    {
        for (int i = 0; i < items.Count; i++)
        {
            items[i] = Instantiate(items[i], gameObject.transform);
        }
    }

    private void AddItem(ItemInstance item)
    {
        ItemInstance addedItem = Instantiate(item, gameObject.transform);
        items.Add(addedItem);
        if(!addedItem.TryGetComponent(out ItemInstance itemInstance)) return;
        itemInstance.RegisterUsedDelegate(OnUsedItem);
    }
    private void RemoveItem(ItemInstance item)
    {
        items.Remove(item);
        // UIItems.Remove(item);
        if(!item.TryGetComponent(out ItemInstance itemInstance)) return;
        itemInstance.UnregisterUsedDelegate(OnUsedItem);
    }

    public void AddRecipe(Recipe recipe)
    {
        recipes.Add(recipe);
    }
    void DrawItems()
    {
        if (uIItemParent == null)
        {
            Debug.LogError("UI Item Parent is not set in UICrafting");
            return;
        }
        
        //Vector3 lastItemPosition= itemsStartingPosition.position;
        foreach (var item in items)
        {
            if(!item.TryGetComponent(out ItemInstance itemInstance)) continue;
            // skip if item is already displayed
            if (itemInstance.visible) continue;
            itemInstance.visible = true;
            
            var itemObject = Instantiate(uIItemPrefab,uIItemParent);
            itemObject.name = item.name;
            //itemObject.transform.position = itemsOffset+lastItemPosition;
            itemObject.item = itemInstance;
            itemObject.Ini();
            itemObject.Selected = false;
            itemObject.RegisterSelectDelegate(OnSelectItem);
            UIItems.Add(itemObject);
            
            //lastItemPosition = itemObject.transform.position;
        }
    }

    void OnEnable()
    {
        foreach (var item in items)
        {
            if(!item.TryGetComponent(out ItemInstance itemInstance)) continue;
            itemInstance.visible = false; // for safety in case it's not
            itemInstance.RegisterUsedDelegate(OnUsedItem);
        }

        foreach (var uiItem in UIItems)
        {
            uiItem.Selected = false; // same here
            uiItem.RegisterSelectDelegate(OnSelectItem);
        }
    }

    void OnDisable()
    {
        foreach (var item in items)
        {
            if(!item.TryGetComponent(out ItemInstance itemInstance)) continue;
            itemInstance.visible = false;
            itemInstance.UnregisterUsedDelegate(OnUsedItem);
        }

        foreach (var uiItem in UIItems)
        {
            uiItem.Selected=false;
            uiItem.UnregisterSelectDelegate(OnSelectItem);
        }
    }

    private void OnSelectItem(UIItem item)
    {
        Debug.Log("OnSelectItem");
        if (selectedItems.Contains(item))
        {
            selectedItems.Remove(item);
        }
        else
        {
            selectedItems.Add(item);
        }
    }

    private void OnUsedItem(ItemInstance item)
    {
        RemoveItem(item);
    }
    private void Start()
    {
        //itemsOffset.x += uIItemPrefab.GetComponent<RectTransform>().rect.width;
        DrawItems();
    }

    public void Craft()
    {
        Item[] itemsToCraft=new Item[selectedItems.Count];
        int i = 0;
        foreach (var selected in selectedItems)
        {
            itemsToCraft[i]=selected.item.item;
            i++;
        }
        string craftedItemName="";
        foreach (var recipe in recipes)
        {
            if (!CraftingSystem.CanCraft(itemsToCraft, recipe,out craftedItemName)) continue;
            var craftedItem = CraftingSystem.CraftItem(itemsToCraft, recipe, out craftedItemName);
            if (itemsToCraft != null)
            {
                foreach (var usedItem in selectedItems)
                {
                    usedItem.item.used=true;
                }

                itemsToCraft = null;
                AddItem(craftedItem); 
                DrawItems();
            }
        }

        uITextEvent.EventString = craftedItemName;
        // for some reason selectedItems need's to be copied again so I don't get runtime errors
        foreach (var t in selectedItems.ToList())
        {
            t.Selected=false;
        }
        selectedItems.Clear();
    }
}
