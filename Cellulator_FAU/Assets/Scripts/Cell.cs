using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cell : MonoBehaviour
{

    public GameObject mytype;
    public GameObject mutant;

    public float ave_generation_time = 1.0f;
    public float generation_noise_scale = 0.2f;
    public float growth_rate = 1.0f; // growth per game second
    public float mutation_rate = 0.1f;
    public float death_rate = 0.0f;
    public float growth_rate_treatment = 0.0f;
    public float death_rate_treatment = 2.0f;
    public static float offspringDistance = 0.6f;
    public float distanceFromCenter;
    public float localPressure;

    public bool isMutant = false;
    public float adjustedGrowthRate;
    public float adjustedDeathRate;

    public GameObject nextCellType;
    //public bool treatmentOn = false;
    public float generation_time = 1.0f;
    public float cellCylceState = 0;
    public Vector3 spawn_position;

    private Rigidbody rb;
    private float accumulatedPressure;

    Vector3 OffspringDirection()
    {
        return MainControl.control.DirectionInSimulationSpace(transform.forward);
    }

    void RotateRandomlyInSimulationSpace(Transform targetTransform)
    {
        if (MainControl.control.Is2D())
        {
            targetTransform.rotation = Quaternion.Euler(0.0f, Random.Range(0.0f, 360.0f), 0.0f);
        }
        else
        {
            targetTransform.Rotate(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360), Space.Self);
        }
    }

    void ConstrainRigidbodyToSimulationPlane()
    {
        if (!MainControl.control.Is2D())
        {
            return;
        }

        transform.position = MainControl.control.ConstrainToSimulationPlane(transform.position);

        if (rb != null)
        {
            Vector3 velocity = rb.linearVelocity;
            velocity.y = 0.0f;
            rb.linearVelocity = velocity;

            Vector3 angularVelocity = rb.angularVelocity;
            angularVelocity.x = 0.0f;
            angularVelocity.z = 0.0f;
            rb.angularVelocity = angularVelocity;
        }
    }

    void UpdateLocalPressure()
    {
        localPressure = accumulatedPressure;
        accumulatedPressure = 0.0f;
    }

    float PressureGrowthMultiplier()
    {
        return Mathf.Max(0.0f, MainControl.control.homeostaticPressure - localPressure);
    }

    // spawn offspring
    void proliferate()
    {
        // choose which type to spawn
        if (Random.value < mutation_rate)
        {
            nextCellType = mutant;
        }
        else
        {
            nextCellType = mytype;

        }

        //spawn new cell
        spawn_position = MainControl.control.ConstrainToSimulationPlane(transform.position + OffspringDirection() * offspringDistance);
        GameObject offspring = (GameObject)Instantiate(nextCellType, spawn_position, Quaternion.identity);
        RotateRandomlyInSimulationSpace(offspring.transform);

        // randomly rotate mother to new orientation
        RotateRandomlyInSimulationSpace(transform);

        // reset timer and time to next proliferation
        cellCylceState = 0.0f;
        generation_time = ResetGenerationTime();
    }

    // proliferate mutated
    public void proliferateMutant()
    {
        //spawn new cell
        spawn_position = MainControl.control.ConstrainToSimulationPlane(transform.position + OffspringDirection() * offspringDistance);
        GameObject offspring = (GameObject)Instantiate(mutant, spawn_position, Quaternion.identity);
        RotateRandomlyInSimulationSpace(offspring.transform);

        // randomly rotate mother to new orientation
        RotateRandomlyInSimulationSpace(transform);

        // reset timer and time to next proliferation
        cellCylceState = 0.0f;
        generation_time = ResetGenerationTime();
    }

    bool ShouldApplyTreatmentThisStep(bool decidedToDivideThisStep)
    {
        if (!MainControl.control.treatmentOn)
        {
            return false;
        }

        if (!MainControl.control.treatmentOnlyOnDividingCells)
        {
            return true;
        }

        return decidedToDivideThisStep;
    }

    bool Die(bool applyTreatmentEffects)
    {
        adjustedDeathRate = death_rate;
        if (applyTreatmentEffects)
        {
            adjustedDeathRate = death_rate - (death_rate - death_rate_treatment) * MainControl.control.treatmentIntensity;
        }

        if (Random.value < adjustedDeathRate * Time.fixedDeltaTime / ave_generation_time) // natural death
        {
            Destroy(gameObject, 0.01f);
            return true;
        }
        else
        {
            if (applyTreatmentEffects && Random.value < death_rate_treatment * MainControl.control.treatmentIntensity * Time.fixedDeltaTime / ave_generation_time) // treatment death
            {
                Destroy(gameObject, 0.01f);
                return true;
            }
        }

        return false;
    }


    public float ResetGenerationTime()
    {
        return ave_generation_time + Random.Range(-generation_noise_scale, generation_noise_scale);
    }

    public float AdjustedGrowthRate(bool applyTreatmentEffects)
    {
        if (MainControl.control.centerForce == 0)    //use carrying capacity for spatially unstructured growth
        {
            // growth rate adjusted due to carrying capacity
            adjustedGrowthRate = growth_rate * (1.0f - (float)MainControl.control.numTotal / (float)MainControl.control.carryingCapacity);
        }
        else
        {
            // growth rate adjusted due to distance from edge
            distanceFromCenter = MainControl.control.DistanceFromCenter(transform.position);
            if ((MainControl.control.maxDistFromCenter - distanceFromCenter) < MainControl.control.growthLayerWidth)
            {
                if (applyTreatmentEffects)
                {
                    adjustedGrowthRate = growth_rate - (growth_rate - growth_rate_treatment) * MainControl.control.treatmentIntensity;
                }
                else
                {
                    adjustedGrowthRate = growth_rate;
                }
            }
            else
            {
                adjustedGrowthRate = 0;
            }
        }


        //// exponential growth layer
        //adjustedGrowthRate = growth_rate - (growth_rate - growth_rate_treatment) * MainControl.control.treatmentIntensity;  //adjust for treatment
        //adjustedGrowthRate = adjustedGrowthRate * Mathf.Exp(-(MainControl.control.maxDistFromCenter - distanceFromCenter) / MainControl.control.growthLayerWidth); //adjust for distance from font

        if (MainControl.control.usePressureDependentGrowth)
        {
            adjustedGrowthRate *= PressureGrowthMultiplier();
        }

        return adjustedGrowthRate;
    }

    // Start is called before the first frame update
    public virtual void Awake()
    {
        cellCylceState = 0.0f;
        generation_time = ResetGenerationTime();
        gameObject.tag = "cell";
        transform.position = MainControl.control.ConstrainToSimulationPlane(transform.position);
        distanceFromCenter = MainControl.control.DistanceFromCenter(transform.position);
        rb = GetComponent<Rigidbody>();
        localPressure = 0.0f;
        accumulatedPressure = 0.0f;
    }

    private void FixedUpdate()
    {
        ConstrainRigidbodyToSimulationPlane();
        UpdateLocalPressure();

        // advance cell cycle
        bool restrictTreatmentToDivisionStep = MainControl.control.treatmentOnlyOnDividingCells;

        if (restrictTreatmentToDivisionStep)
        {
            // When restricted, treatment cannot influence growth before the division decision is reached.
            cellCylceState += AdjustedGrowthRate(false) * Time.fixedDeltaTime;
        }
        else
        {
            cellCylceState += AdjustedGrowthRate(true) * Time.fixedDeltaTime;
        }

        bool decidedToDivideThisStep = cellCylceState >= generation_time && !MainControl.control.holdGrowth;
        bool applyTreatmentEffects = ShouldApplyTreatmentThisStep(decidedToDivideThisStep);

        // check if this cell dies
        bool diedThisStep = Die(applyTreatmentEffects);

        // if it did not die yet, proliferate
        if (decidedToDivideThisStep && !diedThisStep)
        {
            proliferate();
        }

        // apply central force to condense spheroid
        Vector3 centerDirection = MainControl.control.ConstrainToSimulationPlane(transform.position);
        if (centerDirection.sqrMagnitude > 0.0f)
        {
            rb.AddForce(-centerDirection.normalized * MainControl.control.centerForce, ForceMode.Force);
        }

        // apply brownian force
        rb.AddForce(MainControl.control.RandomDirection() * MainControl.control.brownianForce, ForceMode.Force);

        ConstrainRigidbodyToSimulationPlane();
    }

    private void OnCollisionStay(Collision collision)
    {
        if (!MainControl.control.usePressureDependentGrowth || !collision.gameObject.CompareTag("cell"))
        {
            return;
        }

        ContactPoint[] contacts = collision.contacts;
        if (contacts.Length == 0)
        {
            return;
        }

        float impulsePerContact = collision.impulse.magnitude / contacts.Length;
        foreach (ContactPoint contact in contacts)
        {
            Vector3 directionToCenter = MainControl.control.ConstrainToSimulationPlane(transform.position - contact.point);
            if (directionToCenter.sqrMagnitude == 0.0f)
            {
                continue;
            }

            float inwardFraction = Mathf.Abs(Vector3.Dot(contact.normal.normalized, directionToCenter.normalized));
            accumulatedPressure += impulsePerContact * inwardFraction;
        }
    }
}
