using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Myclass : MonoBehaviour
{
    [SerializeField]
    Vector3 m_Speed = new Vector3(1, 0, 0);

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Start");
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("Update" + Time.deltaTime);
        transform.Translate(new Vector3(1, 0, 0) * Time.deltaTime);
    }


}
