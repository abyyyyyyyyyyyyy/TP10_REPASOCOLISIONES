using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class colisiones : MonoBehaviour
{
 void OnCollisionEnter(Collision col){
 if(col.gameObject.CompareTag("colision")){
     Debug.Log("Hubo una colisión");
    
 }
}
}
