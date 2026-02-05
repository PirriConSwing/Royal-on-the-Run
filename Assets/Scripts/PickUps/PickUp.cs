using UnityEngine;

public abstract class PickUp : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 100f;
    [SerializeField] AudioClip audioClip;

    const string playerString = "Player";

    protected LevelGenerator levelGenerator;
    

    private void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerString))
        {
            OnPickUp();
            AudioSource.PlayClipAtPoint(audioClip, transform.position, 0.12f);
            Destroy(gameObject);
        }
    }

    protected abstract void OnPickUp();

}
