using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public Transform TargetTransform;// object will camera follow it 
    private Vector3 FollowCameraVelocity=Vector3.zero;
    public float FollowCameraSpeed = 0.2f;
    public float LookAngle;// up ,down
    public float PivotAngle;// left ,right
    InputManager InputManager;
    public float CameraLookSpeed = 2.5f;
    public float CameraPivotSpeed = 2;
    public Transform CameraPivot;// the object that the  camera use it to pivot(look up and down)
    public float MaximuPivotAngle = 35;
    public float MinimuPivotAngle = -35;
    private float DeafultPosition;
    public Transform CameraTransform;// the transform of actual camera obj in the scene
    public float CameraCollisionRaduis=1;
    public LayerMask CollisionLayers;
    public float CameraCollisionOffset=0.1f;
    public float MinimumCollisionOffset = 0.1f;
    private Vector3 CameraVectorPosition;

    [System.Obsolete]
    private void Awake()
    {
        TargetTransform = FindObjectOfType<PlayerManager>().transform;
        InputManager=FindObjectOfType<InputManager>();
        DeafultPosition = CameraTransform.localPosition.z;
        CameraTransform=Camera.main.transform;
    }

    public void HandleAllCameraMovement() {
        FolloWTarget();
        RotateTheCamera();
        HandleCameraCollision();


    }
    private void FolloWTarget()
    {

        Vector3 TargetPosition =Vector3.SmoothDamp(transform.position,TargetTransform.position,ref FollowCameraVelocity,FollowCameraSpeed);// function used to move something softly between one locastion to another usually used with camera in games
        transform.position = TargetPosition;
    }
    private void RotateTheCamera()
    {
        Vector3 Rotation;
        LookAngle += (InputManager.CameraInputX * CameraLookSpeed);
       PivotAngle -= (InputManager.CameraInputY * CameraPivotSpeed);
      PivotAngle=  Mathf.Clamp(PivotAngle, MinimuPivotAngle, MaximuPivotAngle);

        Rotation = Vector3.zero;
        Rotation.y = LookAngle;
        Quaternion TargetRotation = Quaternion.Euler(Rotation);
        transform.rotation = TargetRotation;
        Rotation = Vector3.zero;
        Rotation.x = PivotAngle;
        TargetRotation=Quaternion.Euler(Rotation);
        CameraPivot.localRotation = TargetRotation;
    }
    private void HandleCameraCollision() {

        float TargetPosition = DeafultPosition;
        RaycastHit Ray;
        Vector3 direction = CameraTransform.position - CameraPivot.position;
        direction.Normalize();

        if (Physics.SphereCast(CameraPivot.transform.position, CameraCollisionRaduis,direction,out Ray,Mathf.Abs(TargetPosition),CollisionLayers))
        {
            float distance = Vector3.Distance(CameraPivot.position, Ray.point);
            TargetPosition = TargetPosition - (distance - CameraCollisionOffset);
            Debug.DrawRay(CameraPivot.position, direction * Mathf.Abs(TargetPosition), Color.red);
        }
        if (Mathf.Abs(TargetPosition) < MinimumCollisionOffset)
        {
            TargetPosition = TargetPosition - MinimumCollisionOffset;
        }
    CameraVectorPosition.z=Mathf.Lerp(CameraTransform.localPosition.z, TargetPosition,0.1f);
        CameraTransform.localPosition = CameraVectorPosition;
    }
}
