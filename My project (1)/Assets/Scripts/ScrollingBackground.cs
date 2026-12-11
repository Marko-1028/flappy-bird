using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ScrollingBackground : MonoBehaviour
{
    [SerializeField] bool scrollingObject;
    [SerializeField] bool despawn;
    [SerializeField] bool spike;
    [SerializeField] bool pickUp;
 
    public float speed = 2f;
    
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(scrollingObject)
        {
            transform.position += Vector3.left * speed * Time.deltaTime;
        }

        //if(despawn)
        {
            //Destroy(GameObject);
        }

        //if(transform.position.x = 32)
        {
            
            
        }

        
    }

    


}
