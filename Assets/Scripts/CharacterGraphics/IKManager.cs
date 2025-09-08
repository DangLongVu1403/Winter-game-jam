using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IKManager : MonoBehaviour
{
    public InverseKinematics m_root;
    public InverseKinematics m_end;
    public GameObject m_target;
    public float m_threshold = 0.05f;
    public float m_rate = 5.0f;
    float CalculateSlope( InverseKinematics inverseKinematics)
    {
        float deltaTheta = 0.01f;
        float distance1 = GetDistance( m_end.transform.position, m_target.transform.position);
        inverseKinematics.Rotate( deltaTheta );
        float distance2 = GetDistance( m_end.transform.position, m_target.transform.position);
        inverseKinematics.Rotate( -deltaTheta );
        return (distance2 - distance1) / deltaTheta;
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GetDistance(m_end.transform.position, m_target.transform.position) > m_threshold)
        {
            InverseKinematics current = m_root;
            while (current != null)
            {
                float slope = CalculateSlope(current);
                current.Rotate(-slope*m_rate);
                current = current.GetChild();
            }
        }
        
    }

    float GetDistance( Vector3 _point1, Vector3 _point2)
    {
        return Vector3.Distance( _point1, _point2);
    }
}
