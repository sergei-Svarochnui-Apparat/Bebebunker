using UnityEngine;
using UnityEngine.TextCore.Text;

public abstract class State : ScriptableObject
{
    public bool IsFinished { get; protected set; } //булевая которая изменяется только в наследованных классах
                                                   // так как protected
    [HideInInspector] public Character character;

    public virtual void Init() { } //виртуальный метод Init не обязательно использовать
    public abstract void Run(); //Абстрактный класс вынуждает нас реализовывать метод в последующих класса
}
