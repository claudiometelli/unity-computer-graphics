using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private float forwardSpeed = 5.0f;
    private float horizontalSpeed = 5.0f;
    private float rotationSpeed = 10.0f;
    private float wallSlideSpeed = 2.5f;
    private float jumpForce = 6.0f;
    private float attackCooldown = 1.3f;
    private float collisionAngleThreshold = 85.0f;
    private int maxHealth = 5;
    private int currentHealth;

    private string actualSkinName = "DefaultSkin";
    private bool playerControlEnabled = true;
    private bool isAttacking = false;
    private bool isTouchingWall = false;
    private bool isInvulnerable = false;
    private Vector3 wallNormal = Vector3.zero;

    private Rigidbody playerRb;
    private Animator playerAnim;
    private AudioSource audioSource;

    private List<GameObject> heads = new List<GameObject>();
    private List<GameObject> bodies = new List<GameObject>();
    private List<GameObject> armsL = new List<GameObject>();
    private List<GameObject> armsR = new List<GameObject>();
    private List<GameObject> legsL = new List<GameObject>();
    private List<GameObject> legsR = new List<GameObject>();
    private List<GameObject> activeParts = new List<GameObject>();
    [SerializeField] private string materialNameToModify = "M_AtlasOffset";
    [SerializeField] private Material materialToModify;

    public GameObject attackHitbox;
    public AudioClip jumpSound;
    public AudioClip landingSound;
    public AudioClip attackSound;
    public AudioClip damageSound;

    void Awake()
    {
        OrganizeRobotParts();
    }

    void Start()
    {
        currentHealth = maxHealth;
        playerRb = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        actualSkinName = PlayerPrefs.GetString("PlayerSkin");
        ApplyMaterialOffsets(actualSkinName);
    }


    void Update()
    {

    }

    void FixedUpdate()
    {
        bool isGrounded = IsGrounded();

        playerAnim.SetBool("IsInAir", !isGrounded);
        playerAnim.SetBool("IsGrounded", isGrounded);

        if(playerControlEnabled){
            if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            {
                Jump();
            }
            if (Input.GetMouseButtonDown(0) && !isAttacking)
            {
                Attack();
            }
        }

        float horizontalInput = Input.GetAxis("Horizontal");
        float forwardInput = Input.GetAxis("Vertical");
        
        if (playerControlEnabled)
        {
            Move(forwardInput, horizontalInput);
        }
    }

    private void OrganizeRobotParts()
    {
        Transform parent = this.gameObject.transform;

        foreach (Transform part in parent)
        {
            string partName = part.name;

            if (partName.Contains("Head")) heads.Add(part.gameObject);
            else if (partName.Contains("Body")) bodies.Add(part.gameObject);
            else if (partName.Contains("Arm.L")) armsL.Add(part.gameObject);
            else if (partName.Contains("Arm.R")) armsR.Add(part.gameObject);
            else if (partName.Contains("Leg.L")) legsL.Add(part.gameObject);
            else if (partName.Contains("Leg.R")) legsR.Add(part.gameObject);

            activeParts.Add(part.gameObject);
        }
    }

    private void ApplyMaterialOffsets(string colorMode)
    {
        float colorX;
        float colorY;

        switch (colorMode)
        {
            case "DefaultSkin":
                colorX = 0f;
                colorY = 0f;
                break;
            case "CyanSkin":
                colorX = 0.42f;
                colorY = 0.34375f;
                break;
            case "YellowSkin":
                colorX = 0.42f;
                colorY = 0.19f;
                break;
            case "DamageSkin":
                colorX = 0.36f;
                colorY = 0.595f;
                break;
            default:
                colorX = 0f;
                colorY = 0f;
                break;
        }

        foreach (GameObject part in activeParts)
        {
            if (part != null)
            {
                SkinnedMeshRenderer renderer = part.GetComponent<SkinnedMeshRenderer>();
                if (renderer != null)
                {
                    int materialIndex = GetMaterialIndex(renderer);
                    if (materialIndex != -1)
                    {
                        Material mat = renderer.materials[materialIndex];
                        mat.SetVector("_UV_Offset", new Vector2(colorX, colorY));
                    }
                }
            }
        }
    }

    private int GetMaterialIndex(SkinnedMeshRenderer renderer)
    {
        for (int i = 0; i < renderer.materials.Length; i++)
        {
            Material mat = renderer.materials[i];

            if ((materialToModify != null && mat == materialToModify) || mat.name.Contains(materialNameToModify))
            {
                return i;
            }
        }
        return -1;
    }

    private void Move(float forwardInput, float horizontalInput)
    {
        Vector3 inputDirection = new Vector3(horizontalInput, 0, forwardInput).normalized;
        Vector3 movementDirection = inputDirection;
        float currentForwardSpeed = forwardSpeed;
        float currentHorizontalSpeed = horizontalSpeed;

        if (isTouchingWall)
        {
            // Debug.Log("Touching wall, " + inputDirection + ", " + wallNormal + ", " + Vector3.Dot(inputDirection, wallNormal));
            // if (Vector3.Dot(inputDirection, wallNormal) < -0.1f)
            // {
            //     // Horizontal Movement is equal to 0
            //     movementDirection = Vector3.zero;
            //     Debug.Log("Dot < -0.1f");
            // }
            // else
            // {
            //     // Otherwise, the player slides along the wall
            //     movementDirection = Vector3.ProjectOnPlane(inputDirection, wallNormal).normalized;
            //     Debug.Log("Dot >= -0.1f");
            // }
            currentForwardSpeed = wallSlideSpeed;
            currentHorizontalSpeed = wallSlideSpeed;
            if (wallNormal != Vector3.zero)
            {
                movementDirection = Vector3.ProjectOnPlane(inputDirection, wallNormal).normalized;
            }
        }
        
        if (inputDirection.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(inputDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.fixedDeltaTime * rotationSpeed);
            playerAnim.SetBool("IsRunning", true);
        }
        else
        {
            playerAnim.SetBool("IsRunning", false);
        }
        
        Vector3 velocity = new Vector3(
            movementDirection.x * currentHorizontalSpeed,
            playerRb.linearVelocity.y,
            movementDirection.z * currentForwardSpeed
        );
        playerRb.linearVelocity = velocity;
    }

    private void Jump()
    {
        playerRb.linearVelocity = new Vector3(playerRb.linearVelocity.x, jumpForce, playerRb.linearVelocity.z);
        playerAnim.ResetTrigger("JumpStart");
        playerAnim.SetTrigger("JumpStart");
    }

    private void Attack()
    {
        if (isAttacking) return;
        isAttacking = true;
        playerAnim.ResetTrigger("SpinAttackStart");
        playerAnim.SetTrigger("SpinAttackStart");
        attackHitbox.SetActive(true);
        StartCoroutine(AttackCooldownRoutine());
    }

    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, 0.35f, LayerMask.GetMask("Ground"));
    }

    public void TakeDamage(int amount)
    {
        if (isInvulnerable) return;
        int damageResult = ManageHealth(amount);
        ScoreManager.GetInstance().TakeDamage(amount);
        switch (damageResult)
        {
            case -1:
                Die();
                break;
            case 1:
                AddDamage(amount);
                break;
        }
        
    }

    // return 1 if the player is still alive, -1 if it is dead
    private int ManageHealth(int amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            return -1;
        }
        return 1;
    }

    private void AddDamage(int amount)
    {
        StartCoroutine(FlashDamage());
        StartCoroutine(InvulnerabilityCooldown());
        PlayDamageSound();
    }


    private IEnumerator InvulnerabilityCooldown()
    {
        isInvulnerable = true;
        yield return new WaitForSeconds(1f);
        isInvulnerable = false;
    }


    private IEnumerator FlashDamage()
    {
        ApplyMaterialOffsets("DamageSkin");
        yield return new WaitForSeconds(0.2f);
        ApplyMaterialOffsets(actualSkinName);
    }

    public void Die()
    {
        playerControlEnabled = false;
        playerAnim.SetTrigger("Dead");
        StartCoroutine(GameOverMenuStart());
    }

    private IEnumerator GameOverMenuStart()
    {
        yield return new WaitForSeconds(2.0f);
        FindFirstObjectByType<GameOverManager>().GameOver();
    }

    public void Win()
    {
        playerControlEnabled = false;
        playerAnim.SetTrigger("Win");
        StartCoroutine(WinMenuStart());
    }

    private IEnumerator WinMenuStart()
    {
        yield return new WaitForSeconds(2.0f);
        FindFirstObjectByType<GameOverManager>().Win();
    }

    void OnCollisionEnter(Collision collision)
    {
        switch (collision.gameObject.tag)
        {
            case "Wall":
            case "DestroyableBox":
                // Vector3 contactNormal = Vector3.zero;
                // foreach (ContactPoint contact in collision.contacts)
                // {
                //     contactNormal += contact.normal;
                // }
                // contactNormal.Normalize();
                // float angle = Vector3.Angle(contactNormal, Vector3.up);
                // if (angle > collisionAngleThreshold)
                // {
                //     isTouchingWall = true;
                //     wallNormal = contactNormal;
                // }
                bool isTouchingWallThisFrame = false;
                Vector3 contactNormal = Vector3.zero;
                Vector3 finalWallNormal = Vector3.zero;

                string contactDebug = "";
                foreach (ContactPoint contact in collision.contacts)
                {
                    float angle = Vector3.Angle(contact.normal, Vector3.up);
                    contactDebug += "ContactNormal: " + contact.normal + ", Angle: " + angle + "\n";
                    contactNormal += contact.normal;

                    // if there is at least one point with angle > threshold => we are touching wall
                    if (angle > collisionAngleThreshold && !isTouchingWallThisFrame)
                    {
                        isTouchingWallThisFrame = true;
                        finalWallNormal = contact.normal; // store the first contact normal
                    }
                }
                contactNormal.Normalize();
                isTouchingWall = isTouchingWallThisFrame;
                wallNormal = isTouchingWall ? contactNormal : Vector3.zero;
                // Debug.Log("Touching Wall: " + isTouchingWall + ", ContactNormal: " + contactNormal + "\n" + contactDebug);
                break;
            case "DieArea":
                TakeDamage(currentHealth);
                break;
            case "DamageArea":
                TakeDamage(1);
                break;
        }
    }

    void OnCollisionStay(Collision collision)
    {
        switch (collision.gameObject.tag)
        {
            case "Wall":
            case "DestroyableBox":
                bool isTouchingWallThisFrame = false;
                Vector3 contactNormal = Vector3.zero;
                Vector3 finalWallNormal = Vector3.zero;

                string contactDebug = "";
                foreach (ContactPoint contact in collision.contacts)
                {
                    float angle = Vector3.Angle(contact.normal, Vector3.up);
                    contactDebug += "ContactNormal: " + contact.normal + ", Angle: " + angle + "\n";
                    contactNormal += contact.normal;

                    // if there is at least one point with angle > threshold => we are touching wall
                    if (angle > collisionAngleThreshold && !isTouchingWallThisFrame)
                    {
                        isTouchingWallThisFrame = true;
                        finalWallNormal = contact.normal; // store the first contact normal
                    }
                }
                contactNormal.Normalize();
                isTouchingWall = isTouchingWallThisFrame;
                wallNormal = isTouchingWall ? contactNormal : Vector3.zero;
                // Debug.Log("Touching Wall: " + isTouchingWall + ", ContactNormal: " + contactNormal + "\n" + contactDebug);
                break;
            case "DieArea":
                TakeDamage(currentHealth);
                break;
            case "DamageArea":
                TakeDamage(1);
                break;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        switch (collision.gameObject.tag)
        {
            case "Wall":
            case "DestroyableBox":
                isTouchingWall = false;
                wallNormal = Vector3.zero;
                break;
        }
    }

    public void ExitBoxCollision()
    {
        StartCoroutine(ExitBoxCollisionCooldown());
    }

    private IEnumerator ExitBoxCollisionCooldown()
    {
        yield return new WaitForSeconds(0.1f);
        isTouchingWall = false;
        wallNormal = Vector3.zero;
    }

    private IEnumerator AttackCooldownRoutine()
    {
        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;
        attackHitbox.SetActive(false);
    }

    public void PlayJumpSound()
    {
        if (jumpSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(jumpSound);
        }
    }

    public void PlayLandingSound()
    {
        if (landingSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(landingSound);
        }
    }

    public void PlayAttackSound()
    {
        if (attackSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(attackSound);
        }
    }

    public void PlayDamageSound()
    {
        if (damageSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(damageSound);
        }
    }

    public bool IsAttacking()
    {
        return isAttacking;
    }
    
    public int GetMaxHealth()
    {
        return maxHealth;
    }
}