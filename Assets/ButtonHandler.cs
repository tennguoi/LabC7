using UnityEngine;

public class ButtonHandler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void onStart(){
        Debug.Log("[UI] click start");
    }
    public void onOption(){
        Debug.Log("[UI] click option");
    }
    public void onOver(){
        Debug.Log("[UI] click over");
    }
}
