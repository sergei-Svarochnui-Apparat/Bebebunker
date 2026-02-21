using System.Collections;
using UnityEngine;
using DG.Tweening;
using EditorAttributes;
using Unity.VisualScripting;

public class MobLoot : MonoBehaviour
{
    [SerializeField] private ItemForGroundInteractable[] _itemPrefab;
    [Header("характеристика")]
    [SerializeField] private int _hpMob;
    [SerializeField] private float _timeJump;
    [SerializeField] private bool _onEnabled = true;
    void Start()
    {

    }

    [Button]
    public void OnEnter()
    {
        if (_hpMob <= 0 && _onEnabled)
        {
            _onEnabled = false;
            StartCoroutine(ProcessDeathMob());
        }
    }
    void Update()
    {
        
    }
    private IEnumerator ProcessDeathMob()
    {
        int Count = _itemPrefab.Length;
        Vector3 mobVector = gameObject.transform.position;
        Vector3 center = mobVector;
        int radius = 2;

        yield return OnDeath();

        for (int i = 0; i < Count; i++)
        {
            if (i != 0) 
                yield return new WaitForSeconds(0.03f);

            ItemForGroundInteractable itemForGround = Instantiate(_itemPrefab[i], center, Quaternion.Euler(0, Random.Range(0, 360), 0));
            float angle = i * (2 * Mathf.PI / Count);
            float x = center.x + radius * Mathf.Cos(angle);
            float z = center.z + radius * Mathf.Sin(angle);
            Vector3 spawnPosItem = new Vector3(x, center.y, z);

            yield return itemForGround.transform.DOJump(spawnPosItem, 3, 1, _timeJump).WaitForCompletion();
        }
    }
    public YieldInstruction OnDeath()
    {
        return transform.DOScale(0, 1f).SetEase(Ease.InBack).Play().WaitForCompletion();
    }
}
