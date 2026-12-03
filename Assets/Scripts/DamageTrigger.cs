
using UnityEngine;

public class DamageTrigger : MonoBehaviour
{
    private EnemyLogic enemyLogic;

    void Awake()
    {
        enemyLogic = GetComponentInParent<EnemyLogic>();
    }

    private void OnTriggerStay(Collider other)
    {
        if (enemyLogic != null)
        {
            enemyLogic.CheckPlayerContact(other);
        }
    }
}
