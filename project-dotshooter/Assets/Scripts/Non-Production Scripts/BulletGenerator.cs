using UnityEngine;
using UnityEngine.InputSystem;

public class BulletGenerator : MonoBehaviour
{
    public BulletPool bulletPool;

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard.spaceKey.wasPressedThisFrame)
        {
            GameObject bullet = bulletPool.GetBullet();
            StartCoroutine(bulletPool.ReturnBulletDelayed(bullet));
        }
    }
}
