using System.Collections;
using TMPro;
using UnityEngine;

public class UIStringEventText : MonoBehaviour
{
    [SerializeField]StringEvent stringEvent;
    [SerializeField]TextMeshProUGUI textMeshProUGUI;
    [SerializeField] private int displayTime = 5;

    void OnEnable()
    {
        stringEvent.RegisterStringEventDelegate(UpdateText);
    }

    void OnDisable()
    {
        stringEvent.UnregisterStringEventDelegate(UpdateText);
    }

    void UpdateText(StringEvent stringEvent)
    {
        textMeshProUGUI.text = stringEvent.EventString;
        StartCoroutine(ClearText());
    }
    IEnumerator ClearText()
    {
        yield return new WaitForSeconds(displayTime);
        textMeshProUGUI.text = "";
    }
}
