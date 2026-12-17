using System.Runtime.InteropServices;
using TMPro;
using Unity.XR.GoogleVr;
using UnityEngine;

public class ChangeCurrentDayColor : MonoBehaviour
{
    public Color DefaultTextColor;
    public Color CurrentDayColor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        Calendar calendar = GameObject.FindGameObjectWithTag("Calendar").GetComponent<Calendar>();
        for (int i = 0; i < calendar.calendarDays.Length; i++)
        {
            CalendarDay day = calendar.calendarDays[i];
            UpdateTextColor(day, calendar);
            UpdateEventCircle(day);
        }


    }

    void UpdateTextColor(CalendarDay day, Calendar calendar)
    {
        if(day == null) { return; }

        TextMeshProUGUI text = day.dayText;
        if (day.day == calendar.currentDay)
        {
            text.color = CurrentDayColor;
        }
        else
        {
            text.color = DefaultTextColor;
        }

    }
    void UpdateEventCircle(CalendarDay day)
    {
        if(day == null) { return; }

        if (day.events.Count > 0)
        {
            day.eventCircle.SetActive(true);
        }
        else
        {
            day.eventCircle.SetActive(false);
        }
    }
}
