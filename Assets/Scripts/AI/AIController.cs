using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace NeonDreams.AI
{
    /// <summary>
    /// Base AI controller for NPCs and enemies
    /// </summary>
    public class AIController : MonoBehaviour
    {
        #region AI Settings
        [Header("AI Settings")]
        [SerializeField] private AIType aiType = AIType.Patrol;
        [SerializeField] private float detectionRadius = 15f;
        [SerializeField] private float attackRange = 5f;
        [SerializeField] private float moveSpeed = 3f;
        [SerializeField] private float runSpeed = 6f;
        
        [Header("Patrol Settings")]
        [SerializeField] private Transform[] patrolPoints;
        [SerializeField] private float waitTime = 2f;
        
        [Header("Combat Settings")]
        [SerializeField] private float health = 50f;
        [SerializeField] private float damage = 10f;
        [SerializeField] private float attackCooldown = 1f;
        
        [Header("References")]
        [SerializeField] private LayerMask playerLayer;
        [SerializeField] private LayerMask obstacleLayer;
        
        public enum AIType
        {
            Passive,
            Patrol,
            Aggressive,
            Guard,
            Companion
        }
        
        #endregion
        
        #region State Machine
        private enum State
        {
            Idle,
            Patrol,
            Chase,
            Attack,
            Flee,
            Search
        }
        
        private State currentState = State.Idle;
        private Transform target;
        private Vector3 lastKnownPosition;
        private float stateTimer;
        private float attackTimer;
        private bool isAlerted;
        
        #endregion
        
        #region Unity Methods
        private void Start()
        {
            target = GameObject.FindGameObjectWithTag("Player")?.transform;
            currentState = State.Patrol;
        }
        
        private void Update()
        {
            if (target == null) return;
            
            float distanceToPlayer = Vector3.Distance(transform.position, target.position);
            
            // State machine
            switch (currentState)
            {
                case State.Idle:
                    HandleIdle(distanceToPlayer);
                    break;
                case State.Patrol:
                    HandlePatrol(distanceToPlayer);
                    break;
                case State.Chase:
                    HandleChase(distanceToPlayer);
                    break;
                case State.Attack:
                    HandleAttack(distanceToPlayer);
                    break;
                case State.Flee:
                    HandleFlee(distanceToPlayer);
                    break;
                case State.Search:
                    HandleSearch(distanceToPlayer);
                    break;
            }
            
            // Attack cooldown
            if (attackTimer > 0)
                attackTimer -= Time.deltaTime;
        }
        
        #endregion
        
        #region State Handlers
        private void HandleIdle(float distanceToPlayer)
        {
            if (CanSeePlayer(distanceToPlayer))
            {
                currentState = State.Chase;
                return;
            }
            
            stateTimer -= Time.deltaTime;
            if (stateTimer <= 0)
            {
                currentState = aiType == AIType.Patrol ? State.Patrol : State.Idle;
            }
        }
        
        private void HandlePatrol(float distanceToPlayer)
        {
            if (CanSeePlayer(distanceToPlayer))
            {
                currentState = State.Chase;
                return;
            }
            
            if (patrolPoints == null || patrolPoints.Length == 0)
            {
                currentState = State.Idle;
                stateTimer = waitTime;
                return;
            }
            
            // Move to patrol point
            Transform currentPoint = patrolPoints[GetCurrentPatrolIndex()];
            Vector3 direction = (currentPoint.position - transform.position).normalized;
            
            transform.position += direction * moveSpeed * Time.deltaTime;
            transform.LookAt(currentPoint);
            
            if (Vector3.Distance(transform.position, currentPoint.position) < 1f)
            {
                stateTimer = waitTime;
                currentState = State.Idle;
            }
        }
        
        private void HandleChase(float distanceToPlayer)
        {
            if (!CanSeePlayer(distanceToPlayer))
            {
                lastKnownPosition = target.position;
                currentState = State.Search;
                stateTimer = 5f;
                return;
            }
            
            if (distanceToPlayer <= attackRange)
            {
                currentState = State.Attack;
                return;
            }
            
            // Chase player
            Vector3 direction = (target.position - transform.position).normalized;
            transform.position += direction * runSpeed * Time.deltaTime;
            transform.LookAt(target);
        }
        
        private void HandleAttack(float distanceToPlayer)
        {
            if (distanceToPlayer > attackRange * 1.5f)
            {
                currentState = State.Chase;
                return;
            }
            
            transform.LookAt(target);
            
            if (attackTimer <= 0)
            {
                PerformAttack();
                attackTimer = attackCooldown;
            }
        }
        
        private void HandleSearch(float distanceToPlayer)
        {
            if (CanSeePlayer(distanceToPlayer))
            {
                currentState = State.Chase;
                return;
            }
            
            stateTimer -= Time.deltaTime;
            
            if (stateTimer <= 0)
            {
                currentState = State.Patrol;
            }
            else
            {
                // Search last known position
                Vector3 direction = (lastKnownPosition - transform.position).normalized;
                transform.position += direction * moveSpeed * 0.5f * Time.deltaTime;
            }
        }
        
        private void HandleFlee(float distanceToPlayer)
        {
            if (distanceToPlayer > detectionRadius * 2)
            {
                currentState = State.Patrol;
                return;
            }
            
            // Flee from player
            Vector3 fleeDirection = (transform.position - target.position).normalized;
            transform.position += fleeDirection * runSpeed * Time.deltaTime;
        }
        
        #endregion
        
        #region Helper Methods
        private bool CanSeePlayer(float distanceToPlayer)
        {
            if (distanceToPlayer > detectionRadius)
                return false;
            
            RaycastHit hit;
            Vector3 direction = (target.position - transform.position).normalized;
            
            if (Physics.Raycast(transform.position, direction, out hit, detectionRadius, playerLayer | obstacleLayer))
            {
                return hit.collider.CompareTag("Player");
            }
            
            return false;
        }
        
        private int GetCurrentPatrolIndex()
        {
            // Simple round-robin patrol
            return 0; // Simplified
        }
        
        private void PerformAttack()
        {
            // Deal damage to player
            Player.PlayerController player = target.GetComponent<Player.PlayerController>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }
            
            // Play attack animation/effect
            Debug.Log($"{gameObject.name} attacks for {damage} damage!");
        }
        
        #endregion
        
        #region Public Methods
        public void TakeDamage(float damage)
        {
            health -= damage;
            
            if (health <= 0)
            {
                Die();
            }
            else if (aiType != AIType.Aggressive)
            {
                // Become aggressive when attacked
                currentState = State.Chase;
            }
        }
        
        private void Die()
        {
            // Give rewards
            if (target != null)
            {
                Player.PlayerController player = target.GetComponent<Player.PlayerController>();
                player?.AddExperience(50);
                player?.AddCredits(25);
            }
            
            Destroy(gameObject);
        }
        
        public void SetAlerted(bool alerted)
        {
            isAlerted = alerted;
            if (alerted && currentState != State.Attack)
            {
                currentState = State.Chase;
            }
        }
        
        #endregion
        
        #region Debug
        private void OnDrawGizmosSelected()
        {
            // Draw detection radius
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRadius);
            
            // Draw attack range
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
            
            // Draw patrol path
            if (patrolPoints != null)
            {
                Gizmos.color = Color.blue;
                for (int i = 0; i < patrolPoints.Length; i++)
                {
                    if (patrolPoints[i] != null)
                    {
                        Gizmos.DrawSphere(patrolPoints[i].position, 0.5f);
                        if (i < patrolPoints.Length - 1 && patrolPoints[i + 1] != null)
                        {
                            Gizmos.DrawLine(patrolPoints[i].position, patrolPoints[i + 1].position);
                        }
                    }
                }
            }
        }
        
        #endregion
    }
}
