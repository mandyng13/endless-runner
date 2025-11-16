using UnityEngine;

public class HeartItem : MonoBehaviour
{
    public AudioClip collectSound;
    public float healAmount = 0.5f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerController player = collision.GetComponent<PlayerController>();
            player.Heal(healAmount);

            if (collectSound != null)
            {
                AudioSource.PlayClipAtPoint(collectSound, Camera.main.transform.position);
            }

            Destroy(gameObject);
        }
    }
}
