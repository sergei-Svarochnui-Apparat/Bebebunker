using UnityEngine;


[CreateAssetMenu(fileName = "Subject",menuName = "ScriptableSubject")]
public class Subject : ScriptableObject
{
    public Sprite spriteSubj;

    public string NameSubj;
    public int CurrentSubj;
    public UnityEngine.GameObject prefab;
}
