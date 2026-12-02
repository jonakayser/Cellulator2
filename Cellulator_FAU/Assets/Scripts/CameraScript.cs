using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraScript : MonoBehaviour
{

    public float turningSpeed = 30.0f;
    public Camera cam;
    public Vector3 threeDPosition = new Vector3(0.0f, 10.79f, -19.79f);
    public Vector3 threeDRotation = new Vector3(29.372f, 0.0f, 0.0f);
    public Vector3 twoDPosition = new Vector3(0.0f, 20.0f, 0.0f);
    public Vector3 twoDRotation = new Vector3(90.0f, 0.0f, 0.0f);
    public float twoDOrthographicSize = 15.0f;
    public Color color1 = new Color32(0, 0, 0, 255);
    public Color color2 = new Color32(255, 215, 0, 255);

    private MainControl.SimulationDimension appliedSimulationDimension;

    // Start is called before the first frame update
    void Start()
    {
        cam = GetComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        appliedSimulationDimension = MainControl.control.simulationDimension;
        ApplyCameraMode();
    }

    private void Update()
    {
        if (MainControl.control.simulationDimension != appliedSimulationDimension)
        {
            ApplyCameraMode();
        }

        if (MainControl.control.treatmentOn)
        {
            Color colorMix = color2;
            colorMix = color1 + (color2 - color1) * MainControl.control.treatmentIntensity;
            cam.backgroundColor = colorMix;
        }
        else
        {
            cam.backgroundColor = color1;
        }
        
    }

    void ApplyCameraMode()
    {
        appliedSimulationDimension = MainControl.control.simulationDimension;

        if (MainControl.control.Is2D())
        {
            transform.position = twoDPosition;
            transform.rotation = Quaternion.Euler(twoDRotation);
            cam.orthographic = true;
            cam.orthographicSize = twoDOrthographicSize;
        }
        else
        {
            transform.position = threeDPosition;
            transform.rotation = Quaternion.Euler(threeDRotation);
            cam.orthographic = false;
        }
    }
}
