using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;

    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteRenderer; 
    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer.
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;

    private bool _facingLeft;
    private bool _isGround;

    private void Update(){

    // This is for Left and Right
        float move = 0;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            move = -1;
            _facingLeft = true;
            _spriteRenderer.flipX = true;
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            move = 1;
            _facingLeft = false;
            _spriteRenderer.flipX = false;
        }

    _rigidbody.linearVelocity = new Vector2(
        move * _speed, _rigidbody.linearVelocity.y);
    
    // This is for jump
        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && _isGround){
            _rigidbody.linearVelocity = new Vector2( _rigidbody.linearVelocity.x, _jump);
            _isGround = false;
        }
        if (Input.GetKeyDown(KeyCode.Space)){
            Kick();
        }
        _animator.SetBool("isWalking", move != 0 && _isGround);
        _animator.SetBool("isJumping", !_isGround);

    }

    
    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
        // Detect input to move player left/right, jump, and kick
        // Change character facing with SpriteRenderer.flipX value
        // Set animation parameters 

    // ------------------------------------------------------------------------
    private void Kick()
    {
        _animator.SetTrigger("Kick");
        if (_facingLeft){
            _kickLeft.SetActive(true);
        }
        else{
            _kickRight.SetActive(true);
        }

        Invoke(nameof(EndKick), 0.2f);
        // Set animation parameter.

        // Either activate left or right kick based on character facing
    }
    
    private void EndKick()
    {
        _kickLeft.SetActive(false);
        _kickRight.SetActive(false);
    }

    private void OnCollisionStay2D(Collision2D collision){
        if (collision.gameObject.CompareTag("Ground")){
            foreach (ContactPoint2D contact in collision.contacts){
                if (contact.normal.y > 0.5f &&
                    _rigidbody.linearVelocity.y <= 0)
                {
                    _isGround = true;
                }
            }
        }
    }
    
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGround = false;
        }
    }
}
 
    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.

