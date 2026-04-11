using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private TMPro.TextMeshProUGUI messageText;
    public static HUD Instance { get; private set; }
    public static float PersonalMoney { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        messageText.gameObject.SetActive(false);
    }

    public void ShowMessage(string message)
    {
        messageText.text = message;
        messageText.gameObject.SetActive(true);
    }

    public void HideMessage(string message)
    {
        messageText.gameObject.SetActive(false);
    }

    public static void SetPersonalMoney(float value)
    {
        PersonalMoney = RoundMoney(value);
    }

    public static void AddPersonalMoney(float value)
    {
        if (Mathf.Approximately(value, 0f))
            return;

        SetPersonalMoney(PersonalMoney + value);
    }

    public static void ApplyDeathPenaltyToPersonalMoney()
    {
        SetPersonalMoney(PersonalMoney * 0.5f);
    }

    private static float RoundMoney(float value)
    {
        return Mathf.Round(value * 10f) / 10f;
    }
}
