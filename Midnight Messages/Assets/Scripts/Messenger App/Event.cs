using TMPro;
using UnityEditor;
using UnityEngine;

public class CalendarEvent : MonoBehaviour
{
    public string title;
    public string description;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;

    public void UpdateTitle(string text)
    {
        title = text;
        if (titleText)
        {
            titleText.text = text;
        }


    }
    public void UpdateDescription(string text)
    {
        description = text;
        if (descriptionText)
        {
            descriptionText.text = text;
        }
        

    }
}
