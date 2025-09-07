using UnityEngine;

public interface IBullet
{
    //abstract void Shoot();
    abstract void OnTriggerEnter2D(Collider2D hitInfo);
    //abstract void DisableAfterLifeTime();
    abstract void SetLifetime(float bulletLifetime);
    
}