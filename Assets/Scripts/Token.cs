using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Token : MonoBehaviour
{

    public int Value = 1;
    public AudioClip pickupSfx;


    private AudioSource audioSource;


    private void Awake()
    {
        // sees if the collider exists and that its a trigger
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;

        // adds "audiosource"
        audioSource = gameObject.AddComponent<AudioSource>();


        audioSource.playOnAwake = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        // if not (if(!)) colliding with the player, returns immediatly 
        if (!other.CompareTag("Player")) return;

        // Adds score if the UIManager exists
        if (UIManager.Instance != null)
        {
            UIManager.Instance.AddScore(Value);
        }

        // play the sound when player catches the token
        if (pickupSfx != null)
        {
            audioSource.PlayOneShot(pickupSfx);
            Destroy(gameObject, pickupSfx.length); // espera o som acabar
        }
        else
        {
            //Destroys the token after the sound is finished playin
            Destroy(gameObject);
        }

      } 
}
        

