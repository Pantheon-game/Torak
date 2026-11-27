using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] Camera cam;
    [SerializeField] LayerMask hitMask = ~0;   // which layers the ray can hit
    [SerializeField] float max_distance = 2000f;

    public RaycastHit CurrentHit { get; private set; }
    public bool HasHit { get; private set; }

    void Start()
    {
        if (cam == null) cam = Camera.main;
    }

    void Update()
    {
        if (Mouse.current == null || cam == null) return;

        Ray cam_ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        RaycastHit cur_hit;
        HasHit = Physics.Raycast(cam_ray, out cur_hit, max_distance, hitMask);
        CurrentHit = cur_hit;
    }
}
