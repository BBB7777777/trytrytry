using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyState 
{
    // Start is called before the first frame update
    protected EnemyStateMachine stateMachine;
    protected Enemy enemy;
    
    protected string animBoolName;
    
    protected float stateTimer;
    protected bool triggerCalled;
    public EnemyState(Enemy _enemy,EnemyStateMachine _stateMachine,string _animBoolName)
    {
        this.enemy = _enemy;
        this.stateMachine = _stateMachine; 
        this.animBoolName = _animBoolName;
    }

    public virtual void Update()
    {
        stateTimer -= Time.deltaTime;
    }
    public virtual void Enter()
    {
        triggerCalled = false;
    }
    public virtual void Exit()
    {
    }
}
