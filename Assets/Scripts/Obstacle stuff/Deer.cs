using UnityEngine;

public class Deer : Obstacle
{
    protected override void Start()
    {
        speed = Random.Range(5f, 10f);
    }

    public override float GetSpawnRate()
    {
        return Random.Range(3f, 5f); ;
    }

    protected override void Behaviour()
    {
        speed *= 0.0f;
        transform.Rotate(0.0f, 0.0f, 90.0f);

        GetComponent<BoxCollider>().enabled = false;

        Debug.Log("Oh deer!");
    }
}