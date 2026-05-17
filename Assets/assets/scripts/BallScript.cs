using UnityEngine;
using UnityEngine.EventSystems;

public class BallScript : MonoBehaviour, IPointerDownHandler
{
    public Rigidbody2D rb;
    private int spawnSpeed;

    public void OnPointerDown(PointerEventData eventData)
    {
        Destroy(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spawnSpeed = UnityEngine.Random.Range(5, 16);
        rb.AddForce(transform.up * spawnSpeed, ForceMode2D.Impulse);
        Debug.DrawRay(transform.position, transform.up * 2f, Color.green, 2f);
    }
}
