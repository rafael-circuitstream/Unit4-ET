using UnityEngine;

public class SimpleCharacterMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody characterRigidbody;
    [SerializeField] private Animator animator;
    private Vector3 inputMovement;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        inputMovement.x = Input.GetAxisRaw("Horizontal");
        inputMovement.z = Input.GetAxisRaw("Vertical");

        animator.SetFloat("BlendX", inputMovement.z, 0.2f, Time.deltaTime);
        animator.SetFloat("BlendY", inputMovement.x, 0.2f, Time.deltaTime);
    }

    void FixedUpdate()
    {
        characterRigidbody.linearVelocity = inputMovement;
        
    }
}
