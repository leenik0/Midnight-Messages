using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CalendarDay : MonoBehaviour
{
    public List<CalendarEvent> events;
    public int day;
    public TextMeshProUGUI dayText;
    public GameObject eventCircle;


    void Awake()
    {
        dayText = gameObject.GetComponentInChildren<TextMeshProUGUI>();
        dayText.text = day.ToString();

    }

    public TextMeshProUGUI GetDayText()
    {
        return dayText;
    }

}
