using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun : MonoBehaviour
{
    [Header("Injected Definition")]
    [SerializeField] private GunDefinition definition;

    [Header("Sockets / Components")]
    [SerializeField] private Transform artworkSocket;
    [SerializeField] private Transform firingPoint;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Collider[] colliders;

    [Header("Runtime Data")]
    [SerializeField] private GameObject currentArtwork;

    private float fireRate;
    private float projectileForce;
    private int projectileCount;
    private float projectileSpread;
    private int ammo;

    private AudioClip firingSound;
    private AudioClip chamberSound;
    private ParticleSystem muzzleEffectPrefab;
    private GameObject projectilePrefab;

    private float nextFireTime;
    private bool isEquipped;

    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private float explodeDelay = 5f;

    private bool isOutOfAmmo;

    public void InjectDefinition(GunDefinition def)
    {
        definition = def;

        if (definition == null)
        {
            Debug.LogWarning("Tried to inject a null GunDefinition.");
            return;
        }

        fireRate = def.fireRate;
        projectileForce = def.projectileForce;
        projectileCount = def.projectileCount;
        projectileSpread = def.projectileSpread;
        ammo = def.ammoCount;
        projectilePrefab = def.projectilePrefab;

        firingSound = def.firingSound;
        chamberSound = def.chamberSound;
        muzzleEffectPrefab = def.muzzleEffect;

        InjectArtwork();

        if (audioSource != null && chamberSound != null)
        {
            audioSource.PlayOneShot(chamberSound);
        }
    }

    public void AttachToPlayer(Transform gunSlot)
    {
        if (gunSlot == null)
            return;

        transform.SetParent(gunSlot);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;

        isEquipped = true;

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        if (colliders != null)
        {
            foreach (Collider col in colliders)
            {
                col.isTrigger = true;
            }
        }
    }

    private void InjectArtwork()
    {
        if (artworkSocket == null)
        {
            Debug.LogWarning("Gun has no artwork socket assigned.");
            return;
        }

        if (currentArtwork != null)
        {
            Destroy(currentArtwork);
        }

        if (definition == null || definition.artworkPrefab == null)
        {
            Debug.LogWarning("No artwork prefab found on GunDefinition.");
            return;
        }

        currentArtwork = Instantiate(definition.artworkPrefab, artworkSocket);
        currentArtwork.transform.localPosition = Vector3.zero;
        currentArtwork.transform.localRotation = Quaternion.identity;
        currentArtwork.transform.localScale = Vector3.one;
    }

    private void Update()
    {
        if (!isEquipped)
            return;

        HandleInput();
    }

    private void HandleInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            HandleFiring();
        }
    }

    private void HandleFiring()
    {
        if (definition == null)
            return;

        if (firingPoint == null)
            return;

        if (projectilePrefab == null)
            return;

        if (ammo <= 0)
            return;

        if (Time.time < nextFireTime)
            return;

        nextFireTime = Time.time + (1f / fireRate);
        ammo--;
        if (ammo <= 0 && !isOutOfAmmo)
        {
            isOutOfAmmo = true;
            StartCoroutine(ExplodeAfterDelay());
        }

        for (int i = 0; i < projectileCount; i++)
        {
            Quaternion spreadRotation = GetSpreadRotation();
            GameObject projectile = Instantiate(projectilePrefab, firingPoint.position, spreadRotation);

            Rigidbody projectileRb = projectile.GetComponent<Rigidbody>();
            if (projectileRb != null)
            {
                projectileRb.AddForce(projectile.transform.forward * projectileForce, ForceMode.Impulse);
            }
        }

        if (muzzleEffectPrefab != null)
        {
            ParticleSystem muzzleInstance = Instantiate(
                muzzleEffectPrefab,
                firingPoint.position,
                firingPoint.rotation,
                firingPoint
            );

            muzzleInstance.Play();
            Destroy(muzzleInstance.gameObject, 2f);
        }

        if (audioSource != null && firingSound != null)
        {
            audioSource.PlayOneShot(firingSound);
        }
    }

    private Quaternion GetSpreadRotation()
    {
        Vector3 baseDirection = firingPoint.forward;

        float yaw = Random.Range(-projectileSpread, projectileSpread);
        float pitch = Random.Range(-projectileSpread, projectileSpread);

        Quaternion spreadRotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 finalDirection = spreadRotation * baseDirection;

        return Quaternion.LookRotation(finalDirection);
    }

    private IEnumerator ExplodeAfterDelay()
    {
        yield return new WaitForSeconds(explodeDelay);

        Explode();
    }

    private void Explode()
    {
        // Spawn explosion
        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }

        // Optional: add force to nearby rigidbodies
        Collider[] hits = Physics.OverlapSphere(transform.position, 5f);

        foreach (Collider hit in hits)
        {
            Rigidbody rb = hit.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddExplosionForce(500f, transform.position, 5f);
            }
        }

        Destroy(gameObject);
    }
}