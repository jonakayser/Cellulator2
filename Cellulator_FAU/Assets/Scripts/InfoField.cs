using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InfoField : MonoBehaviour
{
    public Text generationsText;
    public Text wildTypeText;
    public Text mutantText;
    public Text totalText;
    public Text centerForceText;

    int generationsValue = 0;
    int wildTypeValue = 0;
    int mutantValue = 0;
    int totalValue = 0;
    int maxPopValue = 0;
    float centerForceValue = 0;

    private void getValues()
    {
        generationsValue = MainControl.control.numGenerations;
        wildTypeValue = MainControl.control.numWildType;
        mutantValue = MainControl.control.numMutant;
        totalValue = MainControl.control.numTotal;
        maxPopValue = MainControl.control.maxPopSize;
        centerForceValue = MainControl.control.centerForce;
    }

    private void updateGUI()
    {
        generationsText.text = generationsValue.ToString();
        wildTypeText.text = wildTypeValue.ToString();
        mutantText.text = mutantValue.ToString();
        totalText.text = totalValue.ToString() + "/" + maxPopValue.ToString();
        centerForceText.text = centerForceValue.ToString();
    }

    // Start is called before the first frame update
    void Start()
    {
        getValues();
    }

    // Update is called once per frame
    void Update()
    {
        getValues();
        updateGUI();
    }
}
