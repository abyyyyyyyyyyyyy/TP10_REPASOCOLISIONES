using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MovimientoBall : MonoBehaviour
{
    public TextMeshProUGUI mensaje;
    void Start()
    {
      mensaje.gameObject.SetActive(false);
    }

  
   void OnCollisionEnter(Collision col){
        
        if(col.gameObject.CompareTag("Breakable")){
            
            Destroy(col.gameObject);
             Debug.Log("Hubo colisión con un Breakable");
              mensaje.gameObject.SetActive(true);
            
        }
        
    

    }
}
