using UnityEngine;

[CreateAssetMenu(menuName = "Guns/Gun Definition")]
public class GunDefinition : ScriptableObject
{
    public GameObject artworkPrefab;

    public ParticleSystem muzzleEffect;

    public AudioClip firingSound;
    public AudioClip chamberSound;

    public float fireRate;
    public float projectileForce;
    public float projectileSpread;

    public int ammoCount;
}