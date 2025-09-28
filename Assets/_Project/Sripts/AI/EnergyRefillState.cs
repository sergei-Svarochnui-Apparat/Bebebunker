using UnityEngine;
using UnityEngine.TextCore.Text;

[CreateAssetMenu(menuName = "AIState/EnergyRefillState")]
public class EnergyRefillState : State
{
    Transform targetBed; //Цель кровать

    Vector3 lastCharPos;

    bool isSleepStarted; 
    float sleepTimeLeft = 7f;//Время сна

    public override void Init()
    {
        targetBed = GameObject.FindGameObjectWithTag("Bed").transform; //Поиск кровати 
    }
    public override void Run()
    {
        if (IsFinished) //
            return;
        if (!isSleepStarted) //Будет выполняться пока isSleepStarted = false, как только true DoSleep()
            MoveToBed();
        else
            DoSleep();
    }

    void MoveToBed()
    {
        var distance = (targetBed.position - character.transform.position).magnitude; //Расчет дистанции персонажа до кровати "теорема Пифагора в 3d пространстве"

        if (distance > 1f) //Как только добрались до кровати моментально срабатывает иначе 
        {
            character.MoveTo(targetBed.position); //передвижение нашего персонажа
        }
        else
        {
            lastCharPos = character.transform.position; //Позиция (точка) откуда мы легли спать
            character.transform.position = targetBed.position; //персонаж на кровати 

            //_character.Animator.Play("Sleep");
            isSleepStarted = true; 
        }
    }
    void DoSleep()
    {
        sleepTimeLeft -= Time.deltaTime; //от 7 до -0

        if (sleepTimeLeft > 0) //Видимо как только -0.0001 будем дальше выполнять, то есть просыпаться
            return;

        //_character.Animator.Play("EndSleep");
        character.transform.position = lastCharPos; //Та позиция с которой легли спать мы начнём с неё
        character.Energy = 1f; // Енергия которая восстановится 
        IsFinished = true; //
    }
}
