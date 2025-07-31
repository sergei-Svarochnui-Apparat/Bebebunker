using DG.Tweening;
using Microsoft.Unity.VisualStudio.Editor;
using System.Numerics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Vector3 = UnityEngine.Vector3;

public class AnimUI : MonoBehaviour
{
    [Header("Настройки иконок")]
    [SerializeField] private UnityEngine.GameObject[] gameObjectIcon;
    [SerializeField] private UnityEngine.GameObject TestIcon;
    [SerializeField] private float TimePosOrig;
    [SerializeField] private float TimeArise;
    [SerializeField] private TextMeshProUGUI textMeshProUGUI;
    [SerializeField] private TextMeshProUGUI textForSHOOT;
    [SerializeField] private TextMeshProUGUI textForAmmo;

    private int lastActiveIcon = 0;

    private void Start()
    {
        //TestIcon.GetComponent<Sprite>();
        //ObjectInHandsManager.OnSwitchWeapon += IconAnim;
        //ObjectInHandsManager.OnSwitchWeapon += SpriteIconAnim;
    }
    public void SpriteIconAnim(Item ScrItem)
    {
        Sequence pulseSequence = DOTween.Sequence();
        UnityEngine.UI.Image image = TestIcon.GetComponent<UnityEngine.UI.Image>();


        if (lastActiveIcon != -1 && lastActiveIcon != ScrItem.CurrentIco)
        {
            pulseSequence.Append(TestIcon.transform.DOMoveY(100f, TimeArise));
            pulseSequence.Join(image.GetComponent<UnityEngine.UI.Image>().DOFade(0f, TimeArise));
            pulseSequence.Append(TestIcon.transform.DOLocalMove(new Vector3(-3.500072f, 100f, 0f), 0f));
            pulseSequence.AppendCallback(() =>
            {
                image.sprite = ScrItem.IconWeap;
            });
            pulseSequence.Append(TestIcon.transform.DOLocalMove(new Vector3(-3.500072f, 47.49999f, 0f), TimePosOrig));
            pulseSequence.Join(image.GetComponent<UnityEngine.UI.Image>().DOFade(1f, TimeArise));
        }
        //image.sprite = spriteIcon;
        textMeshProUGUI.text = ScrItem.NameWeapon;
        textForSHOOT.text = ScrItem.AmmoForShoot.ToString();
        textForAmmo.text = ScrItem.AmmoForQuantity.ToString();
        lastActiveIcon = ScrItem.CurrentIco;
    }

    private void OnDestroy()
    {
        //ObjectInHandsManager.OnSwitchWeapon -= IconAnim;
       //ObjectInHandsManager.OnSwitchWeapon -= SpriteIconAnim;
    }
}

