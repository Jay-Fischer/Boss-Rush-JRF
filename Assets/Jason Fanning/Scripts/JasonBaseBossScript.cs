using System.Collections;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

namespace JasonFanning.Boss{
    public class JasonBaseBossScript : MonoBehaviour
    {
        [SerializeField] Damager swordDamager;
        Animator anim;
        Damageable health;
        int maxHP;

        [Header("Targeting")]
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
            anim = GetComponent<Animator>();
            attackCD = timeBetweenAttacks;
            phase = 1;
        }

        private void Update()
        {
            if(!dead){
                if (withinProximity && phase == 2)
                {
                    proximityTime += Time.deltaTime;
                    anim.SetFloat(proximityHash, proximityTime);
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



        //Setters for Sensors and Animation Events
        public void UpdateDamage(int damage){
            swordDamager.SetDamageAmount(damage);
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
            else if (healthCurrent <= maxHP/3 && phase != 3){
                phase = 3;
                timeBetweenAttacks = 2;
                anim.SetBool(aggressiveHash, true);
            }
        }
    }
}

