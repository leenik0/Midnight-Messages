using UnityEngine;

public class CalendarReturnButton : MonoBehaviour
{
    public GameObject currentPage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void DisableCurrent()
    {
        currentPage.SetActive(false);
    }
}
