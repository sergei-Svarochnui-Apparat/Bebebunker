using System;
using System.Collections;
using UnityEngine;

public class VisionColVillager : MonoBehaviour
{
    public Transform TMPTransformNpc => _tmpTransformNpc;
    
    [Header("Наблюдение НПС")]
    private int waitMoment = 0;
    private float _timeVis = 3;// "3" секунды
    private bool _targetVis;
    [SerializeField] private LayerMask _layerMaskEnemy; //Определение врага через слои
    [SerializeField] private Vector3 _dirToPlayer;
    [SerializeField] private float _maxSeeDistance; //max Дистанция на которой НПС видит
    [SerializeField] private float _angle; //Угол обзора нпс
    private float _angleVector; //Угол высчитывания реал лайф
    private float _actualSeeDistance;
    public Collider[] _colliderEssence;
    [SerializeField] private Transform _tmpTransformNpc;
    public bool Switch = true;
    public bool VisionCol = true;
    
    public void OnCoroutineVisibleEnemy(CollectVillagerStateMachine stateMachine)
    {
        StartCoroutine(_timerVisibleEnemy(stateMachine));
    }
    public void OffCoroutineVisibleEnemy()
    {
        StopAllCoroutines();
    }
    private IEnumerator _timerVisibleEnemy(CollectVillagerStateMachine _stateMachine)
    {
        while(true)
        {
            Debug.Log(waitMoment);
            _targetVis = VisibilityNpc(_tmpTransformNpc);
            
            if (_targetVis)
            {
                waitMoment++;
                VisionCol = true;
                if (waitMoment >= _timeVis)
                {
                    waitMoment = 0;
                    _stateMachine.TransitionTo(_stateMachine.AttackVillagerState);
                }
            }
            else
            {
                waitMoment = 0;
                Switch = true;
                //_stateMachine.TransitionTo(_stateMachine.LootState);
            }
            yield return new WaitForSeconds(1f);
        }
    }
    public void DestroyEnemy()
    {
        if (_tmpTransformNpc != null)
        {
            Destroy(_tmpTransformNpc.gameObject);
        }
    }
    public bool VisibilityTrig()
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
                _tmpTransformNpc = _colliderEssence[i].transform;
                //print(Vector3.Distance(transform.position,TmpTransformNpc.position));
                
                //_stateMachineCollVill.TransitionTo(_stateMachineCollVill.VisibilityVillagerState);
                return true;
            }
        }
        return false;
    }
    public bool VisibilityNpc(Transform PosNpc)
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
}
