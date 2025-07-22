using UnityEngine;

public class AllSubject : ObjInHands
{

    public WeaponStateMachine StateMachine { get; private set; }
    private Animator _animator;
    public Subject subjectData;

    //private void Awake()
    //{
    //    StateMachine = new WeaponStateMachine();
    //    _animator = GetComponent<Animator>();
    //    StateMachine.Initialize(StateMachine.HideState, _animator);
    //}
    //private void Update()
    //{
    //    StateMachine.CurrentState?.Execute();
    //}

}
