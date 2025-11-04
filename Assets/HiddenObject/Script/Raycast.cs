using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Raycast : MonoBehaviour
{

    public Camera cameraRay;
    
    public LayerMask layerMask;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        { 
            RaycastHit2D hit = Hit();
            if (hit.collider != null)
            {
                if (hit.collider.TryGetComponent(out HiddenObject obj))
                {
                    obj.OnHit();
                }
            }
        }
    }

    public RaycastHit2D Hit()
    {
        // mengambil posisi mouse dari cursor.
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        
        // menembakkan raycast untuk pengecekan object
        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero, float.MaxValue,layerMask);

        return hit;
    }
}
