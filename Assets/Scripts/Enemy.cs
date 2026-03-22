using UnityEngine;

public class EnemyRagdoll : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private Animator animator; // When the animator is turned off, the ragdoll takes over

    [Header("Debug")] // Settings for debugging our ragdoll without needing to actually hit it with a projectile
    [SerializeField] private float minDebugForce = 14f;
    [SerializeField] private float maxDebugForce = 24f;
    [SerializeField] private Vector2 debugUpwardForceRange = new Vector2(0.25f, 0.75f);

    private Rigidbody[] ragdollBodies; // Array of ragdoll rigid bodies to target

    private void Awake()
    {
        if (animator == null) animator = GetComponent<Animator>(); // Find the animator if we didn't set it in Inspector
        ragdollBodies = GetComponentsInChildren<Rigidbody>(); // Find all the RBs on children
    }

    // This is our testing method we use in the Inspector ONLY
    // (we can't pass arguments into a ContextMenu callback, so we build them in this method
    // and then call the actual damage method once we have values ready)
    [ContextMenu("Take Projectile Damage - Random Direction and Force")]
    private void DebugTakeProjectileDamage()
    {
        // Create a random force to pass in
        float randomForce = Random.Range(minDebugForce, maxDebugForce);

        // Create a random direction to pass in
        Vector3 randomDirection = new Vector3(
            Random.Range(-1f, 1f),
            Random.Range(debugUpwardForceRange.x, debugUpwardForceRange.y), // We control Y separately so the enemy pops upward a little
            Random.Range(-1f, 1f)
        ).normalized;

        // Call the real method with the random values
        TakeProjectileDamage(randomForce, randomDirection);
    }

    // This is the actual method that applies the force
    public void TakeProjectileDamage(float projectileForce, Vector3 projectileVector)
    {
        // Turn off Animator so that the ragdoll takes over
        if (animator != null)
        {
            animator.enabled = false;
        }

        // Apply force to all child rigidbodies
        foreach (Rigidbody rb in ragdollBodies)
        {
            if (rb == null) continue;

            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.AddForce(projectileVector * projectileForce, ForceMode.Impulse);
        }
    }

    // =========================================================================
    // CHALLENGE
    // =========================================================================
    // Now let's make a real <Projectile> trigger this method when it hits the enemy.
    //
    // Step 1
    // Add a simple hitbox Collider to the enemy in the scene.
    // This can be on the root object if that is easiest.
    //
    // Step 2
    // Decide whether you want to use OnTriggerEnter or OnCollisionEnter.
    // - If using triggers, make sure the Collider has "Is Trigger" enabled.
    // - If using collisions, make sure the Rigidbody / Collider setup supports collision callbacks.
    //
    // Step 3
    // When something enters the hitbox, check whether the other object is actually a <Projectile>.
    // There are a few ways to do this:
    // - CompareTag("Projectile")
    // - GetComponent<Projectile>()
    //
    // Step 4
    // If it WAS a projectile, we now need 2 values for TakeProjectileDamage():
    // - projectileForce
    // - projectileVector
    //
    // Step 5
    // projectileForce is the easier one:
    // add a public getter / property / variable onto your Projectile script
    // so the enemy can read how strong the hit was.
    //
    // Step 6
    // projectileVector is the direction the force should travel in.
    // The key question is:
    // "Which way was the projectile moving when it hit?"
    //
    // Some good places to look for that information:
    // - the projectile Transform.forward
    // - the projectile Rigidbody.velocity
    //
    // If you want the knockback based on actual travel direction,
    // Rigidbody.velocity.normalized is usually the best clue.
    //
    // Example thinking:
    // - Projectile travelling left to right? Enemy should be pushed right.
    // - Projectile travelling forward? Enemy should be pushed forward.
    //
    // Step 7
    // Once you have both values, call:
    // TakeProjectileDamage(projectileForce, projectileVector);
    //
    // Extension challenge:
    // Add a little upward boost to the hit direction so the ragdoll has more dramatic impact.
    // For example, you could modify the vector before passing it in.
    //
    // Bigger extension challenge:
    // Instead of applying force to every ragdoll rigidbody equally,
    // apply the strongest force to the closest body part to the hit point.
}