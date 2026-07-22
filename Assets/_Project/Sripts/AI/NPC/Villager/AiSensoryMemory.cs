using UnityEngine;
using System.Collections.Generic;

public class AiMemory
{
    public float Age
    {
        get
        {
            return Time.time - lastSeen;//15 - 12 = 3 секунды, а значит 
        }
    }
    public GameObject gameObject;
    public Vector3 position;
    public Vector3 direction;
    public float distance;
    public float angle;
    public float lastSeen;
    public float score;
    
}

public class AiSensoryMemory
{
    public List<AiMemory> memories = new List<AiMemory>();
    private GameObject[] characters;

    public AiSensoryMemory(int maxPlayers)
    {
        characters = new GameObject[maxPlayers];
    }

    public void UpdateSenses(AISensor sensor)
    {
        int targets = sensor.Filter(characters, sensor.layers);
        
        for (int i = 0; i < targets; i++)
        {
            GameObject target = characters[i];
            RefreshMemory(sensor.gameObject, target);
        }
    }
    
    public void RefreshMemory(GameObject agent, GameObject target)
    {
        AiMemory memory = FetchMemory(target);
        memory.gameObject = target;
        memory.position = target.transform.position;
        memory.direction = target.transform.position - agent.transform.position;
        memory.distance = memory.direction.magnitude;
        memory.angle = Vector3.Angle(agent.transform.forward, memory.direction);
        memory.lastSeen = Time.time; //1-ый элемент записан на 3 секунде, 2-ой элемент записан на 5 секунде
        
    }
    public AiMemory FetchMemory(GameObject gameObject)
    {
        AiMemory memory = memories.Find(x => x.gameObject == gameObject);
        if (memory == null)
        {
            memory = new AiMemory();
            memories.Add(memory);
        }
        return memory;
    }

    public void ForgetMemories(float olderThan) //очищаем память точнее список с AiMemory //TODO:Проблема с Destroy НПС
    {
        
        memories.RemoveAll(m => m.Age > olderThan);
        memories.RemoveAll(m => !m.gameObject); //
        //memories.RemoveAll(m => m.gameObject == null);
        //memories.RemoveAll(m => m.gameObject.GetComponent<Health>().IsDead());
    }
}
