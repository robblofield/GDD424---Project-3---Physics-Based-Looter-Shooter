using UnityEngine;

public class GunCollector : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform gunSlot;

    [Header("Runtime")]
    [SerializeField] private Gun equippedGun;

    public Transform GunSlot => gunSlot;
    public Gun EquippedGun => equippedGun;

    private void OnTriggerEnter(Collider other)
    {
        Gun gun = other.GetComponentInParent<Gun>();

        if (gun == null)
            return;

        if (equippedGun == null)
        {
            CollectGun(gun);
        }
    }

    public void CollectGun(Gun gun)
    {
        if (gun == null || gunSlot == null)
            return;

        if (equippedGun != null)
        {
            Destroy(equippedGun.gameObject);
        }

        equippedGun = gun;
        equippedGun.AttachToPlayer(gunSlot);
    }
}