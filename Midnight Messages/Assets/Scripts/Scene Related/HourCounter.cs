using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HourCounter : MonoBehaviour
{
    public int hour = 21;
    private int hoursPassed = 0;
    public float secondsPerHour = 60f;
    public TMP_Text clockText;
    public ExhaustionMeter exhaustionMeter;
    public RelationshipBehavior relationshipBehavior;

    public GameObject sleepButton;
    public MessageManager messageManager;

    public static HourCounter Instance { get; private set; }
    void Awake()
    {
        if (!(Instance == null || Instance == this))
        {
            Destroy(this);
            Debug.LogWarning("HourCounter Instance Destroyed");
        }
        Instance = this;
    }

    private bool isPlaying = true;
    private float timer = 0f;

    void Start()
    {
        UpdateClockUI();
        if (SceneManager.GetActiveScene().buildIndex == 1)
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

    void Update()
    {
        //if (sleepButton && (0 <= hour && hour <= 21) && sleepButton.activeSelf == false)
        //{
        //    sleepButton.SetActive(true);
        //}

        if (isPlaying == false) { return; }

        timer += Time.deltaTime;

        if (timer >= secondsPerHour)
        {
            timer -= secondsPerHour;
            hour = (hour + 1) % 24;
            hoursPassed++;
            UpdateClockUI();
            if (hoursPassed > 3)
            {
                exhaustionMeter.adjustExhaustion(2);
                Debug.Log("Exhaustion: " + exhaustionMeter.getStatus());
            }
        }
    }

    void UpdateClockUI()
    {
        if (clockText == null) return;

        string period = hour >= 12 ? "PM" : "AM";
        int displayHour = hour % 12;
        if (displayHour == 0) displayHour = 12; // 0 = 12 AM

        clockText.text = $"{displayHour}:00 {period}";
    }

    public int getHoursPassed()
    {
        return hoursPassed;
    }

    public void SetTime(int hour)
    {
        this.hour = hour % 24;
        UpdateClockUI();
    }

    public void Pause()
    {
        isPlaying = false;
    }

    public void Play()
    {
        isPlaying = true;
    }

    public void Sleep()
    {
        if(messageManager.gameOver)
        {
            return;
        }
        messageManager.Sleep();
        if (DialogueSelector.Instance)
            DialogueSelector.Instance.ClearOptions();
        Pause();
        SetTime(8);
        exhaustionMeter.adjustExhaustion(-4);
        relationshipBehavior.alterStatusValue(-2);

        PlayerPrefs.SetInt("relationship", relationshipBehavior.getStatus());
        PlayerPrefs.SetInt("exhaustion", exhaustionMeter.getStatus());
    }

    public void SetSleepButtonActive(bool active)
    {
        if(sleepButton)
        {
            sleepButton.SetActive(active);
        }
    }
}
