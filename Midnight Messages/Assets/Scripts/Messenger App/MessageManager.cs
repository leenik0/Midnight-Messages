using UnityEngine;
using UnityEngine.UI;

// a class that manages adding messages to the viewport and the dialogue selection bar
public class MessageManager : MonoBehaviour
{
    // Implements the Singleton Pattern
    public static MessageManager Instance { get; private set; }
    public RelationshipBehavior relationshipBehavior;
    void Awake()
    {
        if (!(Instance == null || Instance == this))
        {
            Destroy(this);
            Debug.LogWarning("MessageManager Instance Destroyed");
        }
        Instance = this;
    }


    private void OnEnable()
    {
        if (!(Instance == null || Instance == this))
        {
            Destroy(this);
            Debug.LogWarning("MessageManager Instance Destroyed");
        }
        Instance = this;
    }

    private void OnDisable()
    {
        Instance = null;
    }

    [Header("Destination Objects")]
    // allows adding messages to the content (SendMessage())
    public GameObject scrollContent;
    // the game object that provides a buffer between the last sent message and the dialogue option bar
    public GameObject bufferBottom;


    [Header("Message Options")]
    public SentMessage playerMessagePrefab;
    public SentMessage partnerMessagePrefab;
    public Color playerMessageColor = Color.lightBlue;
    public Color partnerMessageColor = Color.lightGray;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    //public void GiveOptions(PlayerMessage[] options)
    //{
    //    DialogueSelector.Instance.ReceiveOptions(options);
    //}

    public void SendTextMessage(TextMessage message, bool align = true)
    {
        if (message == null)
        {
            message = Random.Range(0, 10) % 2 == 0 ? new PlayerMessage() : new PartnerMessage();
        }

        //TODO: add an animation for the typing partner messages

        if(message.messageBody.Contains("(FAILURE)"))
        {
            message.SetMessageBody("Message Failed to Send");
        }

        SentMessage sentMessage;
        switch (message)
        {
            case PlayerMessage:
                sentMessage = Instantiate(playerMessagePrefab, scrollContent.transform);
                relationshipBehavior.alterStatusValue((message as PlayerMessage).relationshipDeltaRegular);
                Debug.Log("Relationship status: " + relationshipBehavior.getStatus());
                break;
            case PartnerMessage:
                sentMessage = Instantiate(partnerMessagePrefab, scrollContent.transform);
                break;

            default:
                Debug.Log("Invalid Message...");
                return;
        
        }

        
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)scrollContent.transform);

        sentMessage.SetMessageProperties(message, align);

        if (bufferBottom)
        {
            bufferBottom.transform.SetAsLastSibling();
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)scrollContent.transform);
        }

    }

    // Alternate Debug Tool
    public void Click()
    {
        SendTextMessage(null);
    }

    public void RevealMessages()
    {
        Debug.Log("Child Count:" + scrollContent.transform.childCount);
        for(int i = 0; i < scrollContent.transform.childCount; ++i)
        {
            SentMessage child = scrollContent.transform.GetChild(i).GetComponent<SentMessage>();
            Debug.Log("Child Found: " + child);
            if(child != null)
            {
                child.RevealMessage();
                Debug.Log("Revealed in Message Manager");
            }
        }
    }


    public void SendDebugMessages()
    {
        SendTextMessage(new PlayerMessage("September 30th, 1998"));

        SendTextMessage(new PartnerMessage("It's a day I'll never forget..."));

        SendTextMessage(new PlayerMessage("The cop inside me died that day."));

        SendTextMessage(new PartnerMessage("And that night, Raccoon City was wiped out. Thanks to the bioweapons created by Umbrella."));
    }
}
