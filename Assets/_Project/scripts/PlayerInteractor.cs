using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    public float interactRange = 8f;
    public float targetGraceTime = 1.25f;

    private ProductItem target;
    private Collider targetCollider;
    private Vector3 localHitPoint;
    private float lastSeenTime;

    // Resolve aim after FirstPersonController has moved and rotated the camera.
    private void LateUpdate()
    {
        if (ShoppingManager.Instance == null || !ShoppingManager.Instance.CanShop)
        {
            ClearTarget();
            return;
        }

        bool pressed = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
        // A press belongs to the prompt shown on the previous rendered frame.
        if (pressed && target != null && !target.isCheckoutCounter)
        {
            if (StillVisible()) target.Interact();
            ClearTarget();
            return;
        }

        // Never finalize a trip from a stale counter prompt or a passing glance.
        bool counterPrompted = target != null && target.isCheckoutCounter;
        UpdateTarget();
        if (!pressed || target == null) return;
        if (target.isCheckoutCounter && !counterPrompted) return;
        target.Interact();
        ClearTarget();
    }

    private void UpdateTarget()
    {
        Vector3 origin = transform.position;
        if (Physics.Raycast(origin, transform.forward, out RaycastHit hit, interactRange))
        {
            var item = hit.collider.GetComponentInParent<ProductItem>();
            if (item != null && item.isActiveAndEnabled)
            {
                target = item;
                targetCollider = hit.collider;
                localHitPoint = targetCollider.transform.InverseTransformPoint(hit.point);
                lastSeenTime = Time.time;
                return;
            }
        }

        if (!StillVisible()) ClearTarget();
    }

    private bool StillVisible()
    {
        // Recheck the visible surface, even when the centre is behind a shelf.
        if (target != null && !target.isCheckoutCounter && target.isActiveAndEnabled && targetCollider != null &&
            targetCollider.enabled && targetCollider.gameObject.activeInHierarchy &&
            Time.time - lastSeenTime <= targetGraceTime)
        {
            Vector3 origin = transform.position;
            Vector3 direction = targetCollider.transform.TransformPoint(localHitPoint) - origin;
            if (Vector3.Angle(transform.forward, direction) <= 12f &&
                Physics.Raycast(origin, direction, out RaycastHit hit, interactRange) &&
                hit.collider.GetComponentInParent<ProductItem>() == target)
                return true;
        }
        return false;
    }

    private void OnDisable() => ClearTarget();

    private void ClearTarget()
    {
        target = null;
        targetCollider = null;
    }

    private void OnGUI()
    {
        if (ShoppingManager.Instance == null || !ShoppingManager.Instance.CanShop) return;
        float x = Screen.width * 0.5f;
        float y = Screen.height * 0.5f;
        Color previous = GUI.color;
        GUI.color = Color.black;
        GUI.DrawTexture(new Rect(x - 4, y - 4, 8, 8), Texture2D.whiteTexture);
        GUI.color = target == null ? Color.white : Color.green;
        GUI.DrawTexture(new Rect(x - 2, y - 2, 4, 4), Texture2D.whiteTexture);
        GUI.color = previous;
        if (Cursor.lockState != CursorLockMode.Locked)
            GUI.Box(new Rect(x - 120, y - 36, 240, 24), "Click to resume mouse look");
        if (target == null) return;
        string prompt = target.isCheckoutCounter ? "[E] Checkout" :
            $"[E] Add {target.productName} - ₹{target.price}";
        GUI.Box(new Rect(x - 120, y + 22, 240, 26), prompt);
    }
}
