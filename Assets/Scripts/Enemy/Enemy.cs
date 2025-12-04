using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;
    // Start is called before the first frame update
    void Start()
    {
        playerController.amountEnemies++;
    }
    void OnDestroy()
    {
        playerController.DiscountEnemyAfterDead();
    }
}
