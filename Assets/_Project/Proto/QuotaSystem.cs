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

    public static QuotaTheme currentTheme;
    public static int CurrentQuotaPoints { get; private set; }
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
        HousingRepair,    // ремонт жилого модуля
        PerimeterRepair,  // ремонт периметра
        FiltrationRepair  // ремонт фильтрации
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
        CurrentQuotaPoints = GetQuotaPointsForSuccessfulCycles(successfulClosedQuotaCycles);

        SelectNewTheme();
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

        Debug.Log($"Прошло дней: {daysPassed}/{daysToChangeTheme}. Текущая тема: {currentTheme}");

        if (daysPassed >= daysToChangeTheme)
        {
            bool quotaClosedSuccessfully = CurrentQuotaPoints <= 0;

            DestroyAllSimpleInteractors();
            OnQuotaCycleCompleted?.Invoke();
            daysPassed = 0;

            if (quotaClosedSuccessfully)
                successfulClosedQuotaCycles++;

            CurrentQuotaPoints = GetQuotaPointsForSuccessfulCycles(successfulClosedQuotaCycles);
            SelectNewTheme();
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

    private void SelectNewTheme()
    {
        QuotaTheme previousTheme = currentTheme;
        Array themes = Enum.GetValues(typeof(QuotaTheme));

        QuotaTheme newTheme = (QuotaTheme)themes.GetValue(Random.Range(0, themes.Length));

        if (themes.Length > 1)
        {
            while (newTheme == previousTheme)
            {
                newTheme = (QuotaTheme)themes.GetValue(Random.Range(0, themes.Length));
            }
        }

        currentTheme = newTheme;
        OnQuotaUpdated?.Invoke(currentTheme, CurrentQuotaPoints);

        Debug.Log($"Новая тема квоты: {currentTheme}");
    }

    public static void ReduceQuotaPoints(int points)
    {
        if (points <= 0)
            return;

        CurrentQuotaPoints = Mathf.Max(0, CurrentQuotaPoints - points);
        OnQuotaUpdated?.Invoke(currentTheme, CurrentQuotaPoints);
    }
}
