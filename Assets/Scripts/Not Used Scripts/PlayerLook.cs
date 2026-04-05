using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    public Camera Camera;
    public float XRotation = 0;
    
    public float XSensativity = 20;
    public float YSensativity = 20;
    public void LookProcess(Vector2 Input)
    {

        float MouseX = Input.x;
        float MouseY = Input.y;
        // calculate camera rotation for looking up and down
        XRotation -= (MouseY * Time.deltaTime) * YSensativity;
           
        XRotation = Mathf.Clamp(XRotation, -80, 80);
       
        // apply this to camera transformation
        Camera.transform.localRotation = Quaternion.Euler(XRotation, 0, 0);
        
        // rotate the player to look left and right
        transform.Rotate(Vector3.up*(MouseX*Time.deltaTime)*XSensativity);

    }
}
