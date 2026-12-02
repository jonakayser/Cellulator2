using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

public class TreatmentAgent : Agent
{
    public float currentReward = 0f;

    public override void OnEpisodeBegin()
    {
        // reset MainControl
        MainControl.control.GetComponent<MainControl>().ResetMain();
        currentReward = 0f;
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation((float)MainControl.control.numTotal / (float)MainControl.control.maxPopSize);
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        MainControl.control.treatmentOn = true;//(actions.DiscreteActions[0] == 1);
        MainControl.control.treatmentIntensity = actions.DiscreteActions[0]; // (actions.ContinuousActions[0]+1.0f)/2.0f;


        float normDistanceToMax = Mathf.Max(0.001f,((float)MainControl.control.maxPopSize - (float)MainControl.control.numTotal)/ (float)MainControl.control.maxPopSize);

        // set reward
        //currentReward = MainControl.control.treatmentIntensity;
        //currentReward = LogNormal(normDistanceToMax, 0.0f, 1.4f);
        //currentReward = GaussNormal(normDistanceToMax, 0.5f, 0.1f);
        //currentReward = -Mathf.Pow(Mathf.Log(1.0f + ((float)MainControl.control.maxPopSize*0.8f - (float)MainControl.control.numTotal) / (float)MainControl.control.maxPopSize),2);
        //currentReward = Mathf.Log(1.0f+((float)MainControl.control.maxPopSize - (float)MainControl.control.numMutant)/(float)MainControl.control.maxPopSize);
        currentReward = 1;

        //// give reward if treatment is given
        //if (((float)MainControl.control.numTotal / (float)MainControl.control.maxPopSize) > 0.5f)
        //{
        //    if (MainControl.control.treatmentIntensity > 0)
        //    {
        //        currentReward = 1;
        //    }
        //    else
        //    {
        //        currentReward = -1;
        //    }
            
        //}
        //else
        //{
        //    if (MainControl.control.treatmentIntensity > 0)
        //    {
        //        currentReward = -1;
        //    }
        //    else
        //    {
        //        currentReward = 1;
        //    }
        //}
        AddReward(currentReward);
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        ActionSegment<int> discreteActions = actionsOut.DiscreteActions;
        ActionSegment<float> continuousActions = actionsOut.ContinuousActions;
        discreteActions[0] = (int)Input.GetAxisRaw("Horizontal");
        //continuousActions[0] = 2.0f*Input.GetAxis("Vertical")-1.0f;

        //for mobile device control
        if (Input.touchCount == 1)
        {
            //continuousActions[0] = 1.0f;
            discreteActions[0] = 1;
        }
    }

    private float LogNormal(float x, float mu, float sigma)
    {
        float result = 1 / (x * sigma * Mathf.Sqrt(2 * Mathf.PI)) * Mathf.Exp(-Mathf.Pow(Mathf.Log(x)-mu,2) / (2 * Mathf.Pow(sigma, 2)));
        return result;
    }

    private float GaussNormal(float x, float mu, float sigma)
    {
        float result = 1 / (sigma * Mathf.Sqrt(2 * Mathf.PI)) * Mathf.Exp(-0.5f*Mathf.Pow((x - mu)/sigma, 2));
        return result;
    }

    private void Update()
    {
        if (MainControl.control.episodeDone)
        {
            //SetReward(MainControl.control.numGenerations/50f);
            EndEpisode();
        }

    }
}
