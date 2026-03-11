using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIItem : MonoBehaviour, IPointerClickHandler
{
    public ItemInstance item;
    private Image _image;

    private bool _selected;
    public bool Selected
    {
        get => _selected;
        set
        {
            _selected = value;
            OnSelected();
        }
    }
    
    public delegate void OnSelectItemDelegate(UIItem item);

    private OnSelectItemDelegate onSelectItemDelegate;

    private void OnSelected()
    {
        //_selected = !_selected;
        if (_image != null) _image.color = _selected ? Color.gray : Color.white;
        onSelectItemDelegate?.Invoke(this);
    }

    public void RegisterSelectDelegate(OnSelectItemDelegate selectItemDelegate)
    {
        onSelectItemDelegate += selectItemDelegate;
    }

    public void UnregisterSelectDelegate(OnSelectItemDelegate selectItemDelegate)
    {
        onSelectItemDelegate -= selectItemDelegate;
    }
    
    public void Ini()
    {
        gameObject.TryGetComponent(out _image);
        item.RegisterUsedDelegate(OnUsed);
        RectTransform rectTransform = GetComponent<RectTransform>();
        item.position = rectTransform.position;
        if(item.item.sprite != null)
        {
            gameObject.GetComponent<Image>().sprite = item.item.sprite;
        }
        else
        {
            gameObject.GetComponentInChildren(typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>().text = item.item.displayName;
        }
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log(item.name);
        Selected = !Selected;
    }

    void OnUsed(ItemInstance returnItem)
    {
        item.UnregisterUsedDelegate(OnUsed);
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        item.used = true;
    }
}