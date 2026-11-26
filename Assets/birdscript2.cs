using UnityEngine;

public class birdscript2 : MonoBehaviour
{   
    public Rigidbody2D myrigidbody;
    public float flapstrength;
    public LogicScript logic;
    public bool birdisalive=true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       logic=GameObject.FindGameObjectWithTag("logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space)==true&&birdisalive==true){
        myrigidbody.linearVelocity=Vector2.up*flapstrength;
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        logic.gameover();
        birdisalive=false;
    }
}
