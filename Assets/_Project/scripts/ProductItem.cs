using UnityEngine;

public class ProductItem : MonoBehaviour
{
    public string productName = "Apple";
    public float price = 50f;
    public bool isCheckoutCounter = false;

    [System.NonSerialized] public Color packageColor = Color.white;

    public void Interact()
    {
        if (ShoppingManager.Instance == null)
        {
            Debug.LogError("ShoppingManager is missing in the scene!");
            return;
        }

        if (isCheckoutCounter)
        {
            ShoppingManager.Instance.Checkout();
            return;
        }

        ShoppingManager.Instance.TryAddItem(this);
    }
}
