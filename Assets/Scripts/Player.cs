using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D rb;

    [SerializeField]
    private InputAction moveAction;

    [SerializeField]
    private Vector2 moveValue;

    [SerializeField]
    private int moveSpeed;

    public static Player instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        DontDestroyOnLoad(gameObject);

        rb = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions.FindAction("Move");
    }

   
    void Update()
    {
        Move();
    }

    private void Move()
    {
        moveValue = moveAction.ReadValue<Vector2>();
        rb.linearVelocity = moveValue * moveSpeed;

        ClampPosition();
    }

    private void ClampPosition()
    {
        Vector2 downLeft = MapManager.instance.Themap.localBounds.min;
        Vector2 topRight = MapManager.instance.Themap.localBounds.max;

        float clampX = Mathf.Clamp(transform.position.x, downLeft.x, topRight.x);
        float clampY = Mathf.Clamp(transform.position.y, downLeft.y, topRight.y);

        transform.position = new Vector3(clampX, clampY, 0f);
    }
}
