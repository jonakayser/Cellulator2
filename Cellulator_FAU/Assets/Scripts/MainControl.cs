using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainControl : MonoBehaviour
{
    public enum SimulationDimension
    {
        [InspectorName("2D")]
        TwoD,
        [InspectorName("3D")]
        ThreeD
    }

    public static MainControl control;

    public GUIStyle myGUIStyle;
    public SimulationDimension simulationDimension = SimulationDimension.ThreeD;
    public int numGenerations = 0;
    public int numWildType = 0;
    public int numMutant = 0;
    public int numTotal = 0;
    public float maxDistFromCenter = 0.0f;
    public string treatStatus = "OFF";

    public int numWildTypInitial = 20;
    public int numMutantInitial = 1;
    public int deterministicMutantTime = 10;    // Time in generations after which a wild type cell will mutate to a mutant cell
    public int carryingCapacity = 1500;
    public int maxPopSize = 1000;
    public int maxGenerations = 100;
    public float growthLayerWidth = 3.0f;
    public float centerForce = 1.0f;
    public float brownianForce = 1.0f;
    public bool usePressureDependentGrowth = false;
    public float homeostaticPressure = 1.0f;
    public bool fixedSeed = true;
    public bool waitForGo = true;
    public bool holdGrowth = true;
    public bool isTransparent = false;
    public float transparencyAlpha = 0.1f;

    public float gameTimer = 0.0f;
    public float generationTime = 1.0f;
    public float treatmentIntensity = 1.0f;
    public bool treatmentOn = false;
    public bool treatmentOnlyOnDividingCells = false;
    public bool episodeDone = false;

    public GameObject wildType;
    public GameObject mutantType;
    public GameObject immuneCell;

    public GameObject UIobject;

    public bool Is2D()
    {
        return simulationDimension == SimulationDimension.TwoD;
    }

    public Vector3 ConstrainToSimulationPlane(Vector3 position)
    {
        if (Is2D())
        {
            position.y = 0.0f;
        }

        return position;
    }

    public Vector3 RandomSpawnPosition(float range)
    {
        Vector3 position = new Vector3(
            Random.Range(-range, range),
            Random.Range(-range, range),
            Random.Range(-range, range)
        );

        return ConstrainToSimulationPlane(position);
    }

    public Vector3 RandomDirection()
    {
        Vector3 direction;

        if (Is2D())
        {
            direction = new Vector3(Random.Range(-1.0f, 1.0f), 0.0f, Random.Range(-1.0f, 1.0f));
        }
        else
        {
            direction = new Vector3(Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f));
        }

        if (direction.sqrMagnitude == 0.0f)
        {
            return Is2D() ? Vector3.forward : Vector3.up;
        }

        return direction.normalized;
    }

    public Vector3 DirectionInSimulationSpace(Vector3 direction)
    {
        if (Is2D())
        {
            direction.y = 0.0f;
        }

        if (direction.sqrMagnitude == 0.0f)
        {
            return RandomDirection();
        }

        return direction.normalized;
    }

    public float DistanceFromCenter(Vector3 position)
    {
        return Is2D() ? new Vector2(position.x, position.z).magnitude : position.magnitude;
    }

    public float DistanceBetween(Vector3 firstPosition, Vector3 secondPosition)
    {
        if (Is2D())
        {
            firstPosition.y = 0.0f;
            secondPosition.y = 0.0f;
        }

        return Vector3.Distance(firstPosition, secondPosition);
    }

    private void Awake()
    {
        // make singleton controller (can only exist once)
        if (control == null)
        {
            control = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void killAllCells()
    {
        GameObject[] population = GameObject.FindGameObjectsWithTag("cell");
        foreach (GameObject cell in population)
        {
            GameObject.Destroy(cell);
        }
    }

    private void killAllImmuneCells()
    {
        GameObject[] population = GameObject.FindGameObjectsWithTag("immuneCell");
        foreach (GameObject cell in population)
        {
            GameObject.Destroy(cell);
        }
    }
    
    private void updateRadius()
    {
        GameObject[] population = GameObject.FindGameObjectsWithTag("cell");
        maxDistFromCenter = 0.0f;
        foreach (GameObject cell in population)
        {
            float cellDistance = DistanceFromCenter(cell.GetComponent<Transform>().position);
            if (cellDistance > maxDistFromCenter)
            {
                maxDistFromCenter = cellDistance;
            }
        }
    }

    private void clearAllDataPoints()
    {
        GameObject[] graph = GameObject.FindGameObjectsWithTag("datapoint");
        foreach (GameObject datapoint in graph)
        {
            GameObject.Destroy(datapoint);
        }
    }

    public void initializePopulation()
    {
        numTotal = 0;

        //for (int i = -1; i <= 1; i++)
        //{
        //    for (int j = -1; j <= 1; j++)
        //    {
        //        for (int k = -1; k <= 1; k++)
        //        {
        //            if (i == 0 && j == 0 && k == 0)
        //            {
        //                Instantiate(mutantType, new Vector3(i - 0.3f, j - 0.3f, k - 0.3f), Quaternion.identity); //mutant
        //                Instantiate(mutantType, new Vector3(i + 0.3f, j + 0.3f, k + 0.3f), Quaternion.identity); //mutant
        //                numTotal += 2;

        //            }
        //            else
        //            {
        //                Instantiate(wildType, new Vector3(i, j, k), Quaternion.identity); //wildtype
        //            }
        //            numTotal++;
        //        }
        //    }
        //}

        // spawn initial wild type cells
        for (int i = 0; i < numWildTypInitial; i++)
        {
            Vector3 position;
            if (numWildTypInitial == 1)
            {
                position = new Vector3(0, 0, 0); // Place the wild type cell at 0,0,0 if there is only one
            }
            else
            {
                position = RandomSpawnPosition(10.0f);
            }
            Instantiate(wildType, position, Quaternion.identity); // Spawn wild type cell at the determined position
            numTotal++;
        }

        // spawn initial mutants
        for (int i = 0; i < numMutantInitial; i++)
        {
            Vector3 position;
            if (numMutantInitial == 1)
            {
                position = new Vector3(0, 0, 0); // Place the mutant at 0,0,0 if numMutantInitial is 1
            }
            else
            {
                position = RandomSpawnPosition(12.0f);
            }
            Instantiate(mutantType, position, Quaternion.identity); // Spawn mutant at the determined position
            numTotal++;
        }
    }

    
    void SpawnImmuneCells()
    {
        for (int i = 0; i < 20; i++)
        {
            Instantiate(immuneCell, RandomSpawnPosition(12.0f), Quaternion.identity);
        }
    }

    public void ResetMain()
    {

        // set seed to 0
        if (fixedSeed)
        {
            Random.InitState(0);
        }

        treatStatus = "OFF";

        gameTimer = 0.0f;
        numGenerations = 0;
        treatmentOn = false;
        episodeDone = false;

        // clear the field
        killAllCells();
        killAllImmuneCells();
        clearAllDataPoints();

        //spawn initial pop
        initializePopulation();

        //hold until go trigger is activated
        if (waitForGo)
        {
            Time.timeScale = 0;
        }

        // reset transparency of wild type cells
        SetTransparencyOfWildTypeCells(1f);
        isTransparent = false;

    }

    // Set transparency of wild type cells
    void SetTransparencyOfWildTypeCells(float alpha)
    {
        Renderer renderer = wildType.GetComponent<Renderer>();
        if (renderer != null)
        {
            Color color = renderer.sharedMaterial.color;
            color.a = alpha;
            renderer.sharedMaterial.color = color;
        }
    }

    // Randomly select a wild type cell and mutate it
    public void MutateRandomWildTypeCell()
    {
        GameObject[] population = GameObject.FindGameObjectsWithTag("cell");
        List<GameObject> wildTypeCells = new List<GameObject>();

        foreach (GameObject cell in population)
        {
            Cell cellScript = cell.GetComponent<Cell>(); // Access the Cell script attached to the GameObject
            if (cellScript != null && !cellScript.isMutant) // Check if isMutant is false
            {
                wildTypeCells.Add(cell);
            }
        }

        if (wildTypeCells.Count > 0)
        {
            int randomIndex = Random.Range(0, wildTypeCells.Count);
            wildTypeCells[randomIndex].GetComponent<Cell>().proliferateMutant(); // Assuming proliferateMutant is a method in Cell script
        }
    }
    // Update is called once per frame
    void Update()
    {
        // start or reset epoisode
        if (Input.GetButtonDown("Fire2"))
        {
            if (Time.timeScale == 1)
            {
                Time.timeScale = 0;
                episodeDone = true;
            }
            else
            {
                Time.timeScale = 1;
            }
        }

        // start for mobile
        if (Input.touchCount == 2)
        {
            if (Time.timeScale == 0)
            {
                Time.timeScale = 1;
            }
        }   

        // reset for mobile
        if (Input.touchCount == 5)
        {
            if (Time.timeScale == 1)
            {
                Time.timeScale = 0;
                episodeDone = true;
            }
            else
            {
                Time.timeScale = 1;
            }
        }

        // crude implementation for central force on off -> needs to be improved
        if (Input.GetKeyDown(KeyCode.A) || Input.GetButtonDown("Fire3") || Input.touchCount == 3)
        {
            if (MainControl.control.centerForce != 0)
            {
                MainControl.control.centerForce = 0;
                MainControl.control.growthLayerWidth = 1000;
            }
            else
            {
                MainControl.control.centerForce = 800;
                MainControl.control.growthLayerWidth = 1;
            }

            // update the slider
            GameObject.Find("CenterForceSlider").GetComponent<CenterForceSlider>().UpdateSliderPosition();
        }

        // spwan immune cells
        if (Input.GetKeyDown(KeyCode.I))
        {
            SpawnImmuneCells();
        }

        // toggle transparency of wild type cells
        if (Input.GetKeyDown(KeyCode.T))
        {
            isTransparent = !isTransparent;
            SetTransparencyOfWildTypeCells(isTransparent ? transparencyAlpha : 1f);
        }

        // toggle visibility of user interface
        if (Input.GetKeyDown(KeyCode.U))
        {
            UIobject.SetActive(!UIobject.activeSelf);
        }

        // mutate a random wild type cell when M is pressed
        if (Input.GetKeyDown(KeyCode.M) || Input.GetButtonDown("Jump") || Input.touchCount == 4)
        {
            MutateRandomWildTypeCell();
        }

        // toggle pause with P
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (Time.timeScale == 1)
            {
                Time.timeScale = 0;
            }
            else
            {
                Time.timeScale = 1;
            }
        }



        // If max number of cells is reached, end episode
        if (numTotal >= maxPopSize || numGenerations >= maxGenerations)
        {
            if (waitForGo)
            {
                Time.timeScale = 0;

                if (Input.GetButtonDown("Fire2") || Input.touchCount == 2)
                {
                    episodeDone = true;
                }
            }
            else
            {
                episodeDone = true;
            }

        }

        // check if treatment is on
        if (treatmentOn)
        {
            treatStatus = "ON";
        }
        else
        {
            treatStatus = "OFF";
        }
    }

    void FixedUpdate()
    {
        // mutate one random wild type cell when the time first exceeds the deterministicMutantTime
        if (gameTimer <= deterministicMutantTime && gameTimer + Time.fixedDeltaTime > deterministicMutantTime)
        {
            MutateRandomWildTypeCell();
        }
        
        gameTimer += Time.fixedDeltaTime;
        numGenerations = Mathf.FloorToInt(gameTimer / generationTime);
        numTotal = numWildType + numMutant;
        updateRadius();
    }
}
