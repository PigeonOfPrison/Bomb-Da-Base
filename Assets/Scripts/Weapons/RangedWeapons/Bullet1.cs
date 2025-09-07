using UnityEngine;

public class Bullet1 : MonoBehaviour, IBullet
{
    public float bulletLifetime = 7f;
    public int damage = 10;
    public Rigidbody2D rb;

    private void OnEnable()
    {
        Invoke(nameof(DisableBullet), bulletLifetime);
    }

    public void SetLifetime(float bulletLifetime)
    {
        this.bulletLifetime = bulletLifetime;

        CancelInvoke(nameof(DisableBullet));
        Invoke(nameof(DisableBullet), bulletLifetime);
    }

    private void DisableBullet()
    {
        gameObject.SetActive(false);
    }
    
    public void OnTriggerEnter2D(Collider2D hitInfo)
    {
        IEnemy enemy = hitInfo.GetComponent<IEnemy>();
        enemy?.TakeDamage(damage);

        // TODO : Add animation to play on impact
        
        CancelInvoke(nameof(DisableBullet));
        DisableBullet();
    }
}
