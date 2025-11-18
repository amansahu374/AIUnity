using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RefillMill : GoapAction
{
    public float workDuration;
    public Inventory mill;

    bool completed = false;
    float startTime = 0;

    public RefillMill()
    {
        addPrecondition("hasWheat", true);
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
            mill.flourLevel += 1;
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
