using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleporter : MonoBehaviour
{
    [Header("Teleportation Settings")]
    [Tooltip("Point de destination où le joueur sera téléporté")]
    public Transform destination;

    [Header("Input Settings")]
    [Tooltip("Touche pour activer le téléporteur")]
    public KeyCode activationKey = KeyCode.E;

    private bool playerOnTeleporter = false;
    private GameObject player;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerOnTeleporter = true;
            player = other.gameObject;
            Debug.Log("Appuyez sur E pour vous téléporter");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerOnTeleporter = false;
            player = null;
        }
    }

    private void Update()
    {
        if (playerOnTeleporter && Input.GetKeyDown(activationKey))
        {
            if (destination != null)
            {
                Teleport();
            }
            else
            {
                Debug.LogWarning("Aucune destination définie pour le téléporteur !");
            }
        }
    }

    private void Teleport()
    {
        player.transform.position = destination.position;

        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        Debug.Log("Téléportation effectuée !");
    }
}