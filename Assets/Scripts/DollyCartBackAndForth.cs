using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

[RequireComponent(typeof(CinemachineDollyCart))]
public class DollyCartBackAndForth : MonoBehaviour
{
    private CinemachineDollyCart cart;

    private void Awake()
    {
        cart = GetComponent<CinemachineDollyCart>();
    }

    private void Update()
    {
        // reverse cart when it gets to either end
        if (cart.m_Position > cart.m_Path.PathLength - 1)
            if (cart.m_Speed > 0)
                cart.m_Speed *= -1;

        if (cart.m_Position < 1)
            if (cart.m_Speed < 0)
                cart.m_Speed *= -1;
    }
}
