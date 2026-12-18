using System;
using Unity.VisualScripting;
using UnityEngine;


using UnityEngine;

public class player : MonoBehaviour
{

    public float moveSpeed = 1f;



    private void Update()

    {

        float horizontalInput = Input.GetAxis("Horizontal");

        float verticalInput = Input.GetAxis("Vertical");

        Vector3 moveDirection = new Vector3(horizontalInput, verticalInput, 0);

        transform.position += moveDirection * moveSpeed * Time.deltaTime;

    }




}