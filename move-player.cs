using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class move_player : MonoBehaviour
{
private CharacterController controller;
private Transform myCamera;


    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();
        myCamera = Camera.main.transform;
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 moviment = new Vector3(horizontal, 0, vertical);
        controller.Move(moviment * Time.deltaTime * 5);
        moviment = myCamera.TransformDirection(moviment);
        moviment.y = 0;
        controller.Move(new Vector3(0, -9.81f, 0 * Time.deltaTime));

       if(moviment != Vector3.zero)
    {
       transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(moviment), Time.deltaTime * 10);
    }
        
    }
}
