using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Physics3D : MonoBehaviour
{
    public bool gravEnabled;
    float vSpeed;
    public float gravity = 3.5f;

    void FixedUpdate()
    {
        GravityEnabled(true);
    }

    bool GravityEnabled(bool enabled)
    {
        if (enabled == true)
            Gravity();

        return enabled;
    }

    // Gravity function
    void Gravity()
    {
        transform.Translate(Vector3.down * vSpeed * gravity * Time.deltaTime, Space.World);

        if (Physics.Raycast(transform.position, Vector3.down, 1))
        {
            vSpeed = 0;
        }
        else
        {
            vSpeed = 1.5f;
        }
    }

    // This is where I need help
    void OnCollisionEnter(Collision other)
    {
        foreach (ContactPoint c in other.contacts)
        {
            if (transform.position.z == c.thisCollider.transform.position.z - 0.5f)
            {
                // Block the direction
            } //else if(other collision stuff)
        }
    }
}
