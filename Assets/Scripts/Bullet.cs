using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifeTime = 4f;
    private bool hitPlayed;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent<Mob>(out var mob))
        {
            mob.Die();
            Destroy(gameObject);
            return;
        }

        if (!hitPlayed)
        {
            hitPlayed = true;
            AudioManager.Instance.PlayImpact();
        }
    }
}
