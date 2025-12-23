using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;

public class SphereController : MonoBehaviour
{
    [SerializeField] private GameObject[] monsterPrefabs; // Array of monsters to instantiate randomly
    [SerializeField] private float shootStrength = 20f; // Strength of the shooting force
    private ARRaycastManager raycastManager;
    private int hitCount = 0;

    private void Start()
    {
        raycastManager = FindObjectOfType<ARRaycastManager>();
    }

    void Update()
    {
        // Shoot the sphere when screen is touched
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            ShootSphere();
        }
    }

    void ShootSphere()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        rb.isKinematic = false; // Enable physics for shooting
        rb.AddForce(Camera.main.transform.forward * shootStrength, ForceMode.VelocityChange); // Apply forward force to shoot the sphere
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Increase hit count on collision with the AR plane
        if (collision.gameObject.CompareTag("ARPlane"))
        {
            hitCount++;
            if (hitCount == 3)
            {
                Destroy(gameObject);
                SpawnRandomMonster();
            }
        }
    }

    void SpawnRandomMonster()
    {
        if (monsterPrefabs.Length > 0)
        {
            int randomIndex = Random.Range(0, monsterPrefabs.Length);
            Instantiate(monsterPrefabs[randomIndex], transform.position, Quaternion.identity);
        }
    }
}




