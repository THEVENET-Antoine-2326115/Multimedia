using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Coin Settings")]
    [Tooltip("Valeur de la pièce")]
    public int coinValue = 1;

    [Header("Rotation (optionnel)")]
    [Tooltip("Fait tourner la pièce sur elle-même")]
    public bool rotate = true;
    public float rotationSpeed = 100f;

    private void Update()
    {
        if (rotate)
        {
            transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CoinCollector collector = other.GetComponent<CoinCollector>();

            if (collector != null)
            {
                collector.AddCoin(coinValue);

                Destroy(gameObject);
            }
            else
            {
                Debug.LogWarning("Le joueur n'a pas de CoinCollector !");
            }
        }
    }
}