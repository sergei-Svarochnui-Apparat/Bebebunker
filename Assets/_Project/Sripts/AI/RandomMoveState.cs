using UnityEngine;
using UnityEngine.TextCore.Text;

[CreateAssetMenu(menuName = "AIState/RandomMoveState")]
public class RandomMoveState : State
{
    public float MaxDistance = 5f;

    Vector3 randomPosition;

    public override void Init()
    {
        var randomed = new Vector3(Random.Range(-MaxDistance, MaxDistance), 0f, Random.Range(-MaxDistance, MaxDistance));
        randomPosition = character.transform.position + randomed;
    }
    public override void Run()
    {
        var distance = (randomPosition - character.transform.position).magnitude;

        if (distance > 0.5f)
            character.MoveTo(randomPosition);
        else IsFinished = true;
    }
}
