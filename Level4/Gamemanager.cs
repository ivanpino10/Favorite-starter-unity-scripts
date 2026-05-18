using UnityEngine;

public class Gamemanager : MonoBehaviour
{

    GameObject[] cubes;
    GameObject[] spheres;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // GameObject cube = GameObject.FindWithTag("Cube");
        cubes = GameObject.FindGameObjectsWithTag("Cube");

        spheres = GameObject.FindGameObjectsWithTag("Sphere");

        //Destroy(cube);


    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            foreach (GameObject g in cubes)
            {
                Destroy(g.gameObject);
            }
        }

        if(Input.GetKeyDown(KeyCode.S))
        {
            foreach (GameObject s in spheres)
            {
                Destroy(s.gameObject);
            }
        }
    }
}
