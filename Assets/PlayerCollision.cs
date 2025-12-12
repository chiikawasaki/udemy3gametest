using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void OnTriggerEnter(Collider other){
        if(other.CompareTag("Obstacle")){
            Destroy(other.gameObject);
        }
        else if(other.CompareTag("ScoreItem")){
            Destroy(other.gameObject);
        }
    }
}
