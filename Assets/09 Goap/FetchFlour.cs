using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FetchFlour : GoapAction
{
    public float workDuration;
    public Inventory mill;

    bool completed = false;
    float startTime = 0;

    public FetchFlour()
    {
        addPrecondition("hasStock", true);
        addPrecondition("hasFlour", false);
        addEffect("hasFlour", true);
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
        if (startTime == 0)
        {
            startTime = Time.time;
        }
        else if (Time.time - startTime > workDuration)
        {
            GetComponent<Inventory>().flourLevel += 5;
            mill.flourLevel -= 5;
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
