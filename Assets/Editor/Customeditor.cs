using System;
using Unity.VisualScripting.ReorderableList.Element_Adder_Menu;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class Customeditor : EditorWindow
{
    [SerializeField]
    private VisualTreeAsset m_VisualTreeAsset = default;

    private Button button1;
    private Button button2;
    private Button button3;
    private Button button4;
    private Button button5;

    private FloatField xposition;
    private FloatField yposition;
    private FloatField zposition;

    private bool waiting = false;

    private int lastwaypoint;

    private bool spherespawned;

    private GameObject sphere;

    public NewScriptableObjectScript newScriptableObjectScript;

    [MenuItem("Window/UI Toolkit/Customeditor")]
    public static void ShowExample()
    {
        Customeditor wnd = GetWindow<Customeditor>();
        wnd.titleContent = new GUIContent("Customeditor");
    }

    public void CreateGUI()
    {
        // Each editor window contains a root VisualElement object
        VisualElement root = rootVisualElement;

        // VisualElements objects can contain other VisualElement following a tree hierarchy.
        VisualElement label = new Label("Hello World! From C#");
        root.Add(label);

        SceneView.duringSceneGui += EventClick;

        // Instantiate UXML
        VisualElement labelFromUXML = m_VisualTreeAsset.Instantiate();
        root.Add(labelFromUXML);

        button1 = root.Query<Button>("button1");
        button2 = root.Query<Button>("button2");
        xposition = root.Query<FloatField>("xposition");
        yposition = root.Query<FloatField>("yposition");
        zposition = root.Query<FloatField>("zposition");
        button3 = root.Query<Button>("button3");
        button4 = root.Query<Button>("button4");
        button5 = root.Query<Button>("button5");

        button1.clickable.clicked += OnButtonClicked;
        button2.clickable.clicked += OnButtonClicked2;
        button3.clickable.clicked += OnButtonClicked3;
        button4.clickable.clicked += OnButtonClicked4;
        button5.clickable.clicked += OnButtonClicked5;

        for (int i = 0; i < newScriptableObjectScript.Waypoint.Count; i++)
        {
            Vector3Field vector3Field = new Vector3Field("points");
            root.Add(vector3Field);
            vector3Field.value = newScriptableObjectScript.Waypoint[i];
        }
    }
    
    void OnButtonClicked3()
    {
        waiting = true;
    }

    void OnDisable()
    {
        SceneView.duringSceneGui -= EventClick;
    }
    
    private void OnButtonClicked()
    {
        Debug.Log("Meow");
    }
    private void OnButtonClicked2()
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.transform.position = new Vector3(xposition.value, yposition.value, zposition.value);
    }

    void EventClick(SceneView value)
    {
        if (waiting == true)
        {
            Debug.Log(Event.current);
            Ray ray = HandleUtility.GUIPointToWorldRay(Event.current.mousePosition);
            Physics.Raycast(ray, out RaycastHit hitInfo);
            if (Event.current.type == EventType.MouseDown)
            {
                waiting = false;
                newScriptableObjectScript.Waypoint.Add(hitInfo.point);
            }
        }
    }

    void OnButtonClicked4()
    {
        if (sphere == null)
        {
            sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        }
        
        sphere.transform.position = newScriptableObjectScript.Waypoint[0];
        spherespawned = true;
        lastwaypoint = 0;
    }

    void Update()
    {
        if (spherespawned)
        {
            if (lastwaypoint + 1 <= newScriptableObjectScript.Waypoint.Count - 1)
            {
                sphere.transform.position = Vector3.MoveTowards(sphere.transform.position, newScriptableObjectScript.Waypoint[lastwaypoint + 1], newScriptableObjectScript.speed * Time.deltaTime);

                if (sphere.transform.position == newScriptableObjectScript.Waypoint[lastwaypoint + 1])
                {
                    lastwaypoint += 1;
                }
            }

            else
            {
                spherespawned = false;
            }
        }
    }
    
    void OnButtonClicked5()
    {
        DestroyImmediate(sphere);
    }
}

