using System.Collections;
using Unity.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace JasonFanning.Boss{
    public class JasonBaseBossScript : MonoBehaviour
    {
        [SerializeField] Damager swordDamager;
        [SerializeField] Animator anim;
        [SerializeField] NavMeshAgent agent;
        int maxHP;

        [Header("Movement")]
        [SerializeField] GameObject parent;
        bool attacking;
        bool moving;
        bool idling;
        public float speed;
        public float lookSpeed;
        [SerializeField] float idleTime;
        [SerializeField] float movingTime;

        [Header("Targeting")]
        [SerializeField] Transform playerTarget;
        private bool inSwingRange;
        private bool inOverheadRange;
        private float proximityTime;


        [Header("Attacking")]
        private bool dead;
        private bool withinProximity;
        private int attackCode;
        public float timeBetweenAttacks;
        public float attackCD;
        Vector3 chargeDirection;
        int phase;
        bool charging;


        [Header("Blocking")]
        [SerializeField] float blockTimer;
        [SerializeField] GameObject ShieldColider;
        [SerializeField] CapsuleCollider BossDamageable;

        [Header("Animation Hashes")]
        private static readonly int blockingHash      = Animator.StringToHash("Blocking");
        private static readonly int chargingHash      = Animator.StringToHash("Charging");
        private static readonly int moveHash          = Animator.StringToHash("Moving");
        private static readonly int inRangeHash       = Animator.StringToHash("InRange");
        private static readonly int strongInRangeHash = Animator.StringToHash("StrongInRange");
        private static readonly int attackCodeHash    = Animator.StringToHash("AttackCode");
        private static readonly int attackHash        = Animator.StringToHash("Attack");
        private static readonly int aggressiveHash    = Animator.StringToHash("Aggressive");
        private static readonly int proximityHash     = Animator.StringToHash("CloseTime");
        private static readonly int deadHash          = Animator.StringToHash("Dead");

        private void Awake(){
            forceIdle();
            idling = true;
            agent.speed = speed;
            attacking = false;
            ShieldColider.SetActive(false);
            attackCD = timeBetweenAttacks;
            phase = 1;
        }

        private void Update()
        {
            if(!dead){

                if (!attacking) {
                    if (idleTime > 0) {
                        idleTime -= Time.deltaTime;
                        idle();
                    }
                    else if (idleTime <= 0 && !moving) {
                        moving = true;
                        idling = false;
                        movingTime = Random.Range(3f, 6f);
                    }
                    if (movingTime > 0) { 
                        movingTime -= Time.deltaTime;
                        BossMovement();
                    }
                    else if (movingTime <= 0 && !idling) {
                        idling = true;
                        moving = false;
                        idleTime = Random.Range(2f, 4f);
                    }

                    if(!charging){
                        Vector3 direction = playerTarget.position - parent.transform.position;
                        direction.y = 0;
                        Quaternion targetRotation = Quaternion.LookRotation(direction);

                        parent.transform.rotation = Quaternion.Slerp(parent.transform.rotation, targetRotation, lookSpeed * Time.deltaTime);
                    }
                    
                }
                
                if (withinProximity && phase == 2)
                {
                    proximityTime += Time.deltaTime;
                    anim.SetFloat(proximityHash, proximityTime);
                    if(proximityTime > 3.6f){
                        proximityTime = 0;
                    }
                }
                if (attackCD > 0)
                {
                    attackCD -= Time.deltaTime;
                }
                else
                {
                    AttemptAttack();
                }
                if(blockTimer > 0){
                    blockTimer -= Time.deltaTime;
                    anim.SetBool(blockingHash, true);
                }
                else if(blockTimer <=0 ){
                    anim.SetBool(blockingHash, false);
                }
                
            }
        }

        void BossMovement(){
            if (!attacking && !charging)
            {
                float distance = Vector3.Distance(transform.position, playerTarget.position);
                if(distance > 5f){
                    agent.enabled = true;
                    agent.SetDestination(playerTarget.position);
                    anim.SetBool(moveHash, true);
                }
                else{
                    agent.enabled = false;
                    anim.SetBool(moveHash, false);
                }
            }
            else if (charging){
                    agent.enabled = true;
                Vector3 step = chargeDirection.normalized * agent.speed * Time.deltaTime;
                agent.Move(step);
            }
            else
            {
                agent.enabled = false;
                anim.SetBool(moveHash, false);
            }
        }
        void idle(){
            if(!charging){
                agent.enabled = false;
                anim.SetBool(moveHash, false);
            }
            else if(charging && agent.enabled == false){
                agent.enabled= true;
            }
        }
        

        //Setters for Sensors and Animation Events

        //Movement
        public void UpdateDamage(int damage){
            swordDamager.SetDamageAmount(damage);
        }

        public void SetAttacking(int toggle){
            if (toggle == 1) { attacking = true; }
            if (toggle == 2) { attacking = false; }
        }

        public void SetMoving(bool set){
            moving = set;
            anim.SetBool(moveHash, moving);
        }
        public void SetAgentSpeed(float multiplier){
            agent.speed = speed * multiplier;
        }


        //Component Toggles
        public void ToggleShieldDamager(int toggle){
            if (toggle == 1) { ShieldColider.SetActive(true); }
            if (toggle == 2) { ShieldColider.SetActive(false);}
        }
        public void ToggleDamagable(int toggle){
            if (toggle == 1) { BossDamageable.enabled = true; }
            if (toggle == 2) { BossDamageable.enabled = false; }
        }


        //Set booleans
        public void SetWithinProximity(bool prox){
            withinProximity = prox;
            if(withinProximity == false){
                proximityTime = 0;
                anim.SetFloat(proximityHash, proximityTime);
            }
        }

        public void SetInSwingRange(bool inRange){
            inSwingRange = inRange;
            anim.SetBool(inRangeHash, inSwingRange);
        }

        public void SetInOverheadRange(bool inRange){
            inOverheadRange = inRange;
            anim.SetBool(strongInRangeHash, inOverheadRange);
        }
        public void setDead(){
            dead = true;
            anim.SetBool(deadHash, dead);
        }
        public void GetRandomBlocking(){
            int rand = Random.Range(0, 25);
            if(rand <= 4){
                blockTimer = (Random.Range(1.5f, 3f));
            }
        }
        public void GetRandomCharge(){
            if(phase == 2){
                int rand = Random.Range(0, 25);
                if(rand <= 10){
                    StartCoroutine(startCharge());
                }
            }
        }

        //State Switch
        public void SetOpeningStrike()
        {
            if (inOverheadRange && inSwingRange)
            {
                attackCode = Random.Range(1, 3);
                anim.SetTrigger(attackHash);
                attackCD = timeBetweenAttacks;
            }
            else if (!inOverheadRange && inSwingRange)
            {
                attackCode = Random.Range(1, 2);
                anim.SetTrigger(attackHash);
                attackCD = timeBetweenAttacks;
            }
            else if (inOverheadRange && !inSwingRange)
            {
                attackCode = 3;
                anim.SetTrigger(attackHash);
                attackCD = timeBetweenAttacks;
            }
            else if (!inOverheadRange && !inSwingRange)
            {
                attackCode = 0;
            }
            anim.SetInteger(attackCodeHash, attackCode);
        }

        public void UpdatePhase(int damage, int healthCurrent)
        {
            if (healthCurrent <= maxHP / 2 && phase != 2)
            {
                phase = 2;
            }
            else if (healthCurrent <= maxHP / 4 && phase != 3)
            {
                phase = 3;
                speed = 6;
                timeBetweenAttacks = 1;
                anim.SetBool(aggressiveHash, true);
            }
        }

        public void forceIdle(){
            idleTime = Random.Range(2f, 4f);
        }

        IEnumerator startCharge(){
            chargeDirection = playerTarget.position - parent.transform.position;
            agent.ResetPath();
            anim.SetBool(chargingHash, true);
            charging = true;
            yield return new WaitForSeconds(4f);
            anim.SetBool(chargingHash, false);
            forceIdle();
            charging = false;
        }

        //Conditionals Setting and Resetting
        public void AttemptAttack(){
            if(attackCD <= 0){
                SetOpeningStrike();
            }
        }
        public void ResetAttackCD(){
            attackCD = timeBetweenAttacks;
        }

        public void ProjectileCheck(){
            blockTimer = 2f;
        }

        public void SetHP(int max){
            maxHP = max;
        }
    }
}