using UnityEngine;
using UnityEngine.UI;


public class Crosshair : MonoBehaviour
{
    [SerializeField] GrappleHook grappleHook;                       
    [SerializeField] Image crosshairImage;                          
    [SerializeField] Color canHookColor = Color.green;              
    [SerializeField] Color cantHookColor = new Color(1f, 1f, 1f, 0.5f);  

    Transform cam;

    void Awake()
    {
        cam = Camera.main.transform;
        if (crosshairImage == null) crosshairImage = GetComponent<Image>();
    }

    void Update()
    {
        // So i raycast out and if within the maxDistance it turn green
        bool canHook = Physics.Raycast(cam.position, cam.forward, grappleHook.MaxGrappleDistance,
                                       grappleHook.GrappleMask, QueryTriggerInteraction.Ignore);

        crosshairImage.color = canHook ? canHookColor : cantHookColor;
    }
}
