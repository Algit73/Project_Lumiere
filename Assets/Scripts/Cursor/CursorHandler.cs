using UnityEngine;
using UnityEngine.EventSystems;


// this class will handle cursor actions like which object is currently being hover or which one we will click on

public class CursorHandler : MonoBehaviour
{
    [SerializeField] private LayerMask clickableMask;

    private Camera _mainCam;
    private Transform _objectTr;
    private IClickable _clickable;
    private bool _isFound;

    private void Awake() => _mainCam = Camera.main;

    private void Update()
    {
        // Don't let clicks/hover fall through UI (buttons, panels, etc.) onto world objects behind them.
        if (IsPointerOverUI())
        {
            _isFound = false;
            _objectTr = null;
            return;
        }

        Ray ray = _mainCam.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 1000f, clickableMask, QueryTriggerInteraction.Ignore))
        {
            Transform hitTransform = hit.transform;
            bool newObjectIsFound = _objectTr == null || (_objectTr != null && _objectTr != hitTransform);

            if (newObjectIsFound)
            {
                _isFound = true;
                _objectTr = hitTransform;
                _clickable = hitTransform.GetComponent<IClickable>();
                
                // Process the hit object and all its children
                ProcessAllChildren(hitTransform);
            }
        }



        // if (Physics.Raycast(ray, out hit, 1000f, clickableMask, QueryTriggerInteraction.Ignore))
        // {
        //     bool newObjectIsFound = _objectTr == null || (_objectTr != null && _objectTr != hit.transform);

        //     if (newObjectIsFound)
        //     {
        //         _isFound = true;
        //         _objectTr = hit.transform;
        //         _clickable = _objectTr.GetComponent<IClickable>();
        //     }
        // }
        else if (Physics.Raycast(ray, out hit, 1000f))
        {
            _isFound = false;
            _objectTr = hit.transform;
        }
        else
        {
            _isFound = false;
            _objectTr = null;
        }

        if (_isFound && Input.GetMouseButtonDown(0))
        {
            _clickable.OnClick();
        }
    }

    /// <summary>True when the pointer (mouse or, on touch devices, the active finger) is over a uGUI element.</summary>
    private static bool IsPointerOverUI()
    {
        if (EventSystem.current == null) return false;

        if (Input.touchCount > 0)
            return EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);

        return EventSystem.current.IsPointerOverGameObject();
    }

    // private Transform FindRootTransform(Transform hitTransform)
    // {
    // // Find the topmost parent with a specific component or tag
    // // This could be your custom component, or a tag like "SelectableParent"
    // while (hitTransform.parent != null && 
    //        !hitTransform.GetComponent<YourParentIdentifierComponent>() && 
    //        !hitTransform.CompareTag("SelectableParent"))
    //     {
    //     hitTransform = hitTransform.parent;
    //     }
    // return hitTransform;
    // }

    private void ProcessAllChildren(Transform parent)
    {
    // Do something with the parent
        Debug.Log("Processing: " + parent.name);

        // Process all immediate children
        foreach (Transform child in parent)
        {
            // Do something with each child
            Debug.Log("Processing child: " + child.name);

            // Recursively process grandchildren
            ProcessAllChildren(child);
        }
    }

    

    void SelectAllChildren(Transform parent)
    {
        // Select or highlight the parent
        Debug.Log("Selected: " + parent.name);

        // Iterate through all children
        foreach (Transform child in parent)
        {
            // Select or highlight each child
            Debug.Log("Selected child: " + child.name);

            // Recursively select grandchildren if needed
            SelectAllChildren(child);
        }
    }


    

    
}