using UnityEngine;

[RequireComponent(typeof(Collider))]
public class FlagGoal : MonoBehaviour
{
    private void Awake()
    {
        // Garante que o collider da bandeira é um trigger
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Só reage se o jogador tocar na bandeira
        if (other.CompareTag("Player"))
        {
            Debug.Log("Nível concluído!");
        }
    }
}
