using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// a class that manages adding messages to the viewport and the dialogue selection bar
public class MessageManager : MonoBehaviour
{
    // Implements the Singleton Pattern
    public static MessageManager Instance { get; private set; }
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


    [Header("Meters Values")]
    public ExhaustionMeter exhaustionMeter;
    public int exhaustionThreshold = 4;
    public RelationshipBehavior relationshipBehavior;

    private int numChildrenWhenExhausted = -1; // 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Update()
    {
        if (numChildrenWhenExhausted == -1)
        {
            if (exhaustionMeter && exhaustionMeter.getStatus() >= exhaustionThreshold)
            {
                numChildrenWhenExhausted = scrollContent.transform.childCount - 1;
            }
        }
    }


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

        if (message.messageBody.Contains("(R<0)"))
        {
            if(relationshipBehavior.getStatus() < 0)
            {
                message.SetMessageBody(message.messageBody.Remove(message.messageBody.IndexOf("(R<0)"), "(R<0)".Length));
                EndGame();

                Debug.Log("Relationship is bad, end game");
            }
            else
            {
                Debug.Log("Relationship is good, continue game");
                return;
            }
        }
        
        if (message.messageBody.Contains("(END)"))
        {
            message.SetMessageBody(message.messageBody.Remove(message.messageBody.IndexOf("(END)"), "(END)".Length));
            EndGame();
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

    
    public void RevealMessages(int index)
    {
        if (index < 0) { index = scrollContent.transform.childCount; }
        //Debug.Log("Child Count:" + scrollContent.transform.childCount);
        for (int i = index; i < scrollContent.transform.childCount; ++i)
        {
            SentMessage child = scrollContent.transform.GetChild(i).GetComponent<SentMessage>();
            Debug.Log("Child Found: " + child);
            if (child != null)
            {
                child.RevealMessage();
                Debug.Log("Revealed in Message Manager");
            }
        }
    }

    public bool gameOver = false;

    public void Sleep()
    {
        if(gameOver) { return; }

        RevealMessages(numChildrenWhenExhausted);
        if(DialogueSelector.Instance)
            DialogueSelector.Instance.ClearOptions();
        HourCounter.Instance.Pause();
        HourCounter.Instance.SetTime(8);
        exhaustionMeter.adjustExhaustion(-4);
        relationshipBehavior.alterStatusValue(-2);

        PlayerPrefs.SetInt("relationship", relationshipBehavior.getStatus());
        PlayerPrefs.SetInt("exhaustion", exhaustionMeter.getStatus());
    }

    public void EndGame()
    {
        gameOver = true;
        PlayerPrefs.SetInt("relationship", relationshipBehavior.getStatus());
        PlayerPrefs.SetInt("exhaustion", exhaustionMeter.getStatus());

        SceneTools.Instance.EndGame();
    }


    


    void Start()
    {
        if(SceneManager.GetActiveScene().buildIndex == 1)
        {
            PlayerPrefs.SetInt("relationship", 0);
            PlayerPrefs.SetInt("exhaustion", 0);
        }


        if (exhaustionMeter && PlayerPrefs.HasKey("exhaustion"))
        {
            exhaustionMeter.setExhaustion(PlayerPrefs.GetInt("exhaustion"));
        }

        if (relationshipBehavior && PlayerPrefs.HasKey("relationship"))
        {
            relationshipBehavior.setStatusValue(PlayerPrefs.GetInt("relationship"));
        }
    }

}