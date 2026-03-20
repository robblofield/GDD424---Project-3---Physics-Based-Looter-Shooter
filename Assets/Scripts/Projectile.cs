using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    // Destroy self on trigger enter Unless the colision was with another projectile
    private void OnTriggerEnter(Collider other)
    {
        Projectile projectile = other.GetComponent<Projectile>();

        if (projectile != null) // Must have hit a projectile
            return;

        Destroy(gameObject); // Must have hit something else
    }
}
