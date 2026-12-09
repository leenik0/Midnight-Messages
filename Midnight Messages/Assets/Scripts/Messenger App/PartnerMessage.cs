using UnityEngine;

public class PartnerMessage : TextMessage
{
    public PartnerMessage(string message, string revealedBody = "", float writeTime = 0) : base(message)
    {
        this.writeTime = writeTime;
        messageBodyRevealed = revealedBody;
    }

    public PartnerMessage() : base("This is a test partner message.")
    {
        writeTime = 0;
    }

    // the time it takes for the message to be sent, where a typing animation is displayed
    public float writeTime = 0;

    public string messageBodyRevealed;

    public void SetAdditionalAttributes(string revealedBody = null)
    {
        messageBodyRevealed = revealedBody;
    }

}
