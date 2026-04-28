using System;
using UnityEngine;

[Serializable]
public class PlayerContext
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float accel = 4f;
    public float decel = 12f;
    public float turnAccel = 30f;
    public float currentAccel;
    public Vector2 moveInput;
    public Vector3 velocity;

    [Header("Jumping")]
    public float jumpForce = 12f;
    public float jumpBufferTime = 0.2f;
    public float coyoteTime = 0.2f;
    public float jumpBufferCounter;
    public float coyoteTimeCounter;
    public bool grounded;
    public bool jumpPressed;
    public bool jumpReleased;

    [Header("Attack")]
    public bool isAttacking;

    [Header("References")]
    public Rigidbody2D rb;
    public Animator animator;

    [Header("Animation")]
    public float crossFadeDuration = 0.2f;
    public readonly struct AnimHashes
    {
        public static readonly int Idle = Animator.StringToHash("Idling");
        public static readonly int Move = Animator.StringToHash("Moving");
        public static readonly int Jump = Animator.StringToHash("Jumping");
        public static readonly int Fall = Animator.StringToHash("Falling");
        public static readonly int Jab = Animator.StringToHash("Jabbing");
        public static readonly int SP = Animator.StringToHash("SP");
        public static readonly int Upper = Animator.StringToHash("Uppercutting");
    }
}