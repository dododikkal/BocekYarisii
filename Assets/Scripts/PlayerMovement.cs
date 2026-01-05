using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public enum BugType { Cekirge, BokBocegi, SuOrumcegi }

    [Header("Mevcut Durum")]
    public BugType currentBug;
    public bool isPlayer1 = true;

    [Header("Karakter Ayarları")]
    public float gravity = -9.81f;
    
    // Temel hız değerleri (Böceğe göre değişen)
    private float baseSpeed; 
    private float currentJumpHeight;

    // Anlık durumlar
    private bool isInWater = false; // Suda mıyız?

    private CharacterController controller;
    private OyunKontrolleri controls;
    private Vector3 playerVelocity;
    private bool isGrounded;

    private Vector2 moveInput;
    private bool jumpInput;
    private bool switchInput;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        controls = new OyunKontrolleri();
        currentBug = BugType.Cekirge;
        UpdateBugStats(); 
    }

    private void OnEnable()
    {
        if (isPlayer1) controls.Player1.Enable();
        else controls.Player2.Enable();
    }

    private void OnDisable()
    {
        if (isPlayer1) controls.Player1.Disable();
        else controls.Player2.Disable();
    }

    private void Update()
    {
        isGrounded = controller.isGrounded;
        if (isGrounded && playerVelocity.y < 0)
        {
            playerVelocity.y = -2f;
        }

        ReadInputs();
        HandleSwitching();
        MovePlayer();
    }

    private void ReadInputs()
    {
        if (isPlayer1)
        {
            moveInput = controls.Player1.Movement.ReadValue<Vector2>();
            if (controls.Player1.Jump.triggered) jumpInput = true;
            if (controls.Player1.Switch.triggered) switchInput = true;
        }
        else
        {
            moveInput = controls.Player2.Movement.ReadValue<Vector2>();
            if (controls.Player2.Jump.triggered) jumpInput = true;
            if (controls.Player2.Switch.triggered) switchInput = true;
        }
    }

    private void HandleSwitching()
    {
        if (switchInput)
        {
            int nextBugIndex = (int)currentBug + 1;
            if (nextBugIndex > 2) nextBugIndex = 0;

            currentBug = (BugType)nextBugIndex;
            UpdateBugStats();
            switchInput = false;
        }
    }

    private void UpdateBugStats()
    {
        switch (currentBug)
        {
            case BugType.Cekirge:
                baseSpeed = 6f;
                currentJumpHeight = 3.0f;
                transform.localScale = new Vector3(1, 1.2f, 1);
                break;

            case BugType.BokBocegi:
                baseSpeed = 4f;
                currentJumpHeight = 1.0f;
                transform.localScale = new Vector3(1.2f, 0.8f, 1.2f);
                break;

            case BugType.SuOrumcegi:
                baseSpeed = 7f; // Karada da fena değil
                currentJumpHeight = 1.5f;
                transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
                break;
        }
    }

    private void MovePlayer()
    {
        // --- HIZ HESAPLAMA MANTIĞI ---
        float finalSpeed = baseSpeed;

        if (isInWater)
        {
            if (currentBug == BugType.SuOrumcegi)
            {
                // Su örümceği suda 2 kat hızlansın!
                finalSpeed = baseSpeed * 2f; 
            }
            else
            {
                // Diğerleri suda yarı yarıya yavaşlasın
                finalSpeed = baseSpeed * 0.5f; 
            }
        }
        // -----------------------------

        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
        controller.Move(move * finalSpeed * Time.deltaTime);

        if (jumpInput && isGrounded)
        {
            playerVelocity.y = Mathf.Sqrt(currentJumpHeight * -2f * gravity);
            jumpInput = false;
        }

        playerVelocity.y += gravity * Time.deltaTime;
        controller.Move(playerVelocity * Time.deltaTime);
    }

    // Suya Giriş Tespiti
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Su"))
        {
            isInWater = true;
            Debug.Log(gameObject.name + " suya girdi.");
        }
    }

    // Sudan Çıkış Tespiti
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Su"))
        {
            isInWater = false;
            Debug.Log(gameObject.name + " sudan çıktı.");
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Kirilabilir") && currentBug == BugType.BokBocegi)
        {
            Destroy(hit.gameObject);
        }
    }
}