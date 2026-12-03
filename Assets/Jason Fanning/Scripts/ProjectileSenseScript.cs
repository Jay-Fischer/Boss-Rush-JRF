using UnityEngine;
using UnityEngine.Events;

public class ProjectileSenseScript : MonoBehaviour
{
    public UnityEvent BlockProjectile;
    private void OnTriggerStay(Collider other)
    {
        if(other.TryGetComponent(out Projectile projectile)){
            BlockProjectile?.Invoke();
        }
    }
}
