using UnityEngine;

public class Gun : MonoBehaviour
{
    [Header("Injected Definition")]
    [SerializeField] private GunDefinition definition;

    [Header("Sockets / Components")]
    [SerializeField] private Transform artworkSocket;
    [SerializeField] private AudioSource audioSource;

    [Header("Runtime Data")]
    [SerializeField] private GameObject currentArtwork;

    private float fireRate;
    private float projectileForce;
    private float projectileSpread;
    private int ammo;

    private AudioClip firingSound;
    private AudioClip chamberSound;
    private ParticleSystem muzzleEffectPrefab;


    public void InjectDefinition(GunDefinition def)
    {
        definition = def;

        // Gameplay
        fireRate = def.fireRate;
        projectileForce = def.projectileForce;
        projectileSpread = def.projectileSpread;
        ammo = def.ammoCount;

        // Presentation
        firingSound = def.firingSound;
        chamberSound = def.chamberSound;
        muzzleEffectPrefab = def.muzzleEffect;

        InjectArtwork();

        if (audioSource != null && chamberSound != null)
        {
            audioSource.PlayOneShot(chamberSound);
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

        currentArtwork = Instantiate(definition.artworkPrefab);

        currentArtwork.transform.SetParent(artworkSocket, false);
        // Reset any local transforms on the artwork
        currentArtwork.transform.localPosition = Vector3.zero;
        currentArtwork.transform.localRotation = Quaternion.identity;
        currentArtwork.transform.localScale = Vector3.one;
    }
}