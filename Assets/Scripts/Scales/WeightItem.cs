using UnityEngine;

public class WeightItem : MonoBehaviour
{
    public int trueWeight;
    public string itemType; // “ËÔ ("Cube", "Sphere", "Cylinder", "Capsule")

    [HideInInspector] public bool isHeld = false;
    [HideInInspector] public Transform originalParent;
    [HideInInspector] public Vector3 originalPosition;

    private void Start()
    {
        originalPosition = transform.position;
        originalParent = transform.parent;
    }
}