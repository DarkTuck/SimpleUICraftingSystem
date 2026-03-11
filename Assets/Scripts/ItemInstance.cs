using UnityEngine;

public class ItemInstance : MonoBehaviour
{
    [HideInInspector]public bool visible;
    [HideInInspector]public Vector3 position;
    
    public Item item;
    private bool _used;

    public bool used
    {
        get => _used;
        set
        {
            _used = value;
            OnUsed();
            if(_used) visible = false;
        }
    }
    
    public delegate void OnUsedDelegate(ItemInstance item);
    private OnUsedDelegate onUsedDelegate;

    private void OnUsed()
    {
        onUsedDelegate?.Invoke(this);
        Destroy(gameObject);
    }

    public void RegisterUsedDelegate(OnUsedDelegate usedDelegate)
    {
        onUsedDelegate += usedDelegate;
    }
    public void UnregisterUsedDelegate(OnUsedDelegate usedDelegate)
    {
        onUsedDelegate -= usedDelegate;
    }
}
