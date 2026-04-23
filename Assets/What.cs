using JetBrains.Annotations;
using UnityEngine;

public class What : MonoBehaviour
{
    public GameObject Cylinder;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("ahfuhwua");
        Cylinder = this.gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(15 * Time.deltaTime, 0, 0);
    }
}
