using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public float speed;
    public float jumpVel = 20f;
    Rigidbody2D rb;
    public Artifact artifact;
    Camera cam;
    public bool facingRight;
    public bool canMove = true;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = FindObjectOfType<Camera>();
    }
    private bool IsGrounded()
    {

        RaycastHit2D hit = Physics2D.Raycast(transform.position - new Vector3(0, 0.6f), Vector2.down, 0.1f);

        return hit.collider != null && hit.collider.CompareTag("Ground");
    }

    

    public void Jump()
    {
        if (IsGrounded())
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpVel);
        }
    }
    void Update()
    {
        //Controls
        bool right = Input.GetKey(KeyCode.RightArrow);
        bool left = Input.GetKey(KeyCode.LeftArrow);
        bool jump = Input.GetKeyDown(KeyCode.Z);
        bool normal = Input.GetKeyDown(KeyCode.X);
        bool special = Input.GetKeyDown(KeyCode.C);
        int h = (right ? 1 : 0) - (left ? 1 : 0);
        Vector2 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        facingRight = h > 0 || (h >= 0 && facingRight);



        //Movement
        if (canMove)
        {
            rb.velocity = new Vector2(speed * h, rb.velocity.y);

            if (jump)
            {
                Jump();
            }
        }
        else rb.velocity = new Vector2(0, 0);
        //Artifact
        if (artifact != null)
        {
            if (artifact.transform.parent != transform) artifact.transform.parent = transform;
            artifact.transform.localPosition = new Vector3(facingRight ? 0.5f : -0.5f, 0, 0);

            if (normal) artifact.Normal();
            if (special) artifact.Special();
        }


    }



}