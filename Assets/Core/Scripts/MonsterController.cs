using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;

public class MonsterController : MonoBehaviour
{
    [SerializeField] private GameObject spherePrefab; // Sphere to instantiate
    [SerializeField] private float shootStrength = 20f; // Strength of the shooting force
    private GameObject currentSphere;
    private ARRaycastManager raycastManager;

    private void Start()
    {
        currentSphere = GameObject.FindGameObjectWithTag("Sphere");
        raycastManager = FindObjectOfType<ARRaycastManager>();
    }

    void Update()
    {
        // Shoot the sphere when the screen is touched
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            Vector2 touchPosition = Touchscreen.current.primaryTouch.position.ReadValue();
            List<ARRaycastHit> hits = new List<ARRaycastHit>();
            if (raycastManager.Raycast(touchPosition, hits, UnityEngine.XR.ARSubsystems.TrackableType.PlaneWithinPolygon))
            {
                ShootSphere();
            }
        }
    }

    void ShootSphere()
    {
        if (currentSphere != null)
        {
            Rigidbody rb = currentSphere.GetComponent<Rigidbody>();
            if (rb == null)
            {
                rb = currentSphere.AddComponent<Rigidbody>();
            }
            rb.isKinematic = false; // Enable physics for shooting
            rb.AddForce(Camera.main.transform.forward * shootStrength, ForceMode.VelocityChange); // Apply forward force to shoot the sphere
        }
    }

    void RespawnSphere()
    {
        if (currentSphere == null)
        {
            currentSphere = Instantiate(spherePrefab, new Vector3(0, 1, 0), Quaternion.identity);
        }
    }
}




