using UnityEngine;


public class Collectible : MonoBehaviour
{
    [SerializeField] float spinSpeed = 90f;   // How fast the coin spin 

    bool collected;

    void Update()
    {
        // spins the coin around 
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
    }

    // when somthing collides with the coin 
    void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        // makes is so only the player can collect the coin 
        if (other.GetComponentInParent<PlayerMovement>() == null) return;

        collected = true;
        GameManager.Instance.Collect();
        gameObject.SetActive(false);   // Hides the coin
    }
}
