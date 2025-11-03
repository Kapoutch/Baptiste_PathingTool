
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "NewScriptableObjectScript", menuName = "Scriptable Objects/NewScriptableObjectScript")]
public class NewScriptableObjectScript : ScriptableObject
{
    [SerializeField]

    private List<Vector3> m_waypoints;

    public List<Vector3> Waypoint 
    { get => m_waypoints; set => m_waypoints = value; }

    public float speed;
}
