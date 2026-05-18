using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
    public bool Click = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnMouseDown(){
        Click = true;
        if(Click==true){
        Debug.Log("Click en " + gameObject.name);
        transform.Translate(0,-1,0);
        }
    }
     void OnMouseUp(){
        Click = false;
        if(Click==false){
        Debug.Log("Click en " + gameObject.name);
        transform.Translate(0,1,0);
        }
    }

}
