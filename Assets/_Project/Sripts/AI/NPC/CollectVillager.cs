using System;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.Serialization;
using Random = System.Random;

public class CollectVillager : Villager                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       
{
    public CollectVillagerStateMachine StateMachineCollVill => _stateMachineCollVill;

    [Header("Настройка луча")]
    [SerializeField] private LayerMask _layerMaskEnemy; //Определение врага через слои
    [SerializeField] private Vector3 _dirToPlayer;
    [SerializeField] private float _maxSeeDistance; //max Дистанция на которой НПС видит
    [SerializeField] private float _angle; //Угол обзора нпс
    private float _angleVector; //Угол высчитывания реал лайф
    private float _actualSeeDistance;
    public Collider[] _colliderEssence;
    
    public Transform TmpTransformNpc;
    public bool Switch = true;
    private bool _targetVis;
    public float _timeVis = 3;
    private int waitMoment = 0;
    [Header("Инвентарь NPC")]
    [SerializeField] private int MaxQuantityIndex = 5; //Сколько items должен быть инвентарь
    public List<Subject> InventoryNpc;

    public StorageItems StrItems;
    
    public Transform Base;
    public Transform[] PointsValuablesNpc;
    
    private ItemForGroundInteractable _Item;
    private CollectVillagerStateMachine _stateMachineCollVill;
    
    public CollectVillager()
    {
        _stateMachineCollVill = new CollectVillagerStateMachine();
    }

    protected override void TransitionToEnergyLongState()
    {
        _stateMachineCollVill.TransitionTo(_stateMachineCollVill.EnergyLongCollVillState);
    }

    protected override void TransitionToDefState()
    {
        _stateMachineCollVill.TransitionTo(_stateMachineCollVill.LootState);
    }

    protected override void InitializeStateMachine()
    {
        _stateMachineCollVill.Init(this,_stateMachineCollVill.LootState);
    }

    public override void Start()
    {
        base.Start();
        InventoryNpc = new List<Subject>();
        OnCoroutineVisible();
    }

    public override void Update()
    {
        _stateMachineCollVill.Execute();
        
        // if (Switch && VisibilityTrig())
        // {
        //
        //     Switch = false;
        // }

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out ItemForGroundInteractable Item) && InventoryNpc.Count < MaxQuantityIndex)
        {
            _Item = Item;
            InventoryNpc.Add(_Item._subject);
            Destroy(other.gameObject);
            //print("Item Сработало");
        }
        if (InventoryNpc.Count == MaxQuantityIndex)
        {
            _stateMachineCollVill.TransitionTo(_stateMachineCollVill.FoldItemState);
            Debug.Log("инвентарь переполнен");
        }
    }
    bool VisibilityTrig()
    {
        for (int i = 0; i < _colliderEssence.Length; i++)
        {
            _colliderEssence[i] = null;
        }
        int count = Physics.OverlapSphereNonAlloc(transform.position, _maxSeeDistance, _colliderEssence,_layerMaskEnemy);
        //Array.Sort(_colliderEssence,(a,b)=> Vector3.Distance(transform.position,a.transform.position).CompareTo(Vector3.Distance(transform.position,b.transform.position))); //если понадобится то это сортировка 
        //для обноружения первого НПС, но нужно доробатывать...
        for (int i = 0; i < count; i++)
        {
            if (_colliderEssence[i].transform != null && VisibilityNpc(_colliderEssence[i].transform))
            {
                TmpTransformNpc = _colliderEssence[i].transform;
                //print(Vector3.Distance(transform.position,TmpTransformNpc.position));
                
                //_stateMachineCollVill.TransitionTo(_stateMachineCollVill.VisibilityVillagerState);
                return true;
            }
        }
        return false;
    }
    bool VisibilityNpc(Transform PosNpc)
    {
        Vector3 _forwardPos = transform.forward; // если Объявить _forwardPos БЕЗ Vector3 то получится статический вектор,а так у нас динамический который работает в реал лайф
        _dirToPlayer = (PosNpc.position - transform.position).normalized;
        _angleVector = Vector3.SignedAngle(_forwardPos, _dirToPlayer, Vector3.up);
        if (-45f < _angleVector && _angleVector < 45f)
        {
            print("айс");
        }
        else
            return false;
        if (Physics.Raycast(this.transform.position, _dirToPlayer, _maxSeeDistance, _layerMaskEnemy))
            return true;
        return false;
    }

    public void OnCoroutineVisible()
    {
        StartCoroutine(_timerVisibleEnemy(_stateMachineCollVill.AttackVillagerState));
    }
    public void OffCoroutineVisible()
    {
        this.StopAllCoroutines();
        waitMoment = 0;
    }
    private IEnumerator _timerVisibleEnemy(IVillagerState _state)
    {
        while(true)
        {
            print("сек");
            yield return new WaitForSeconds(1f);
            _targetVis = VisibilityNpc(TmpTransformNpc);

            if (_targetVis)
            {
                waitMoment++;
                if (waitMoment >= _timeVis)
                {
                    _stateMachineCollVill.TransitionTo(_state);
                }
            }
            else
            {
                waitMoment = 0;
            }
        }
    } 
}
