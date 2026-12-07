
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class MouseHoverBehavior : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    public GameObject item;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //if(!item)
        //{
        //    item = transform.GetChild(0).gameObject;
        //}
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPointerEnter(PointerEventData data)
    {
        if (!item || item.IsDestroyed())
        {
            item = transform.GetChild(0).gameObject;
        }

        if (item)
        {
            item.transform.position = new Vector3(0, 0f, item.transform.position.z);
            item.SetActive(true);
        }
        else
            Debug.Log("Popup doesn't exist");
    }
    public void OnPointerExit(PointerEventData data)
    {
        if (!item || item.IsDestroyed())
        {
            item = transform.GetChild(0).gameObject;
        }

        if (item)
            item.SetActive(false);
        else
            Debug.Log("Popup doesn't exist");
    }
}
