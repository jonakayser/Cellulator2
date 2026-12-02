using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mutant : Cell
{

    public void Reset()
    {
        growth_rate = 0.5f;
        mutation_rate = 0.0f;
        death_rate_treatment = 0f;
        isMutant = true;
    }

    // awake freshly spawned cell
    public override void Awake()
    {
        base.Awake();
        MainControl.control.numMutant += 1;
        
    }

    public void OnDestroy()
    {
        MainControl.control.numMutant -= 1;
    }
}
