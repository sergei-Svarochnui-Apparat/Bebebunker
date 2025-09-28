using UnityEngine;
using UnityEngine.TextCore.Text;

[CreateAssetMenu(menuName = "AIState/EatState")]
public class EatState : State
{
    public float RestoresEat = 0.6f; //Параметр сколько добавить к еде
    public State NoApplesState; //Когда состояние не может физически выполнятся будет переключатся на это

    Transform targetApple; //Цель к еде

    public override void Init() 
    {
        var apples = GameObject.FindGameObjectsWithTag("Apple"); //находим яблоки с тэгом
        if (apples.Length == 0) // когда яблоки на нуле их нет выполняем
        {
            character.SetState(NoApplesState); // переключаемся в другое состояние
            return; // хватит!
        }

        targetApple = apples[Random.Range(0, apples.Length)].transform; //выбор случайного яблока к которому будет следовать НПС
    }
    public override void Run()
    {
        if (IsFinished)//Как только True отключаем перемещение
            return;

        MoveToApple();
    }
    void MoveToApple()
    {
        var distance = (targetApple.position - character.transform.position).magnitude;//Расчет дистанции до позиции яблока
        Debug.Log(distance);
        if (distance > 1f) //Двигаться пока дистанция не станет минимальной к еде 
        {
            character.MoveTo(targetApple.position); //Движение к позиции 
        }
        else //Как только дистанция минимальна выполнить
        {
            Destroy(targetApple.gameObject);//Уничтожить при достижении цели
            character.Eat += RestoresEat; //Добавление к еде 
            IsFinished = true;//Прекращем 
        }
    }
}
