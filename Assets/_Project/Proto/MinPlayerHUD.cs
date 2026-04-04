using System;
using TMPro;
using UnityEngine;

public class MinPlayerHUD : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;


    public void Start()
    {
        HideText("");
    }

    public void ShowText(string text)
    {
        this.text.gameObject.SetActive(true);
        this.text.text = text;
    }
    
    public void HideText(string text)
    {
        this.text.gameObject.SetActive(true);
        this.text.text = text;
    }
}
