using System.Collections;
using UnityEngine;

namespace JasonFanning.Shield{
    public class ShieldScript : MonoBehaviour
    {
        [SerializeField] Animator anim;
        private static readonly int bashHash = Animator.StringToHash("Bash");
        [SerializeField] PlayerLogic playerMovements;
        [SerializeField] Transform player;
        [SerializeField] private float distance;

        private void OnTriggerEnter(Collider other)
        {
            distance = Vector3.Distance(transform.position, player.position);
            if(distance < 3f){
                anim.SetTrigger(bashHash);
                int rand = Random.Range(1, 10);
                if(rand < 6){ StartCoroutine(Bash()); }
                
            }
        }

        IEnumerator Bash(){
            playerMovements.enabled = false;
            yield return new WaitForSeconds(1.2f);
            playerMovements.enabled = true;
        }
    }
}