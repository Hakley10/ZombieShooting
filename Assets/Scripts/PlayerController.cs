using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 2.0f;
    public Weapon weapon;
    Vector2 moveDir; // moveDir(x,y) w -1, s = -1
    Vector2 mousePos;
    Rigidbody2D rb2d;

    // Start is called before the first frame update
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        moveDir.x = Input.GetAxisRaw("Horizontal"); // x = 1 or x = -1
        moveDir.y = Input.GetAxisRaw("Vertical");
        
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
    }

    private void FixedUpdate()
    {
        Move();
        RotateToMousePos();
    }

    void Move()
    {
        rb2d.MovePosition(rb2d.position + moveDir * moveSpeed * Time.fixedDeltaTime);
    }

    void RotateToMousePos()
    {
        Vector2 dirToMousePos = mousePos - rb2d.position;
        transform.up = new Vector2(dirToMousePos.x, dirToMousePos.y);
    }
    public void Shoot()
    {
        weapon.Shoot();
    }
}