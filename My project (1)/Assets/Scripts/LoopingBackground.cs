using UnityEngine;

public class LoopingBackground : MonoBehaviour
{
    [SerializeField] GameObject backgroundPrefab;
    [SerializeField] GameObject groundPrefab;
    [SerializeField] Transform backgroundPrefabTransform;
    [SerializeField] Transform groundPrefabTransform;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void Despawn()
    {

    }
    
    // Update is called once per frame
    void Update()
    {
        //if (backgroundPrefabTransform.position.x = 32)
        {
            Despawn();
        }
    }
}
