using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
public class Calendar : MonoBehaviour
{
    [Tooltip("Day out of 28 because this is set in the perfect month of FEBRURARY")]
    public int currentDay = 1;
    [Tooltip("Everyday Flooded with Events")]
    public CalendarDay[] calendarDays;


    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
    void Start()
    {
        // day 2
        AddEvent("Hang Out With the Homies", "We plan to go on a walk through the local park!", 2);
        AddEvent("Slime out the ops", "Top Secret Assassination Plan", 2);

        // day 18
        AddEvent("Find Missing Father", "He hid for 30 years", 18);

    }
    
    void AddEvent(string title, string description, int day)
    {
        GameObject eventObject = new GameObject();
        eventObject.AddComponent<CalendarEvent>();
        CalendarEvent eventComponent = eventObject.GetComponent<CalendarEvent>();
        eventComponent.UpdateTitle(title);
        eventComponent.UpdateDescription(description);
        calendarDays[day - 1].events.Add(eventComponent);
    }

    public int GetCurrentDay()
    {
        return currentDay;
    }
}
