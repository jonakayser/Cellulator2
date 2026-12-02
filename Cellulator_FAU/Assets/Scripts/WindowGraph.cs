using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WindowGraph : MonoBehaviour
{

    [SerializeField] private GameObject totalImage;
    [SerializeField] private GameObject wildtypeImage;
    [SerializeField] private GameObject mutantImage;

    private RectTransform graphContainer;
    private float graphHeight;
    private float yMax;
    private float xSize;
    //private int currentGen = MainControl.control.numGenerations;
    //private int previousGen = 0;

    private float xPos;
    private float yPos;


    private void Awake()
    {
        graphContainer = transform.Find("graphContainer").GetComponent<RectTransform>();

    }

    private void CreateCircle(Vector2 anchoredPosition, GameObject cellType)
    {
        GameObject dataPoint = new GameObject("circle", typeof(Image));
        dataPoint.tag="datapoint";
        dataPoint.transform.SetParent(graphContainer, false);
        dataPoint.GetComponent<Image>().sprite = cellType.GetComponent<Image>().sprite;
        dataPoint.GetComponent<Image>().color = cellType.GetComponent<Image>().color;
        RectTransform rectTransform = dataPoint.GetComponent<RectTransform>();
        rectTransform.anchoredPosition = anchoredPosition;
        rectTransform.sizeDelta = new Vector2(5, 5);
        rectTransform.anchorMin = new Vector2(0, 0);
        rectTransform.anchorMax = new Vector2(0, 0);


    }


    private void AddPointsToGraph()
    {
        graphHeight = graphContainer.sizeDelta.y;
        yMax = MainControl.control.maxPopSize;
        xSize = 10f;

        xPos = MainControl.control.gameTimer * xSize;

        yPos = MainControl.control.numMutant / yMax * graphHeight;
        CreateCircle(new Vector2(xPos, yPos), mutantImage);

        yPos = MainControl.control.numWildType / yMax * graphHeight;
        CreateCircle(new Vector2(xPos, yPos), wildtypeImage);

        yPos = MainControl.control.numTotal / yMax * graphHeight;
        CreateCircle(new Vector2(xPos, yPos), totalImage);

    }

    private void FixedUpdate()
    {
        AddPointsToGraph();
    }

}
