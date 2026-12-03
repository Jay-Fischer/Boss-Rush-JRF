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
        bool canRotate;
        public float speed;
        public float lookSpeed;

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
        int phase;

        [Header("Blocking")]
        [SerializeField] float blockTimer;
        [SerializeField] GameObject ShieldColider;
        [SerializeField] CapsuleCollider BossDamageable;

        [Header("Animation Hashes")]
        private static readonly int blockingHash      = Animator.StringToHash("Blocking");
        private static readonly int chargingHash      = Animator.StringToHash("Charging");
        private static readonly int bashHash          = Animator.StringToHash("Bash");
        private static readonly int moveHash          = Animator.StringToHash("Moving");
        private static readonly int inRangeHash       = Animator.StringToHash("InRange");
        private static readonly int strongInRangeHash = Animator.StringToHash("StrongInRange");
        private static readonly int attackCodeHash    = Animator.StringToHash("AttackCode");
        private static readonly int attackHash        = Animator.StringToHash("Attack");
        private static readonly int aggressiveHash    = Animator.StringToHash("Aggressive");
        private static readonly int proximityHash     = Animator.StringToHash("CloseTime");
        private static readonly int deadHash          = Animator.StringToHash("Dead");

        private void Awake(){
            canRotate = true;
            ShieldColider.SetActive(false);
            attackCD = timeBetweenAttacks;
            phase = 1;
        }

        private void Update()
        {
            if(!dead){

                if (canRotate) {
                    Vector3 direction = playerTarget.position - parent.transform.position;
                    Quaternion targetRotation = Quaternion.LookRotation(direction);

                    parent.transform.rotation = Quaternion.Slerp(parent.transform.rotation, targetRotation, lookSpeed * Time.deltaTime);

                    //parent.transform.LookAt(new Vector3(playerTarget.position.x, 0, playerTarget.position.z)); 
                }
                if (withinProximity && phase == 2)
                {
                    proximityTime += Time.deltaTime;
                    anim.SetFloat(proximityHash, proximityTime);
                    if(proximityTime > 5.1f){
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

        public void BossMovement(){

        }

        

        //Setters for Sensors and Animation Events
        public void UpdateDamage(int damage){
            swordDamager.SetDamageAmount(damage);
        }

        public void SetCanRotate(int toggle){
            if (toggle == 1) { canRotate = true; }
            if (toggle == 2) { canRotate = false; }
        }

        public void ToggleShieldDamager(int toggle){
            if (toggle == 1) { ShieldColider.SetActive(true); }
            if (toggle == 2) { ShieldColider.SetActive(false);}
        }
        public void ToggleDamagable(int toggle){
            if (toggle == 1) { BossDamageable.enabled = true; }
            if (toggle == 2) { BossDamageable.enabled = false; }
        }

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

        public void SetOpeningStrike(){
            if(inOverheadRange && inSwingRange){
                attackCode = Random.Range(1, 3);
                anim.SetTrigger(attackHash);
                attackCD = timeBetweenAttacks;
            }
            else if (!inOverheadRange && inSwingRange){
                attackCode = Random.Range(1, 2);
                anim.SetTrigger(attackHash);
                attackCD = timeBetweenAttacks;
            }
            else if (inOverheadRange && !inSwingRange){
                attackCode = 3;
                anim.SetTrigger(attackHash);
                attackCD = timeBetweenAttacks;
            }
            else if (!inOverheadRange && !inSwingRange){
                attackCode = 0;
            }
            anim.SetInteger(attackCodeHash, attackCode);
        }

        public void SetHP(int max){
            maxHP = max;
        }

        public void UpdatePhase(int damage, int healthCurrent) {
            if (healthCurrent <= maxHP / 2 && phase != 2){ 
                phase = 2;
            }
            else if (healthCurrent <= maxHP/4 && phase != 3){
                phase = 3;
                timeBetweenAttacks = 1;
                anim.SetBool(aggressiveHash, true);
            }
        }
    }
}

