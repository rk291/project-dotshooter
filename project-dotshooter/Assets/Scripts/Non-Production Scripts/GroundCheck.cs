using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundCheck : MonoBehaviour
{

    [SerializeField] private Transform _rayCastOrigin;
    [SerializeField] private Transform _playerFeet;
    [SerializeField] private LayerMask _ground;
    private RaycastHit2D Hit2D;
    [SerializeField] private float _rayCastDistance;

    private void Update()
    {
        Debug.Log(IsGrounded());
    }

    public bool IsGrounded()
    {
        Hit2D = Physics2D.Raycast(_rayCastOrigin.position, -Vector2.up, _rayCastDistance, _ground);
        if(Hit2D != false)
        {
            Vector2 temp = _playerFeet.position;
            temp.y = Hit2D.point.y;
            _playerFeet.position = temp;
            return true;
        }
        return false;
    }
}
