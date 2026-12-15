using TMPro;
using UnityEngine;
using UnityEngine.UI;

// a MonoBehaviour class that handles the formatting and display of individual TextMessage instances
public class SentMessage : MonoBehaviour
{
    // the maximum number of characters per line
    //private static float maxMessageWidth = 20;
    private TextMessage message;
    private RectTransform rect;

    public TMP_Text textComp;
    public Image imageComp;

    private VerticalLayoutGroup vertLayGroup;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(!textComp) { textComp = GetComponentInChildren<TMP_Text>(); }

        if (!imageComp) { imageComp = GetComponentInChildren<Image>(); }

        rect = GetComponent<RectTransform>();
        if(rect == null) { rect = ((RectTransform)(transform)); }

        vertLayGroup = GetComponent<VerticalLayoutGroup>();
    }

    // Update is called once per frame
    void Update()
    {
        if(((RectTransform)transform).rect.height != ((RectTransform)imageComp.transform).rect.height)
            ((RectTransform)transform).sizeDelta = new Vector2(0.1f, ((RectTransform)imageComp.transform).rect.height);
    }

    public void SetMessageProperties(TextMessage textMessage, bool align = false)
    {

        string text = textMessage.messageBody;
        if (textMessage.messageBody.Contains("(FAILURE)"))
        {
            text = text.Remove(text.IndexOf("(FAILURE)"), "(FAILURE)".Length);
        }
        if (textMessage.messageBody.Contains("(END)"))
        {
            text = text.Remove(textMessage.messageBody.IndexOf("(END)"), "(END)".Length);
        }

        textComp.text = text;



        message = textMessage;

        // makes textInfo.lineCount actually work lmao
        textComp.ForceMeshUpdate();

        //bool rightAligned;
        switch (message)
        {

            case PlayerMessage:
                imageComp.color = MessageManager.Instance.playerMessageColor;
                //rightAligned = true;
                break;
            case PartnerMessage:
                imageComp.color = MessageManager.Instance.partnerMessageColor;
                //rightAligned = false;
                break;
            default:
                Debug.Log("There's been an error sending a message");
                imageComp.color = Color.red;
                //rightAligned = true;
                break;

        }

        RectTransform imageRectTransform = imageComp.rectTransform;
        if (textComp.textInfo.lineCount == 1)
        {
            //    // make it so the width shrinks if the message is short
            imageRectTransform.sizeDelta = new Vector2((textComp.textBounds.size.x + textComp.textBounds.size.x * 0.1f), imageRectTransform.rect.height);
            textComp.rectTransform.sizeDelta = new Vector2((textComp.textBounds.size.x), textComp.rectTransform.rect.height);
            //imageRectTransform.sizeDelta = new Vector2((textComp.text.Length + 2) / imageRectTransform.rect.width, imageRectTransform.rect.height);
        }

        ((RectTransform)transform).sizeDelta = new Vector2(0.1f, imageRectTransform.rect.height);



        // sets name to message info
        gameObject.name = "Sent Message: " + (textMessage.messageBody.Length <= 10 ? textMessage.messageBody : textMessage.messageBody[..10] + "...");

        if(message.GetType() == typeof(PartnerMessage))
        {
            Storyboard.Instance.SendNextMessages();
        }
        if (message.GetType() == typeof(PlayerMessage) && Storyboard.Instance.playerChoosesMessages == false)
        {
            Storyboard.Instance.SendNextMessages();
        }
    }

    public TextMessage GetMessage()
    { return message; }


    // updates the message
    public void RevealMessage()
    {
        if (message.GetType() == typeof(PlayerMessage))
        {
            PlayerMessage castMessage = message as PlayerMessage;

            if (!(castMessage.messageBodyRevealed == null || castMessage.messageBody == ""))
            {
                string text = castMessage.messageBodyRevealed;
                if (castMessage.messageBodyRevealed.Contains("(FAILURE)"))
                {
                    text = text.Remove(text.IndexOf("(FAILURE)"), "(FAILURE)".Length);
                }
                textComp.text = text;

            }
        }
        else if (message.GetType() == typeof(PartnerMessage))
        {
            PartnerMessage castMessage = message as PartnerMessage;

            if (!(castMessage.messageBodyRevealed == null || castMessage.messageBody == ""))
            {
                string text = castMessage.messageBodyRevealed;
                if (castMessage.messageBodyRevealed.Contains("(FAILURE)"))
                {
                    text = text.Remove(text.IndexOf("(FAILURE)"), "(FAILURE)".Length);
                }
                textComp.text = text;

            }
        }

        textComp.ForceMeshUpdate();

        RectTransform imageRectTransform = imageComp.rectTransform;
        if (textComp.textInfo.lineCount == 1)
        {
            //    // make it so the width shrinks if the message is short
            imageRectTransform.sizeDelta = new Vector2((textComp.textBounds.size.x + textComp.textBounds.size.x * 0.1f), imageRectTransform.rect.height);
            textComp.rectTransform.sizeDelta = new Vector2((textComp.textBounds.size.x), textComp.rectTransform.rect.height);
            //imageRectTransform.sizeDelta = new Vector2((textComp.text.Length + 2) / imageRectTransform.rect.width, imageRectTransform.rect.height);
        }

        ((RectTransform)transform).sizeDelta = new Vector2(0.1f, imageRectTransform.rect.height);

    }
}
