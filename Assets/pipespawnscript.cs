using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject pipe;
    public float pipeDistance = 20f;   // gap between pipes, raise it for wider spacing
    private float timer = 0;
    public float heightOffset = 0.5f;
    private LogicScript logic;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("logic").GetComponent<LogicScript>();
        spawnPipe();
    }

    void Update()
    {
        if (logic.isGameOver) return;   // stop spawning after game over

        float currentSpawnRate = pipeDistance / logic.GetSpeed();

        if (timer < currentSpawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            spawnPipe();
            timer = 0;
        }
    }

    void spawnPipe()
    {
        float lowestpoint = transform.position.y - heightOffset;
        float highestpoint = transform.position.y + heightOffset;

        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestpoint, highestpoint), 0), transform.rotation);
    }
}