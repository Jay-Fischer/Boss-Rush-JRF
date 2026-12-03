using UnityEngine;
using UnityEngine.Events;

namespace JasonFanning.Projectile{
    public class BetterProjectileDamager : MonoBehaviour
    {
        [SerializeField] int damageAmount;
        [SerializeField] float knockbackForce = 1;
        [SerializeField] GameObject hitEffectPrefab;
        [SerializeField] AudioClipCollection hitSounds;
        public LayerMask interactLayer;

        public UnityEvent OnContact;
        public UnityEvent OnSuccessfulHit;

        // Start is called before the first frame update
        void Start()
        {

        }

        public void SetDamageAmount(int amount)
        {
            damageAmount = amount;
        }

        private void OnTriggerEnter(Collider other)
        {
            if((interactLayer.value & (1 << other.gameObject.layer)) == 0){
                OnContact?.Invoke();
            }
                

            if (other.GetComponent<Damageable>())
            {
                Vector3 dir = other.transform.position - transform.position;
                dir.Normalize();

                Damage damage = new Damage();
                damage.amount = damageAmount;
                damage.direction = dir;
                damage.knockbackForce = knockbackForce;

                if (other.GetComponent<Damageable>().Hit(damage))
                {
                    OnSuccessfulHit?.Invoke();

                    if (hitEffectPrefab != null)
                    {
                        Instantiate(hitEffectPrefab, other.transform.position, Quaternion.identity);
                    }

                    if (hitSounds != null)
                        SoundEffectsManager.instance.PlayRandomClip(hitSounds.clips, true);
                }
            }
        }
    }
}

