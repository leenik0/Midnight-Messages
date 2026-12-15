using JetBrains.Annotations;
using TMPro;
using UnityEngine;

public class DisplayRelationship : MonoBehaviour
{

    public RelationshipBehavior behavior;
    private TMP_Text textComp;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textComp = GetComponent<TMP_Text>();

        if (behavior)
        {
            textComp.text = behavior.getStatus().ToString();
        }
    }
}
