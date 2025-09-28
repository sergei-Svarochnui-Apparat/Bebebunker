using UnityEngine;

public class Character : MonoBehaviour
{
    public float Eat = 1f; //Общее з-н еды
    public float Energy = 1f; //Общее з-н енергии
    public float Health = 1f;
    public float Speed = 5; //Скорость НПС

    public State StartState;
    public State EatState;
    public State EnergyState;
    public State RandomMoveState;

    public Animator Animator;

    [Header("Actual State")]
    public State Currentstate;
    float eatEndTime = 15f;
    float energyEndTime = 25f;

    private void Start()
    {
        SetState(StartState); //Состояние при старте игры
    }
    private void Update()
    {
        Eat -= Time.deltaTime / eatEndTime; //з-н еда которое уменьшается 
        Energy -= Time.deltaTime / energyEndTime; //з-н енергия которая уменьшается
        print(Currentstate.IsFinished);
        if (!Currentstate.IsFinished) //пока фальш будем ходить
        {
            Currentstate.Run();
            print("Ворк!");
        }
        else //Как только !Currentstate.IsFinished = true делается проверка на состояние НПС
        {
            if (Eat <= 0.4f)
                SetState(EatState); //кушать
            else if (Energy <= 0.4f)
                SetState(EnergyState);//спатки
            else 
                SetState(RandomMoveState);//ходки
        }
    }
    public void SetState(State state) //Назначение состояния
    {
        Currentstate = Instantiate(state); //state;
        Currentstate.character = this; //Это значит что брать компонент public Character character именно с того на каком объекте этот компонент
        Currentstate.Init(); //Инициализация 
    }
    public void MoveTo(Vector3 position)
    {
        position.y = transform.position.y;

        transform.position = Vector3.MoveTowards(transform.position, position, Speed * Time.deltaTime); //Линейное перемещение з-н от текущего к целевому
        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(position - transform.position), Time.deltaTime * 120f); //
    }
}
