using UnityEngine;
using System.Collections;

public class RaycastRangedWeapon : MonoBehaviour, IRangedWeapon
{
    [SerializeField] private Transform firePoint;
    [SerializeField] private BulletData bulletData;

    [SerializeField] private float lineDisplayTime = 0.02f;
    [SerializeField] private Color lineColor = Color.white;
    [SerializeField] private float lineWidth = 0.5f;

    private LineRenderer lineRenderer;

    private void Start()
    {
        lineRenderer = gameObject.AddComponent<LineRenderer>();
        SetupLineRenderer();
    }

    private void Update()
    {
        if (Input.GetButtonDown("Fire1"))
            Shoot();
    }

    private void SetupLineRenderer()
    {
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        //lineRenderer.color = lineColor;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.positionCount = 2;
        lineRenderer.enabled = false;
        lineRenderer.sortingOrder = 10;
        //lineRenderer.layerMask = "Player";
    }

    private void Shoot()
    {
        RaycastHit2D hitInfo = Physics2D.Raycast(firePoint.position, firePoint.right * bulletData.range);

        if (hitInfo)
        {
            IEnemy enemy = hitInfo.transform.GetComponent<IEnemy>();
            enemy?.TakeDamage(bulletData.damage);

            //Add some graphics to show that damage is being done or the bullet is being fired
            lineRenderer.SetPosition(0, firePoint.position);
            lineRenderer.SetPosition(1, hitInfo.point);
        }
        else
        {
            lineRenderer.SetPosition(0, firePoint.position);
            lineRenderer.SetPosition(1, firePoint.position + firePoint.right * bulletData.range);

            lineRenderer.enabled = true;
            StartCoroutine(BusyFor());
            lineRenderer.enabled = false;
        }
    }

    private IEnumerator BusyFor()
    {
        yield return new WaitForSeconds(lineDisplayTime);
    }

    void IRangedWeapon.Shoot()
    {
        Shoot();
    }
}