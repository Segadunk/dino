using UnityEngine;

public class groundmovescript : MonoBehaviour
{
    public float movespeed=5f;
    public Transform groundendtracker;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        groundendtracker=transform.Find("groundendtracker");
    }

    // Update is called once per frame
    void Update()
    {
        transform.position+=Vector3.left*Time.deltaTime*movespeed;
        if (groundendtracker.transform.position.x < 9f)
        {
            transform.position=new Vector3(66.1f,-4.1f,0f);
        }
    }
}//class
