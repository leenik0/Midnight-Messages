using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class LoadDestroyEvents : MonoBehaviour
{
    public GameObject VerticalLayout;
    public GameObject TopBuffer;
    public GameObject EventTitlePrefab;
    public GameObject LinePrefab;
    
    public void LoadPage(List<CalendarEvent> events)
    {
        DestroyEvents();
        LoadEvents(events);
    }
    void LoadEvents(List<CalendarEvent> events)
    {
        Instantiate(TopBuffer, VerticalLayout.transform);

        foreach (CalendarEvent calendarEvent in events)
        {
            if (calendarEvent)
            {
                GameObject eventTitle = Instantiate(EventTitlePrefab, VerticalLayout.transform);
                CalendarEvent eventComponent = eventTitle.GetComponent<CalendarEvent>();
                eventComponent.UpdateTitle(calendarEvent.title);
                eventComponent.UpdateDescription(calendarEvent.description);

                Instantiate(LinePrefab, VerticalLayout.transform);
                }
            
        }
    }
    
    void DestroyEvents()
    {
        foreach (Transform child in VerticalLayout.transform) {
            Destroy(child.gameObject);
    }
    }
}
