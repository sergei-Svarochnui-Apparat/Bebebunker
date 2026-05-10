using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class QuotaSystem : MonoBehaviour
{
    public static QuotaSystem Instance { get; private set; }
    public static event Action<QuotaTheme, int> OnQuotaUpdated;
    public static event Action OnQuotaCycleCompleted;

    private int daysPassed;
    [SerializeField] private int daysToChangeTheme = 3;
    [SerializeField] private int cycleBonusPoints = 1000;
    [SerializeField] private int startQuotaPoints = 0;
    [SerializeField] private int successfulClosedQuotaCycles = 0;
    [SerializeField] private int consecutiveSuccessfulQuotaCycles = 0;
    [SerializeField] private int maxSuccessStreakForBonus = 3;

    public static QuotaTheme currentTheme;
    public static int CurrentQuotaPoints { get; private set; }
    public static QuotaTheme CurrentBonusTheme { get; private set; }
    public static int CurrentBonusPercent { get; private set; }
    public static int CurrentSuccessStreak { get; private set; }
    public static int DaysUntilThemeChange
    {
        get
        {
            if (Instance == null)
                return 0;

            int totalDays = Mathf.Max(1, Instance.daysToChangeTheme);
            return Mathf.Max(0, totalDays - Instance.daysPassed);
        }
    }

    public enum QuotaTheme
    {
        HousingRepair,
        PerimeterRepair,
        FiltrationRepair
    }

    private void Start()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        successfulClosedQuotaCycles = Mathf.Max(0, successfulClosedQuotaCycles);
        consecutiveSuccessfulQuotaCycles = Mathf.Max(0, consecutiveSuccessfulQuotaCycles);
        maxSuccessStreakForBonus = Mathf.Max(1, maxSuccessStreakForBonus);
        CurrentSuccessStreak = Mathf.Min(consecutiveSuccessfulQuotaCycles, maxSuccessStreakForBonus);
        CurrentQuotaPoints = GetQuotaPointsForSuccessfulCycles(successfulClosedQuotaCycles);

        SelectNewThemeAndBonus();
        DayNightTimer.OnNight += AddTimeCount;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;

        DayNightTimer.OnNight -= AddTimeCount;
    }

    private void AddTimeCount()
    {
        daysPassed++;
        OnQuotaUpdated?.Invoke(currentTheme, CurrentQuotaPoints);

        if (daysPassed >= daysToChangeTheme)
        {
            bool quotaClosedSuccessfully = CurrentQuotaPoints <= 0;

            DestroyAllSimpleInteractors();

            if (quotaClosedSuccessfully)
            {
                successfulClosedQuotaCycles++;
                consecutiveSuccessfulQuotaCycles++;
            }
            else
            {
                consecutiveSuccessfulQuotaCycles = 0;
            }

            CurrentSuccessStreak = Mathf.Min(consecutiveSuccessfulQuotaCycles, maxSuccessStreakForBonus);
            OnQuotaCycleCompleted?.Invoke();
            daysPassed = 0;

            CurrentQuotaPoints = GetQuotaPointsForSuccessfulCycles(successfulClosedQuotaCycles);
            SelectNewThemeAndBonus();
        }
    }

    private int GetQuotaPointsForSuccessfulCycles(int closedCycles)
    {
        int safeClosedCycles = Mathf.Max(0, closedCycles);
        int safeCycleBonus = Mathf.Max(0, cycleBonusPoints);

        if (safeClosedCycles <= 0)
            return Mathf.Max(0, startQuotaPoints);

        return safeClosedCycles * safeCycleBonus;
    }

    private static void DestroyAllSimpleInteractors()
    {
        var interactors = FindObjectsOfType<SimpleInteractor>(true);

        foreach (var interactor in interactors)
        {
            if (interactor != null)
                Destroy(interactor.gameObject);
        }
    }

    private void SelectNewThemeAndBonus()
    {
        QuotaTheme previousTheme = currentTheme;
        Array themes = Enum.GetValues(typeof(QuotaTheme));

        QuotaTheme newTheme = (QuotaTheme)themes.GetValue(Random.Range(0, themes.Length));

        if (themes.Length > 1)
        {
            while (newTheme == previousTheme)
                newTheme = (QuotaTheme)themes.GetValue(Random.Range(0, themes.Length));
        }

        currentTheme = newTheme;
        CurrentBonusTheme = (QuotaTheme)themes.GetValue(Random.Range(0, themes.Length));
        CurrentBonusPercent = Random.Range(80, 110);
        OnQuotaUpdated?.Invoke(currentTheme, CurrentQuotaPoints);
    }

    public static float GetRewardMultiplierForTheme(QuotaTheme itemTheme)
    {
        return itemTheme == CurrentBonusTheme ? 1f + CurrentBonusPercent / 100f : 1f;
    }

    public static float GetConsecutiveSuccessRewardMultiplier()
    {
        int streak = Mathf.Max(0, CurrentSuccessStreak);
        return 1f + 0.1f * streak;
    }

    public static void ReduceQuotaPoints(int points)
    {
        if (points <= 0)
            return;

        CurrentQuotaPoints = Mathf.Max(0, CurrentQuotaPoints - points);
        OnQuotaUpdated?.Invoke(currentTheme, CurrentQuotaPoints);
    }
}
