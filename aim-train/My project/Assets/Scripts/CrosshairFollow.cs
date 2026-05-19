// Dit script laat de crosshair de muis volgen + verbergt de muis pointer.

using UnityEngine;

public class CrosshairFollow : MonoBehaviour
{
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;
    }

    void Update()
    {
        Vector3 mouse = Input.mousePosition;
        mouse.z = 10f;
        Vector3 world = Camera.main.ScreenToWorldPoint(mouse);
        transform.position = new Vector3(world.x, world.y, 0f);
    }
}