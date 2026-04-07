using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5;
    public float Sensitivity = 1;
    public float LookAngleLimit = 90;
    public float JumpForce = 50;

    public float bulletSpeed = 50;
    public KeyCode jumpBind = KeyCode.Space;


    public GameObject bulletPrefab;

    GameObject eyes;
    float current_camera_rotation = 0;

    public float CoyoteTime = 0.5f;
    float ctimer = 0;

    bool is_grounded = true;

    Rigidbody _rigidbody;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        eyes = transform.GetChild(0).gameObject;
        _rigidbody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        LookAround();
        Jump();

        ShootBullet();

        // decrement coyote time when airborne
        if (!is_grounded)
        {
            if (ctimer >= 0) ctimer -= Time.deltaTime;
        }
    }


    void ShootBullet()
    {
        if (Input.GetMouseButtonDown(0)) // 0 is left mouse button
        {
            Vector3 spawn = eyes.transform.position + eyes.transform.forward * 1;
            GameObject bullet = Instantiate(bulletPrefab, spawn, eyes.transform.rotation);

            bullet.GetComponent<Rigidbody>().linearVelocity = eyes.transform.forward * bulletSpeed;
        }
    }


    // Player uses WASD to move laterally
    void Move()
    {
        // get local movement direction
        Vector3 playerInput = new Vector3(
            Input.GetAxis("Horizontal"),
            0,
            Input.GetAxis("Vertical")
        );

        // convert to world space
        Vector3 movementVector = transform.TransformDirection(playerInput);
        movementVector.Normalize(); // ensure same speed when moving diagonal
        // apply motion
        transform.position += movementVector * Time.deltaTime * moveSpeed;
    }


    // use mouse movement to rotate body and camera
    void LookAround()
    {
        float XmouseMovement = Input.GetAxis("Mouse X");
        float YmouseMovement = Input.GetAxis("Mouse Y");

        // rotate body for side to side rotations
        transform.Rotate(0, XmouseMovement * Sensitivity, 0);

        current_camera_rotation -= YmouseMovement * Sensitivity;
        // clamp how high/low the player can look
        current_camera_rotation = Mathf.Clamp(current_camera_rotation, -LookAngleLimit, LookAngleLimit);

        // set camera's rotation to the new angle, and copy the player's horizontal rotations
        eyes.transform.rotation = Quaternion.Euler(
            current_camera_rotation,
            transform.rotation.eulerAngles.y, 
            transform.rotation.eulerAngles.z
        );
    }
    

    // add vertical velocity to rigidbody when player tries to jump, and can
    void Jump()
    {
        // player jumped, check if they have coyote time
        // if they do, jump
        if (Input.GetKeyDown(jumpBind) && ctimer >= 0f)
        {
            // apply upwards jump force to rigidbody
            Vector3 curr_velocity = _rigidbody.linearVelocity;
            curr_velocity.y = JumpForce;
            _rigidbody.linearVelocity = curr_velocity;

            // disable jumping
            is_grounded = false;
            ctimer = 0f;
        }
    }


    // reset coyote timer on collision with ground
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == 6) // layer 6 is platforming surfaces
        {
            is_grounded = true;
            ctimer = CoyoteTime;
        }

    }


    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.tag == "pf_surface") // layer 6 is platforming surfaces
        {
            is_grounded = true;
            ctimer = CoyoteTime;
        }
    }


    // player airborne when leaving ground
    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "pf_surface") // layer 6 is platforming surfaces
        {
            is_grounded = false;
        }
    }
}
