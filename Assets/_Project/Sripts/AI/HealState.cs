using UnityEngine;

[CreateAssetMenu(menuName = "AIState/HealState")]
public class HealState : State
{
    Transform MedKit;

    public override void Init()
    {
        MedKit = GameObject.FindGameObjectWithTag("MedKit").transform;
    }
    public override void Run()
    {

    }

}
