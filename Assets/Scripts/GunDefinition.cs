using UnityEngine;

[CreateAssetMenu(menuName = "Guns/Gun Definition")]
public class GunDefinition : ScriptableObject
{
    public GameObject artworkPrefab;
    public GameObject projectilePrefab;

    public ParticleSystem muzzleEffect;

   

    public AudioClip firingSound;
    public AudioClip chamberSound;

    public float fireRate;
    public float projectileForce;
    public int projectileCount;
    public float projectileSpread;

    public int ammoCount;
}