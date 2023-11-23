using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun : MonoBehaviour
{
    [SerializeField] private float _shotTiming = 0.25f;
    [SerializeField] private float _canShoot = 0.0f;
   
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private Transform _bulletPool; // Remember to add an empty game object to the scene, reset its transform and then plug it into this slot
    [SerializeField] private int _poolSize;
    [SerializeField] private float _returnTimer; // Time to return bullet back to queue

    private Queue<GameObject> objectPool;

    private void Start()
    {
        objectPool = new Queue<GameObject>();

        for (int i = 0; i < _poolSize; i++)
        {
            //GameObject bullet = Instantiate(_bulletPrefab, Vector3.zero, Quaternion.identity, _bulletPool);
            GameObject bullet = Instantiate(_bulletPrefab, transform.parent.transform.position, Quaternion.identity, _bulletPool);
            bullet.SetActive(false);
            objectPool.Enqueue(bullet);
        }
    }

    public GameObject GetBullet()
    {
        if (objectPool.Count > 0)
        {
            GameObject bullet = objectPool.Dequeue();
            bullet.transform.SetPositionAndRotation(gameObject.transform.position, gameObject.transform.rotation);
            bullet.SetActive(true);
            return bullet;
        }
        else
        {
            GameObject bullet = Instantiate(_bulletPrefab, gameObject.transform.position, gameObject.transform.rotation);
            bullet.SetActive(true);
            return bullet;

        }
    }

    public void ReturnBullet(GameObject bullet)
    {
        bullet.SetActive(false);
        objectPool.Enqueue(bullet);
    }

    public IEnumerator ReturnBulletDelayed(GameObject bullet)
    {
        yield return new WaitForSeconds(_returnTimer);
        ReturnBullet(bullet);
    }
    public void Shoot()
    {
        if (Time.time > _canShoot)
        {
            GameObject bullet = GetBullet();
            StartCoroutine(ReturnBulletDelayed(bullet));
            _canShoot = Time.time + _shotTiming;
        }
    }
    
}
