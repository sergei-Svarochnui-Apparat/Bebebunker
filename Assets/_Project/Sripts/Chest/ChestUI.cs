using DG.Tweening;
using System.Collections;
using UnityEngine;

public class ChestUI : MonoBehaviour
{
    [SerializeField] private ChestScale LootBox;
    [SerializeField] private ItemForGroundInteractable[] subjectPrefab;
    private bool _canScalaSize = true;

    public void DoChestOpen()
    {
        if (_canScalaSize)
        {            
            _canScalaSize = false;
            if (LootBox != null && subjectPrefab != null)
            StartCoroutine(ProcessOpenLootBox());

        }
    }

    private IEnumerator ProcessOpenLootBox()
    {

        int subjectToSpawn = LootBox.countSubject;
        Vector3 subjectsSpawnPoint = LootBox.transform.position;

        yield return LootBox.Open();


        // ������� � ��������� ��������
        for (int i = 0; i < subjectToSpawn; i++)
        {
            if (i != 0)
                yield return new WaitForSeconds(0.1f);

            ItemForGroundInteractable subject = Instantiate(subjectPrefab[Random.Range(0, 3)], subjectsSpawnPoint,
            Quaternion.Euler(0, Random.Range(0, 360), 0));

            Vector2 randomOffSet = Random.insideUnitCircle;
            print(randomOffSet);
            Vector3 offset = new Vector3(randomOffSet.x, 0, randomOffSet.y);
            Vector3 jumpPosition = subjectsSpawnPoint + offset * 1.5f;

            yield return subject.transform.DOJump(jumpPosition, 2, 1, 0.7f).SetEase(Ease.OutBounce).WaitForCompletion();
        }
        Destroy(gameObject);
        //Debug.Log("����� ��������� ��������");
    }
}
