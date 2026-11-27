using UnityEngine;

public class Villain : Character
{
    public Weapon weapon;
    public Transform position;

    public Villain(string name, Weapon weapon): base(name)
    {
        //example of Composition
        this.weapon = weapon;
    }

    public Villain(string name, Weapon weapon, Transform position): base(name)
    {
        //example of Composition
        this.weapon = weapon;
        this.position = position;
    }


    public Villain(string name) : base(name)
    {

    }

    public override void PrintStatsInfo()
    {
        Debug.LogFormat("hail: {0} - the destroyer of all with my {1}! Positioned at {2}", name, weapon, position.position);
    }

}
