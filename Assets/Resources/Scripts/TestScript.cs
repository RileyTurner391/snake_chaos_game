using UnityEngine;

public class TestScript : MonoBehaviour
{
    public GameObject test_object;
    void Start()
    {
        PlayField_Grid.PlaceOnGrid(1,1, Instantiate(test_object));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
