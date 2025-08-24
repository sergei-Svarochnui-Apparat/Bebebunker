using UnityEngine;


[CreateAssetMenu(fileName = "Subject",menuName = "Interactables/Subject")]
public class Subject : ScriptableObject
{
    public bool canPlace = false;
    public Sprite spriteSubj;

    public string NameSubj;
    public int CurrentSubj;
    public GameObject prefab;
}
