using UnityEngine;

public class Mob : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float damageRadius = 2.5f;
    public float fallDestroyDelay = 2f;

    private Transform target;
    private bool isDead;

    public void Init(Transform playerTarget)
    {
        target = playerTarget;
    }

    private void Update()
    {
        if (isDead || target == null)
            return;

        Vector3 targetPos = new Vector3(target.position.x, transform.position.y, target.position.z);
        Vector3 toTarget = targetPos - transform.position;
        float dist = toTarget.magnitude;

        if (dist <= damageRadius)
        {
            GameManager.Instance.DamagePlayer();
            Destroy(gameObject);
            return;
        }

        transform.position += toTarget.normalized * (moveSpeed * Time.deltaTime);
    }

    public void Die()
    {
        if (isDead)
            return;
        isDead = true;

        if (TryGetComponent<Collider>(out var col))
            col.enabled = false;

        if (TryGetComponent<Rigidbody>(out var rb))
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }

        AudioManager.Instance.PlayDeath();
        AudioManager.Instance.TriggerDistortion(0.4f);

        Destroy(gameObject, fallDestroyDelay);
    }
}
