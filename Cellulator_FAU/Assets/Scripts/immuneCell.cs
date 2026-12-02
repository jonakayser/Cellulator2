using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class immuneCell : MonoBehaviour
{
    public float migrationSpeed = 1.0f;
    public float rotationSpeed = 200.0f;
    public float killRate = 0.5f; // Set your desired kill rate here

    void FixedUpdate()
    {
        transform.position = MainControl.control.ConstrainToSimulationPlane(transform.position);

        GameObject nearestCell = FindNearestCell();

        if (nearestCell != null)
        {
            Vector3 direction = MainControl.control.DirectionInSimulationSpace(nearestCell.transform.position - transform.position);

            // Rotate towards the nearest cell
            Quaternion toRotation = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, rotationSpeed * Time.deltaTime);
            
            // Move towards the nearest cell
            transform.position += direction * migrationSpeed * Time.deltaTime;
            transform.position = MainControl.control.ConstrainToSimulationPlane(transform.position);
        }
    }

    GameObject FindNearestCell()
    {
        GameObject[] cells = GameObject.FindGameObjectsWithTag("cell");
        GameObject nearestCell = null;
        float minDistance = Mathf.Infinity;

        foreach (GameObject cell in cells)
        {
            float distance = MainControl.control.DistanceBetween(transform.position, cell.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestCell = cell;
            }
        }

        return nearestCell;
    }

    void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("cell"))
        {
            // Kill the cell object based on the kill rate
            if (Random.value < killRate)
            {
                Destroy(other.gameObject);
                Debug.Log("Cell destroyed!");
            }
        }
    }
}
