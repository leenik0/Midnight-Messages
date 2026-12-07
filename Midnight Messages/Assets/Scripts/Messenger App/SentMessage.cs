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
        if(((RectTransform)transform).rect.height == 0)
            ((RectTransform)transform).sizeDelta = new Vector2(0.1f, ((RectTransform)imageComp.transform).rect.height);
    }

    public void SetMessageProperties(TextMessage textMessage, bool align)
    {
        textComp.text = textMessage.messageBody;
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
            imageRectTransform.sizeDelta = new Vector2((textComp.textBounds.size.x), imageRectTransform.rect.height);
            textComp.rectTransform.sizeDelta = new Vector2((textComp.textBounds.size.x), textComp.rectTransform.rect.height);
            //imageRectTransform.sizeDelta = new Vector2((textComp.text.Length + 2) / imageRectTransform.rect.width, imageRectTransform.rect.height);
        }
        //    //    imageRectTransform.offsetMin= new Vector2(imageRectTransform.offsetMin.x, 0);
        //    //    imageRectTransform.offsetMax= new Vector2(imageRectTransform.offsetMax.x, 0);

        //    //((RectTransform)textComp.transform).sizeDelta = new Vector2(0.5975f / 0.65f * imageRectTransform.rect.width, imageRectTransform.rect.height);
        //}

        ((RectTransform)transform).sizeDelta = new Vector2(0.1f, imageRectTransform.rect.height);

        //if (align && vertLayGroup)
        //{
        //    if (rightAligned)
        //    {
        //        vertLayGroup.childAlignment = TextAnchor.MiddleRight;
        //        imageRectTransform.position = new Vector3(4, imageRectTransform.position.y, imageRectTransform.position.z);
        //    }
        //    else
        //    {
        //        imageRectTransform.position = new Vector3(-0.95f, imageRectTransform.position.y, imageRectTransform.position.z);
        //        vertLayGroup.childAlignment = TextAnchor.MiddleLeft;
        //    }
        //    //Canvas.ForceUpdateCanvases();
        //    //LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)vertLayGroup.transform);
        //}



        // sets name to message info
        gameObject.name = "Sent Message: " + (textMessage.messageBody.Length <= 10 ? textMessage.messageBody : textMessage.messageBody[..10] + "...");

        if(message.GetType() == typeof(PartnerMessage))
        {
            Storyboard.Instance.SendNextMessages();
        }
    }

    public TextMessage GetMessage()
    { return message; }
}
