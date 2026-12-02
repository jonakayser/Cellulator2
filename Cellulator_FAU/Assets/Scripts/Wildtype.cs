using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wildtype : Cell
{
    // awake freshly spawned cell
    public override void Awake()
    {
        base.Awake();
        MainControl.control.numWildType += 1;
    }

    public void OnDestroy()
    {
        MainControl.control.numWildType -= 1;
    }
}
