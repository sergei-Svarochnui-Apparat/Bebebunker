using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class QuotaSystem : MonoBehaviour
{
    private int daysPassed;
    [SerializeField] private int daysToChangeTheme = 3;

    public static QuotaTheme currentTheme;

    public enum QuotaTheme
    {
        HousingRepair,    // ремонт жилого модуля
        PerimeterRepair,  // ремонт периметра
        FiltrationRepair  // ремонт фильтрации
    }

    private void Start()
    {
        SelectNewTheme();
        DayNightTimer.OnNight += AddTimeCount;
    }

    private void OnDestroy()
    {
        DayNightTimer.OnNight -= AddTimeCount;
    }

    private void AddTimeCount()
    {
        daysPassed++;

        Debug.Log($"Прошло дней: {daysPassed}/{daysToChangeTheme}. Текущая тема: {currentTheme}");

        if (daysPassed >= daysToChangeTheme)
        {
            daysPassed = 0;
            SelectNewTheme();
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

        Debug.Log($"Новая тема квоты: {currentTheme}");
    }
}