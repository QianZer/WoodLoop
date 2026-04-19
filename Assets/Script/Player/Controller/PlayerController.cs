using System.Collections;
using System.Collections.Generic;
using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class PlayerController : MonoBehaviour
{
public Vector2 xinput;
public Vector2 aim;
public Player player;
public float fire;
public float m_yinput;
public float yinput
{
    get
    {
        float v = m_yinput;
        if (m_yinput > 0)
            m_yinput = 0;
        return v;
    }
    private set
    {
        m_yinput = value;
    }
}
private float m_dashinput;
public float dashinput
{
    get
    {
        float v = m_dashinput;
        if (m_dashinput > 0)
            m_dashinput = 0;
        return v;
    }
    private set
    {
        m_dashinput = value;
    }
}
private float m_halfinput;
public float halfinput
{
    get
    {
        float v = m_halfinput;
        if (m_halfinput > 0)
            m_halfinput = 0;
        return v;
    }
    private set
    {
        m_halfinput = value;
    }
}
private float m_groundinput;
public float groundinput
{
    get
    {
        float v = m_groundinput;
        if (m_groundinput > 0)
            m_groundinput = 0;
        return v;
    }
    private set
    {
        m_groundinput = value;
    }
}
private float m_attackinput;
public float attackinput
{
    get
    {
        float v = m_attackinput;
        if (m_attackinput > 0)
            m_attackinput = 0;
        return v;
    }
    private set
    {
        m_attackinput = value;
    }
}
private float m_reloadinput;
public float reloadinput
{
    get
    {
        float v = m_reloadinput;
        if (m_reloadinput > 0)
            m_reloadinput = 0;
        return v;
    }
    private set
    {
        m_reloadinput = value;
    }
}
private float m_Qinput;
public float Qinput
{
    get
    {
        float v = m_Qinput;
        if (m_Qinput > 0)
            m_Qinput = 0;
        return v;
    }
    private set
    {
        m_Qinput = value;
    }
}
private float m_Einput;
public float Einput
{
    get
    {
        float v = m_Einput;
        if (m_Einput > 0)
            m_Einput = 0;
        return v;
    }
    private set
    {
        m_Einput = value;
    }
}
public float m_pinput;
public float pinput
{
    get
    {
        float v = m_pinput;
        if (m_pinput > 0)
            m_pinput = 0;
        return v;
    }
    private set
    {
        m_pinput = value;
    }
}


private void OnMove(InputValue value)
{
    xinput = value.Get<Vector2>();
    //Debug.Log(xinput);
}
private void OnJump(InputValue value)
{
    m_yinput = value.Get<float>();
    //Debug.Log(yinput);
}
private void OnDash(InputValue value)
{
    m_dashinput = value.Get<float>();
    //Debug.Log(m_dashinput);
}
private void OnHalfMove(InputValue value)
{
    m_halfinput = value.Get<float>();
    //Debug.Log(m_dashinput);
}
private void OnGroundPose(InputValue value)
{
    m_groundinput = value.Get<float>();
    //Debug.Log(m_dashinput);
}
private void OnAttack(InputValue value)
{
    m_attackinput = value.Get<float>();
    //Debug.Log(m_dashinput);
}
private void OnFire(InputValue value)
{
    fire = value.Get<float>();
    if (fire > 0.5f) fire = 1;
    if (fire < 0.5f) fire = 0;
    //Debug.Log(fire);
}
private void OnReload(InputValue value)
{
    m_reloadinput = value.Get<float>();
    //Debug.Log(m_dashinput);
}
private void OnLeft(InputValue value)
{
    m_Qinput = value.Get<float>();
    //Debug.Log(m_dashinput);
}
private void OnRight(InputValue value)
{
    m_Einput = value.Get<float>();
    //Debug.Log(m_dashinput);
}
private void OnPause(InputValue value)
{
    m_pinput = value.Get<float>();
    Debug.Log(m_pinput);
}
private void OnAim(InputValue value)
{
    Vector2 tmp = value.Get<Vector2>();
    if (tmp.magnitude > 0.5f)
        aim = tmp;
    if (tmp.magnitude > 1.1f)
    {
        Vector2 p = player.transform.position;
        Vector3 mousePos = UnityEngine.Input.mousePosition;
        mousePos.z = Camera.main.nearClipPlane;
        Vector3 Worldpos = Camera.main.ScreenToWorldPoint(mousePos);
        Vector2 Worldpos2D = new Vector2(Worldpos.x, Worldpos.y);
        aim = (Worldpos2D - p).normalized;
    }
}
}
