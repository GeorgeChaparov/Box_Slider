using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnTrigger : MonoBehaviour
{
    [SerializeField] private List<GameObject> ok = new List<GameObject>();
    // Start is called before the first frame update
    void Start()
    {
        foreach (var Object in ok)
        {
            Object.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerBody"))
        {
            foreach (var Object in ok)
            {
                Object.SetActive(true);
            }
        }
        
    }
}
