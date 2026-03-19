using UnityEngine;

public class Ball : MonoBehaviour
{
    private Rigidbody2D myRigidBody;

    public float sppedX = 100;
    public float sppedY = 100;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRigidBody = this.gameObject.GetComponent<Rigidbody2D>();

        Vector2 force = new Vector2(sppedX, sppedY);

        myRigidBody.AddForce(force);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
