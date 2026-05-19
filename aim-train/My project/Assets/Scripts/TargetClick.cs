// Dit script zorgt voor hit of een miss + hit geluid.

using UnityEngine;

public class TargetClick : MonoBehaviour
{
    public AudioClip hitSound;
    public float lifeTime = 2f;

    private bool wasHit = false;

    void Start()
    {
        Invoke(nameof(TimeUp), lifeTime);
    }

    void OnMouseDown()
    {
        if (wasHit) return;
        wasHit = true;

        if (hitSound != null && Camera.main != null)
            AudioSource.PlayClipAtPoint(hitSound, Camera.main.transform.position, 1f);

        if (GameManager.Instance != null)
            GameManager.Instance.AddScore();

        Destroy(gameObject);
    }

    void TimeUp()
    {
        if (wasHit) return;

        if (GameManager.Instance != null)
            GameManager.Instance.AddMiss();

        Destroy(gameObject);
    }
}