using UnityEngine;
[CreateAssetMenu(fileName = "BulletData", menuName = "Weapons/Bullets")]
public class BulletData : ScriptableObject
{
    [SerializeField] private float _range = 4f;
    [SerializeField] private int _clipSize = 3;
    [SerializeField] private int _damage = 5;
    [SerializeField] private float _fireDelay = 1f;
    [SerializeField] private float _reloadTime = 2f;
    [SerializeField] private float _speed = 30f;
    public GameObject bulletPrefab;

    public float range => _range;
    public int clipSize => _clipSize;
    public int damage => _damage;
    public float fireDelay => _fireDelay;
    public float reloadTime => _reloadTime;
    public float speed => _speed;

    public GameObject hitEffect;
    public string fireSound;

    
}