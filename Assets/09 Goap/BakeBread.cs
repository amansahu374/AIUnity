using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BakeBread : GoapAction
{
    public float workDuration;

    bool completed = false;
    float startTime = 0;

    public BakeBread()
    {
        addPrecondition("hasFlour", true);
        addEffect("doJob", true);
    }

    public override bool checkProceduralPrecondition(GameObject agent)
    {
        return true;
    }

    public override bool isDone()
    {
        return completed;
    }

    public override bool perform(GameObject agent)
    {
        if(startTime == 0)
        {
            startTime = Time.time;
        }
        else if (Time.time - startTime > workDuration)
        {
            GetComponent<Inventory>().flourLevel -= 2;
            GetComponent<Inventory>().breadLevel += 1;
            completed = true;
        }
        return true;
    }

    public override bool requiresInRange()
    {
        return true;
    }

    public override void reset()
    {
        completed = false;
        startTime = 0;
    }
}
