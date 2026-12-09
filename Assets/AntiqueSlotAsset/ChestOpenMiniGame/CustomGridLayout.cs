using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomGridLayout : MonoBehaviour
{
    public GameObject prefab;
    public int rows = 5;
    public int columns = 5;
    public float cellSize = 100.0f; // Size of each cell in the grid
    // Start is called before the first frame update
    void Start()
    {
        CreateGrid();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void CreateGrid()
    {
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                Vector3 position = new Vector3(col * cellSize, row * cellSize, -5);
                GameObject obj = Instantiate(prefab, position, Quaternion.identity);
                obj.transform.localPosition = position;
                obj.SetActive(true);

                // Optionally add a rigid body if not already on the prefab
                if (obj.GetComponent<Rigidbody>() == null)
                {
                    obj.AddComponent<Rigidbody>();
                }

                // Optionally parent the objects to organize hierarchy
                obj.transform.parent = this.transform;
            }
        }
    }
}
