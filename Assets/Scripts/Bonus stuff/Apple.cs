using UnityEngine;

public class Apple : Food
{
    protected override void Start()
    {
        base.Start();

        Debug.Log("Theres no doctor here");
    }
}