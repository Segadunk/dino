using UnityEngine;

public class dinoscript : MonoBehaviour
{
    public float jumpheight=5f;
    public Rigidbody2D dinobody;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            dinobody.linearVelocity=Vector2.up*jumpheight;
        }
    }
}//class
