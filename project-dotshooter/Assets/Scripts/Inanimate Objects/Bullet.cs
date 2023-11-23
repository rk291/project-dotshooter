using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float _speed = 15;

    void Update()
    {
        transform.Translate(Vector3.right * _speed * Time.deltaTime);
    }
}
