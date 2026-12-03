using UnityEngine;
using UnityEngine.InputSystem;

public class Shooter : MonoBehaviour
{
    [SerializeField] private Rigidbody bullet;
    [SerializeField] private float power = 1500f;
    [SerializeField] private float moveSpeed = 2f;

    private InputAction moveAction;
    private InputAction attackAction;
    
    void Awake() 
    {
        moveAction = InputSystem.actions.FindAction("Player/Move");
        attackAction = InputSystem.actions.FindAction("Player/Attack");
    }
    
    void Start()
    {
        
    }

    void Update()
    {
        Vector2 move = moveAction.ReadValue<Vector2>() * moveSpeed * Time.deltaTime;
        transform.Translate(move.x, move.y, 0f);
    }
}