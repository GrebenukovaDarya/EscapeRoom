using UnityEngine;

public class PuzzleShape : MonoBehaviour
{
    public int shapeType; // 1, 2, 3, 4, 5
    [HideInInspector] public bool isHeld = false;
    [HideInInspector] public bool isPlaced = false;
    [HideInInspector] public Vector3 originalPosition;
    [HideInInspector] public Transform originalParent; 

    private Rigidbody rb;

    private void Start()
    {
        originalPosition = transform.position;
        originalParent = transform.parent; 

        rb = GetComponent<Rigidbody>();
    }

    public void SetPhysics(bool active)
    {
        if (rb != null) rb.isKinematic = !active;
    }
}