using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "StringEvent", menuName = "Scriptable Objects/StringEvent")]
public class StringEvent : ScriptableObject
{
    
    public delegate void OnStringChangedDelegate(StringEvent stringEvent);
    private OnStringChangedDelegate onStringChangedDelegate;

    private void OnStringChanged(StringEvent stringEvent)
    {
        onStringChangedDelegate?.Invoke(stringEvent);
    }
    
    private string _eventString;
    public string EventString
    {
        get => _eventString;
        set
        {
            _eventString = value;
            OnStringChanged(this);
        }
    }
    public void RegisterStringEventDelegate(OnStringChangedDelegate onStringChanged)
    {
        onStringChangedDelegate += onStringChanged;
    }

    public void UnregisterStringEventDelegate(OnStringChangedDelegate onStringChanged)
    {
        onStringChangedDelegate -= onStringChanged;
    }
}
