using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BulletPool : MonoBehaviour
{
    public GameObject bulletPrefab;
    public int poolSize;

    private Queue<GameObject> objectPool;

    private void Start()
    {
        objectPool = new Queue<GameObject>();

        for(int i = 0; i < poolSize; i++)
        {
            GameObject bullet = Instantiate(bulletPrefab, Vector3.zero, Quaternion.identity);
            bullet.SetActive(false);
            objectPool.Enqueue(bullet);
        }
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard.spaceKey.wasPressedThisFrame)
        {
            GameObject bullet = GetBullet();
            StartCoroutine(ReturnBulletDelayed(bullet));
        }
    }

    public GameObject GetBullet()
    {
        if(objectPool.Count > 0)
        {
            GameObject bullet = objectPool.Dequeue();
            bullet.transform.SetPositionAndRotation(gameObject.transform.position, gameObject.transform.rotation);
            bullet.SetActive(true);
            return bullet;
        }
        else
        {
            GameObject bullet = Instantiate(bulletPrefab, gameObject.transform.position, gameObject.transform.rotation);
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
        yield return new WaitForSeconds(1f);
        ReturnBullet(bullet);
    }
}
