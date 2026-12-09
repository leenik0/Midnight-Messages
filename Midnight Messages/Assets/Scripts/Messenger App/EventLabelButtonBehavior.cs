using UnityEngine;

public class EventLabelButtonBehavior : MonoBehaviour
{
    public CalendarEvent eventInstance;
    public CalendarEvent descriptionScreen;
    public ButtonBehavior buttonBehavior;
    void Awake()
    {
        buttonBehavior = GameObject.FindGameObjectWithTag("CalendarPageSwitch").GetComponent<ButtonBehavior>();
        // Im so sorry
        descriptionScreen = GameObject.FindGameObjectWithTag("CalendarPageSwitch").transform.GetChild(2).gameObject.GetComponent<CalendarEvent>();

    }
    public void SwitchToEventDescription()
    {
        buttonBehavior.OpenScreen(1);
        descriptionScreen.UpdateTitle(eventInstance.title);
        descriptionScreen.UpdateDescription(eventInstance.description);
            

    }
}
