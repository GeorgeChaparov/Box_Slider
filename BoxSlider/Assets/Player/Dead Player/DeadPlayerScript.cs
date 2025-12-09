using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Unity.Mathematics;

public class DeadPlayerScript : MonoBehaviour
{
    public Rigidbody PlayerRb;
    public Rigidbody rb;

    [SerializeField] private Material DeadPlayerMaterial;
    [SerializeField] private float TimeToDisappear = 2f;
    private float PassedTime;
    private float m;
    void Start()
    {
        PlayerRb = GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody>();
        rb = GetComponent<Rigidbody>();
        rb.velocity = PlayerRb.velocity;
        rb.angularVelocity = PlayerRb.angularVelocity;
    }

    private void Update()
    {
        PassedTime += Time.deltaTime;
        float i = PassedTime / TimeToDisappear;
        m = Mathf.Lerp(0, 1, i);
        DeadPlayerMaterial.SetFloat("_TimeToDisappear", m);

        if (i >= 0.7500f)
        {
            transform.GetComponent<Collider>().enabled = false;
            transform.gameObject.SetActive(false);
        }
    }

}
