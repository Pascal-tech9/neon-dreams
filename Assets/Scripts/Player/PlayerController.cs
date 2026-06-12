using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

namespace NeonDreams.Player
{
    /// <summary>
    /// Main player controller with advanced physics, movement, and combat
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(CapsuleCollider))]
    public class PlayerController : MonoBehaviour
    {
        #region Movement Settings
        [Header("Movement Settings")]
        [SerializeField] private float walkSpeed = 5f;
        [SerializeField] private float runSpeed = 10f;
        [SerializeField] private float crouchSpeed = 2.5f;
        [SerializeField] private float sprintSpeed = 15f;
        [SerializeField] private float jumpForce = 8f;
        [SerializeField] private float doubleJumpForce = 7f;
        [SerializeField] private float groundCheckDistance = 0.2f;
        [SerializeField] private float slopeCheckDistance = 0.5f;
        [SerializeField] private float playerHeight = 1.8f;
        [SerializeField] private float crouchHeight = 1f;
        
        [Header("Physics Settings")]
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float airControl = 0.5f;
        [SerializeField] private float stickToGroundForce = 5f;
        [SerializeField] private float pushForce = 5f;
        
        [Header("Combat Settings")]
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private 50f;
 float maxArmor =        [SerializeField] private float meleeDamage = 25f;
        [SerializeField] private float meleeRange = 2f;
        [SerializeField] private float attackCooldown = 0.5f;
        [SerializeField] private float dodgeDistance = 5f;
        [SerializeField] private float dodgeCooldown = 1f;
        
        [Header("Stealth Settings")]
        [SerializeField] private float stealthSpeed = 3f;
        [SerializeField] private float detectionRadius = 10f;
        
        [Header("References")]
        [SerializeField] private Camera playerCamera;
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private LayerMask obstacleLayer;
        
        #endregion
        
        #region Private Variables
        private Rigidbody rb;
        private CapsuleCollider capsule;
        private Vector3 velocity;
        private Vector3 moveDirection;
        private Vector3 groundNormal;
        private float currentSpeed;
        private float verticalVelocity;
        private float attackTimer;
        private float dodgeTimer;
        private int jumpCount;
        private bool isGrounded;
        private bool isCrouching;
        private bool isSprinting;
        private bool isStealthing;
        private bool isAttacking;
        private bool isDodging;
        private bool canDoubleJump;
        private bool isClimbing;
        private float defaultCameraHeight;
        
        // Skills
        private float hackingSkill = 10f;
        private float combatSkill = 10f;
        private float stealthSkill = 10f;
        private float socialSkill = 10f;
        private float engineeringSkill = 5f;
        private float athleticsSkill = 10f;
        private float perceptionSkill = 10f;
        private float medicineSkill = 5f;
        
        // Stats
        private float currentHealth;
        private float currentArmor;
        private float currentStamina;
        private int level = 1;
        private float experience = 0;
        private float credits = 500;
        
        // Inventory
        private List<Weapon> weapons = new List<Weapon>();
        private Weapon currentWeapon;
        private List<Augmentation> augmentations = new List<Augmentation>();
        private Dictionary<string, int> items = new Dictionary<string, int>();
        
        // Input
        private float horizontal;
        private float vertical;
        private bool jumpPressed;
        private bool sprintPressed;
        private bool crouchPressed;
        private bool attackPressed;
        private bool dodgePressed;
        private bool interactPressed;
        
        // Camera
        private float mouseX;
        private float mouseY;
        private float cameraRotationX;
        private float cameraRotationY;
        private float defaultFOV;
        
        // Animations (for future animation controller)
        public float Horizontal => horizontal;
        public float Vertical => vertical;
        public bool IsGrounded => isGrounded;
        public bool IsCrouching => isCrouching;
        public bool IsSprinting => isSprinting;
        public bool IsStealthing => isStealthing;
        public bool IsAttacking => isAttacking;
        public bool IsDodging => isDodging;
        public float CurrentHealth => currentHealth;
        public float MaxHealth => maxHealth;
        public float CurrentArmor => currentArmor;
        public float MaxArmor => maxArmor;
        public float CurrentStamina => currentStamina;
        public int Level => level;
        public float Experience => experience;
        public float Credits => credits;
        
        #endregion
        
        #region Unity Methods
        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            capsule = GetComponent<CapsuleCollider>();
            
            rb.freezeRotation = true;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            
            currentHealth = maxHealth;
            currentArmor = maxArmor;
            currentStamina = 100f;
            
            defaultCameraHeight = playerCamera.transform.localPosition.y;
            defaultFOV = playerCamera.fieldOfView;
            
            // Add default weapon
            weapons.Add(new Weapon("knife", "Combat Knife", 25, 2f, 0));
            currentWeapon = weapons[0];
        }
        
        private void Update()
        {
            HandleInput();
            HandleMovement();
            HandleCombat();
            HandleCamera();
            HandleAugmentations();
            UpdateUI();
            
            attackTimer = Mathf.Max(0, attackTimer - Time.deltaTime);
            dodgeTimer = Mathf.Max(0, dodgeTimer - Time.deltaTime);
        }
        
        private void FixedUpdate()
        {
            CheckGroundStatus();
            ApplyPhysics();
        }
        
        #endregion
        
        #region Input Handling
        private void HandleInput()
        {
            // Movement input
            horizontal = Input.GetAxis("Horizontal");
            vertical = Input.GetAxis("Vertical");
            
            // Mouse input
            mouseX = Input.GetAxis("Mouse X");
            mouseY = Input.GetAxis("Mouse Y");
            
            // Action inputs
            jumpPressed = Input.GetButtonDown("Jump");
            sprintPressed = Input.GetKey(KeyCode.LeftShift);
            crouchPressed = Input.GetKey(KeyCode.C);
            attackPressed = Input.GetMouseButton(0);
            dodgePressed = Input.GetKey(KeyCode.LeftControl);
            interactPressed = Input.GetKey(KeyCode.E);
            
            // Debug keys for testing
            #if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.F1)) AddExperience(100);
            if (Input.GetKeyDown(KeyCode.F2)) AddCredits(1000);
            if (Input.GetKeyDown(KeyCode.F3)) TakeDamage(10);
            #endif
        }
        #endregion
        
        #region Movement System
        private void HandleMovement()
        {
            if (isDodging) return;
            
            // Determine movement speed
            isCrouching = crouchPressed && isGrounded;
            isSprinting = sprintPressed && vertical > 0.5f && !isCrouching;
            isStealthing = Input.GetKey(KeyCode.LeftAlt) && !isSprinting;
            
            if (isCrouching)
                currentSpeed = crouchSpeed;
            else if (isStealthing)
                currentSpeed = stealthSpeed;
            else if (isSprinting)
                currentSpeed = sprintSpeed;
            else if (vertical != 0 || horizontal != 0)
                currentSpeed = runSpeed;
            else
                currentSpeed = walkSpeed;
            
            // Jumping
            if (jumpPressed && isGrounded)
            {
                Jump();
            }
            else if (jumpPressed && canDoubleJump && !isGrounded)
            {
                DoubleJump();
            }
            
            // Dodge
            if (dodgePressed && dodgeTimer <= 0 && (horizontal != 0 || vertical != 0))
            {
                Dodge();
            }
            
            // Calculate movement direction
            moveDirection = GetMovementDirection();
        }
        
        private Vector3 GetMovementDirection()
        {
            Vector3 forward = cameraPivot.forward;
            Vector3 right = cameraPivot.right;
            
            forward.y = 0;
            right.y = 0;
            
            forward.Normalize();
            right.Normalize();
            
            return (forward * vertical + right * horizontal).normalized;
        }
        
        private void Jump()
        {
            verticalVelocity = jumpForce;
            jumpCount = 1;
            canDoubleJump = HasAugmentation("double_jump");
            isGrounded = false;
        }
        
        private void DoubleJump()
        {
            verticalVelocity = doubleJumpForce;
            jumpCount = 2;
        }
        
        private void Dodge()
        {
            isDodging = true;
            dodgeTimer = dodgeCooldown;
            
            Vector3 dodgeDir = moveDirection;
            if (dodgeDir == Vector3.zero)
                dodgeDir = transform.forward;
            
            StartCoroutine(DodgeRoutine(dodgeDir));
        }
        
        private IEnumerator DodgeRoutine(Vector3 direction)
        {
            float elapsed = 0;
            float duration = 0.3f;
            Vector3 startPos = transform.position;
            Vector3 endPos = startPos + direction * dodgeDistance;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                transform.position = Vector3.Lerp(startPos, endPos, t);
                yield return null;
            }
            
            isDodging = false;
        }
        
        #endregion
        
        #region Physics System
        private void CheckGroundStatus()
        {
            RaycastHit hit;
            Vector3 feetPosition = transform.position + Vector3.down * (playerHeight / 2 - 0.1f);
            
            isGrounded = Physics.Raycast(feetPosition, Vector3.down, out hit, groundCheckDistance, groundLayer);
            
            if (isGrounded)
            {
                groundNormal = hit.normal;
                jumpCount = 0;
            }
            else
            {
                groundNormal = Vector3.up;
            }
            
            // Check for slopes
            CheckSlope();
        }
        
        private void CheckSlope()
        {
            RaycastHit hit;
            Vector3 origin = transform.position + Vector3.up * 0.1f;
            
            if (Physics.Raycast(origin, moveDirection, out hit, slopeCheckDistance, groundLayer))
            {
                float slopeAngle = Vector3.Angle(Vector3.up, hit.normal);
                
                if (slopeAngle > 45f)
                {
                    // Too steep - apply slide
                    Vector3 slideDir = Vector3.ProjectOnPlane(moveDirection, hit.normal);
                    rb.AddForce(slideDir * gravity * 0.5f, ForceMode.Acceleration);
                }
            }
        }
        
        private void ApplyPhysics()
        {
            // Apply gravity
            if (!isGrounded)
            {
                verticalVelocity += gravity * Time.fixedDeltaTime;
            }
            else
            {
                verticalVelocity = -stickToGroundForce;
            }
            
            // Apply movement
            Vector3 movement = moveDirection * currentSpeed;
            
            if (!isGrounded)
            {
                movement *= airControl;
            }
            
            // Apply to rigidbody
            Vector3 targetVelocity = movement + Vector3.up * verticalVelocity;
            rb.velocity = Vector3.Lerp(rb.velocity, targetVelocity, 0.5f);
            
            // Face movement direction
            if (moveDirection.magnitude > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 0.2f);
            }
        }
        
        #endregion
        
        #region Combat System
        private void HandleCombat()
        {
            if (attackPressed && attackTimer <= 0 && !isAttacking)
            {
                PerformAttack();
            }
        }
        
        private void PerformAttack()
        {
            isAttacking = true;
            attackTimer = attackCooldown;
            
            if (currentWeapon != null)
            {
                // Ranged attack
                PerformRangedAttack();
            }
            else
            {
                // Melee attack
                PerformMeleeAttack();
            }
            
            StartCoroutine(AttackRoutine());
        }
        
        private void PerformMeleeAttack()
        {
            Collider[] hitColliders = Physics.OverlapSphere(transform.position + transform.forward, meleeRange);
            
            foreach (var hitCollider in hitColliders)
            {
                IDamageable target = hitCollider.GetComponent<IDamageable>();
                if (target != null)
                {
                    float damage = meleeDamage * (1 + combatSkill / 100f);
                    target.TakeDamage(damage);
                    
                    // Apply force
                    Rigidbody targetRb = hitCollider.GetComponent<Rigidbody>();
                    if (targetRb != null)
                    {
                        targetRb.AddForce(transform.forward * pushForce, ForceMode.Impulse);
                    }
                }
            }
        }
        
        private void PerformRangedAttack()
        {
            if (currentWeapon != null)
            {
                Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
                RaycastHit hit;
                
                Vector3 shootDir = ray.direction;
                
                if (Physics.Raycast(ray, out hit, currentWeapon.range))
                {
                    IDamageable target = hit.collider.GetComponent<IDamageable>();
                    if (target != null)
                    {
                        float damage = currentWeapon.damage * (1 + combatSkill / 100f);
                        target.TakeDamage(damage);
                    }
                }
            }
        }
        
        private IEnumerator AttackRoutine()
        {
            yield return new WaitForSeconds(attackCooldown);
            isAttacking = false;
        }
        
        public void TakeDamage(float damage)
        {
            // Armor absorbs damage first
            if (currentArmor > 0)
            {
                float armorDamage = Mathf.Min(currentArmor, damage);
                currentArmor -= armorDamage;
                damage -= armorDamage;
            }
            
            currentHealth -= damage;
            
            if (currentHealth <= 0)
            {
                Die();
            }
            
            // Check for emergency medkit augmentation
            if (HasAugmentation("emergency_kit") && currentHealth < maxHealth * 0.3f)
            {
                currentHealth += 20f;
            }
        }
        
        private void Die()
        {
            Debug.Log("Player died!");
            // Trigger death sequence
            enabled = false;
            // Show game over screen
        }
        
        #endregion
        
        #region Camera System
        private void HandleCamera()
        {
            // Camera rotation
            cameraRotationX += mouseX * GameSettings.MouseSensitivity;
            cameraRotationY -= mouseY * GameSettings.MouseSensitivity;
            cameraRotationY = Mathf.Clamp(cameraRotationY, -80f, 80f);
            
            // Apply rotation
            cameraPivot.localRotation = Quaternion.Euler(cameraRotationY, 0, 0);
            transform.localRotation = Quaternion.Euler(0, cameraRotationX, 0);
            
            // FOV changes
            if (isSprinting && currentWeapon == null)
            {
                playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, defaultFOV + 10, Time.deltaTime * 5);
            }
            else
            {
                playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, defaultFOV, Time.deltaTime * 5);
            }
            
            // Crouch camera
            float targetHeight = isCrouching ? crouchHeight : defaultCameraHeight;
            Vector3 camPos = playerCamera.transform.localPosition;
            camPos.y = Mathf.Lerp(camPos.y, targetHeight, Time.deltaTime * 10);
            playerCamera.transform.localPosition = camPos;
        }
        
        #endregion
        
        #region Augmentation System
        private void HandleAugmentations()
        {
            // Handle augmentations that affect gameplay
            if (HasAugmentation("sandevistan"))
            {
                // Slow time effect
                Time.timeScale = 0.3f;
                StartCoroutine(ResetTimeScale(5f));
            }
            
            if (HasAugmentation("target_id"))
            {
                // Highlight enemies (handled in separate system)
            }
        }
        
        private IEnumerator ResetTimeScale(float duration)
        {
            yield return new WaitForSecondsRealtime(duration);
            Time.timeScale = 1f;
        }
        
        private bool HasAugmentation(string augId)
        {
            return augmentations.Exists(a => a.id == augId);
        }
        
        public void InstallAugmentation(Augmentation aug)
        {
            if (credits >= aug.cost)
            {
                credits -= aug.cost;
                augmentations.Add(aug);
                
                // Apply skill bonuses
                if (aug.skillBonuses != null)
                {
                    foreach (var bonus in aug.skillBonuses)
                    {
                        switch (bonus.Key)
                        {
                            case "hacking": hackingSkill += bonus.Value; break;
                            case "combat": combatSkill += bonus.Value; break;
                            case "stealth": stealthSkill += bonus.Value; break;
                            case "social": socialSkill += bonus.Value; break;
                            case "engineering": engineeringSkill += bonus.Value; break;
                            case "athletics": athleticsSkill += bonus.Value; break;
                            case "perception": perceptionSkill += bonus.Value; break;
                            case "medicine": medicineSkill += bonus.Value; break;
                        }
                    }
                }
                
                Debug.Log($"Installed augmentation: {aug.name}");
            }
        }
        
        #endregion
        
        #region UI Updates
        private void UpdateUI()
        {
            // Update health, armor, stamina UI
            // This would reference a UIManager
        }
        
        #endregion
        
        #region Public Methods
        public void AddExperience(float amount)
        {
            experience += amount;
            
            float xpNeeded = level * 1000f;
            while (experience >= xpNeeded)
            {
                experience -= xpNeeded;
                LevelUp();
                xpNeeded = level * 1000f;
            }
        }
        
        private void LevelUp()
        {
            level++;
            maxHealth += 10;
            maxArmor += 5;
            currentHealth = maxHealth;
            currentArmor = maxArmor;
            currentStamina = 100f;
            
            Debug.Log($"Leveled up to {level}!");
        }
        
        public void AddCredits(float amount)
        {
            credits += amount;
        }
        
        public bool SpendCredits(float amount)
        {
            if (credits >= amount)
            {
                credits -= amount;
                return true;
            }
            return false;
        }
        
        public void AddItem(string itemId, int quantity = 1)
        {
            if (items.ContainsKey(itemId))
                items[itemId] += quantity;
            else
                items[itemId] = quantity;
        }
        
        public bool UseItem(string itemId)
        {
            if (items.ContainsKey(itemId) && items[itemId] > 0)
            {
                items[itemId]--;
                if (items[itemId] <= 0)
                    items.Remove(itemId);
                return true;
            }
            return false;
        }
        
        public void EquipWeapon(Weapon weapon)
        {
            if (weapons.Contains(weapon))
            {
                currentWeapon = weapon;
            }
        }
        
        // Getters for skills
        public float HackingSkill => hackingSkill;
        public float CombatSkill => combatSkill;
        public float StealthSkill => stealthSkill;
        public float SocialSkill => socialSkill;
        public float EngineeringSkill => engineeringSkill;
        public float AthleticsSkill => athleticsSkill;
        public float PerceptionSkill => perceptionSkill;
        public float MedicineSkill => medicineSkill;
        
        #endregion
        
        #region Debug Gizmos
        private void OnDrawGizmosSelected()
        {
            // Draw attack range
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position + transform.forward, meleeRange);
            
            // Draw detection radius
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRadius);
        }
        
        #endregion
    }
    
    #region Supporting Classes
    [System.Serializable]
    public class Weapon
    {
        public string id;
        public string name;
        public float damage;
        public float range;
        public float cost;
        
        public Weapon(string id, string name, float damage, float range, float cost)
        {
            this.id = id;
            this.name = name;
            this.damage = damage;
            this.range = range;
            this.cost = cost;
        }
    }
    
    [System.Serializable]
    public class Augmentation
    {
        public string id;
        public string name;
        public string description;
        public float cost;
        public string type;
        public Dictionary<string, float> skillBonuses;
        
        public Augmentation(string id, string name, string description, float cost, string type)
        {
            this.id = id;
            this.name = name;
            this.description = description;
            this.cost = cost;
            this.type = type;
            this.skillBonuses = new Dictionary<string, float>();
        }
    }
    
    public interface IDamageable
    {
        void TakeDamage(float damage);
    }
    
    #endregion
}

namespace NeonDreams
{
    public static class GameSettings
    {
        public static float MouseSensitivity = 2f;
        public static float GameVolume = 1f;
        public static bool InvertYAxis = false;
    }
}
