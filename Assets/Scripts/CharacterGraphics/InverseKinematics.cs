using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InverseKinematics : MonoBehaviour
{
    public InverseKinematics handChild;
    public InverseKinematics GetChild()
    {
        return handChild;
    }

    public void Rotate( float _angle )
    {
        transform.Rotate( Vector3.forward * _angle );
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
