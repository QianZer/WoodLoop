using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateMachine
{
    public State currentState;
    public void Initialize(State _startState)
    {
        currentState = _startState;
        currentState.Enter();
    }
    public void ChangeState(State _newState)
    {
        currentState.Exit();
        currentState = _newState;
        currentState.Enter();
    }
}
public class State
{
    protected StateMachine stateMachine;
    public virtual void Enter()
    {
    }
    public virtual void Update()
    {
    }
    public virtual void Exit()
    {
    }
    public virtual void FixedUpdate()
    {
    }
}
public class PlayerState : State
{
    protected Player player;
    private string animBoolName;

    public PlayerState(Player _player, StateMachine _stateMachine, string _animBoolName)
    {
        this.player = _player;
        this.stateMachine = _stateMachine;
        this.animBoolName = _animBoolName;
    }
    public override void Enter()
    {
        player.anim.SetBool(this.animBoolName, true);
        //Debug.Log("I enter " + animBoolName);
    }
    public override void Update()
    {
        //Debug.Log("I'm in " + animBoolName);
    }
    public override void Exit()
    {
        player.anim.SetBool(this.animBoolName, false);
        //Debug.Log("I exit " + animBoolName);
    }
    public override void FixedUpdate()
    {
        //Debug.Log("I'm in Fixed" + animBoolName);
    }
}
public class PlayerTestState : PlayerState
{
    public PlayerTestState(Player _player, StateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {

    }
}
public class GunState : State
{
    protected Gun gun;
    private string animBoolName;

    public GunState(Gun _gun, StateMachine _stateMachine, string _animBoolName)
    {
        this.gun = _gun;
        this.stateMachine = _stateMachine;
        this.animBoolName = _animBoolName;
    }
    public override void Enter()
    {
        gun.anim.SetBool(this.animBoolName, true);
        //Debug.Log("I enter " + animBoolName);
    }
    public override void Update()
    {
        //Debug.Log("I'm in " + animBoolName);
    }
    public override void Exit()
    {
        gun.anim.SetBool(this.animBoolName, false);
        //Debug.Log("I exit " + animBoolName);
    }
    public override void FixedUpdate()
    {
        //Debug.Log("I'm in Fixed" + animBoolName);
    }
}
