using UnityEngine;

public class WaypointDebug : MonoBehaviour
{
    public NewScriptableObjectScript newScriptableObjectScript;

    private void OnDrawGizmos()
    {
        for (int i = 0; i < newScriptableObjectScript.Waypoint.Count; i++)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(newScriptableObjectScript.Waypoint[i], 0.5f);
            if (i != newScriptableObjectScript.Waypoint.Count - 1)
                Gizmos.DrawLine(newScriptableObjectScript.Waypoint[i], newScriptableObjectScript.Waypoint[i + 1]);
        }
        
    }

}
