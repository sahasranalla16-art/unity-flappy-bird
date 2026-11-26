using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{
    public LogicScript logic;
    public float deadZone = -45;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("logic").GetComponent<LogicScript>();
    }

    void Update()
    {
        transform.position += Vector3.left * logic.GetSpeed() * Time.deltaTime;

        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
    }
}