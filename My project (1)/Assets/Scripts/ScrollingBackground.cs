using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ScrollingBackground : MonoBehaviour
{
    [SerializeField] bool scrollingObject;
    [SerializeField] bool despawn;
    [SerializeField] bool spike;
    [SerializeField] bool pickUp;
 
    [SerializeField] float speed = 6f;

    SpriteRenderer sr;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {

        sr.material.mainTextureOffset = new Vector2(Time.deltaTime * 20, 0);

        if(scrollingObject)
        {
            transform.position += Vector3.left * 3.5f * Time.deltaTime;
        }

        //if(despawn)
        {
            //Destroy(GameObject);
        }

        //if(transform.position.x = 32)
        {
            
            
        }

        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Dennis");
    }




}
