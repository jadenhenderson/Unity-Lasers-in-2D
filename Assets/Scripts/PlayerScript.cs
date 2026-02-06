using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    Rigidbody2D rigidbody;
    Vector2 move = new Vector2(0,0);

    public float speed = 5f;
    // Start is called before the first frame update
    void Start()
    {
        rigidbody = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        move.x = Input.GetAxis("Horizontal");
        move.y = Input.GetAxis("Vertical");

        if (Input.GetMouseButtonDown(0))
        {
            FireLaser();
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 direction = Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90;
        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        rigidbody.MoveRotation(rotation);
        rigidbody.MovePosition(rigidbody.position + move * speed * Time.deltaTime);
    }

    void FireLaser()
    {
        Debug.Log("Mouse Clicked!");
    }
}
