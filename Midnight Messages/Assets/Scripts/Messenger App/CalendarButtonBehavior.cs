using UnityEngine;
using UnityEngine.UI;

public class CalendarButtonBehavior : MonoBehaviour
{
    public CalendarDay calendarDay;
    public ButtonBehavior buttonBehavior;
    public LoadDestroyEvents eventListing;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        buttonBehavior = GameObject.FindGameObjectWithTag("CalendarPageSwitch").GetComponent<ButtonBehavior>();
        // Im so sorry
        eventListing = GameObject.FindGameObjectWithTag("CalendarPageSwitch").transform.GetChild(1).gameObject.GetComponent<LoadDestroyEvents>();

    }
    public void SwitchToEventListing()
    {
        if (calendarDay.events.Count > 0)
        {
            buttonBehavior.OpenScreen(0);
            eventListing.LoadPage(calendarDay.events);
        }

    }
    
}
