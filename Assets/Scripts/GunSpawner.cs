using UnityEngine;

public class GunSpawner : MonoBehaviour
{
    public Gun gunPrefab;
    public GunDefinition[] gunDefinitions;

    private void Start()
    {
        SpawnGun();
    }

    void SpawnGun()
    {
        Gun newGun = Instantiate(gunPrefab, transform.position, Quaternion.identity); // Instantiate the empty gun prefab




        GunDefinition randomDef = gunDefinitions[Random.Range(0, gunDefinitions.Length)]; // Pick a random gun from the list




        newGun.InjectDefinition(randomDef); // use the public method to inject it into the gun
    }
}