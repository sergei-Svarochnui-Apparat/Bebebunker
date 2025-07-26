using DG.Tweening;
using System.Collections;
using UnityEngine;

public class ChestUI : MonoBehaviour
{
    [SerializeField] private ChestScale LootBox;
    [SerializeField] private ChestSubject[] subjectPrefab;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
            DoChestOpen();
    }

    private void DoChestOpen()
    {
        if (LootBox != null && subjectPrefab != null)
            StartCoroutine(ProcessOpenLootBox());
    }

    private IEnumerator ProcessOpenLootBox()
    {
        int subjectToSpawn = LootBox.countSubject;
        Vector3 subjectsSpawnPoint = LootBox.transform.position;

        // Анимация открытия сундука
        yield return LootBox.Open();
        //Destroy(LootBox.gameObject);

        // Создаем и анимируем предметы
        for (int i = 0; i < subjectToSpawn; i++)
        {
            if (i != 0)
                yield return new WaitForSeconds(0.1f);

            ChestSubject subject = Instantiate(subjectPrefab[Random.Range(0,3)],subjectsSpawnPoint,
            Quaternion.Euler(0, Random.Range(0, 360), 0));

            Vector2 randomOffSet = Random.insideUnitCircle;
            Vector3 offset = new Vector3(randomOffSet.x, 0, randomOffSet.y);
            Vector3 jumpPosition = subjectsSpawnPoint + offset * 1.5f;

            yield return subject.transform.DOJump(jumpPosition,2,1,0.7f).SetEase(Ease.OutBounce).WaitForCompletion();
        }
        Debug.Log("Спавн предметов завершен");
    }
}