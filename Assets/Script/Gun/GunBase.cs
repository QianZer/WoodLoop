using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun : MonoBehaviour
{
    public Animator anim;
    void Start()
    {
        anim = GetComponentInChildren<Animator>();
    }
}

