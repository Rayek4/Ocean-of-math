using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragController : MonoBehaviour
{
    
    private bool isDragActive = false;

    private Vector2 screenPosition;

    private Vector3 worldPosition;

    private Dragable lastDragged;

    public LayerMask snapPointLayerMask;  

    public Transform startPoint;

    public float snapDistance;

    

    private void Awake()
    {
        DragController[] controllers = FindObjectsOfType<DragController>(); //To check if there is one drag controller in the scene
        if(controllers.Length > 1)
        {
            Destroy(gameObject);
        } 
    }


    void Update()
    {
        if( isDragActive && (Input.GetMouseButtonUp(0) || (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Ended)))
        {
            RaycastHit2D Hit = Physics2D.Raycast(lastDragged.transform.position, Vector2.zero, snapDistance, snapPointLayerMask);
            if(Hit.collider != null)
            {
                Debug.Log("yes");
                Transform snapPoint = Hit.transform.Find("SnapPoint").transform;
                lastDragged.transform.position = new Vector2(snapPoint.position.x, snapPoint.position.y);
                Drop();
                
            }
            else
            {
                Debug.Log("no");
                lastDragged.transform.position = new Vector2(startPoint.position.x, startPoint.position.y);
                Drop();
            }
            return;
            
        }    

        

        if(Input.GetMouseButton(0))
        {
            Vector3 mousePos=Input.mousePosition;
            screenPosition=new Vector2(mousePos.x, mousePos.y);   
        }
        else if(Input.touchCount > 0)
        {
            screenPosition=Input.GetTouch(0).position;   
        }
        else
        {
            return;
        }

        worldPosition = Camera.main.ScreenToWorldPoint(screenPosition); 
        
        if(isDragActive)
        {
            Drag();
        }
        else
        {
            RaycastHit2D hit = Physics2D.Raycast(worldPosition, Vector2.zero);
            if(hit.collider != null)
            {
                Dragable dragable = hit.transform.gameObject.GetComponent<Dragable>();
                if(dragable != null)
                {
                    lastDragged= dragable;
                    InitDrag();
                }    
            }    
        }
    }

    void InitDrag()
    {
        isDragActive = true;
    }

    void Drag()
    {
        lastDragged.transform.position = new Vector2(worldPosition.x, worldPosition.y);
    }

    void Drop()
    {
        isDragActive = false; 
    }
}
