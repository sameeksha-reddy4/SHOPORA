using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ShoppingManager : MonoBehaviour
{
    public static ShoppingManager Instance;
    public float maxBudget = 1000;
    public float currentTotal { get; private set; }
    public readonly List<ProductItem> cartItems = new List<ProductItem>();
    public bool Started { get; private set; }
    public bool CheckedOut { get; private set; }
    public bool Expired { get; private set; }
    public bool CartOpen { get; private set; }
    public bool CanShop => Started && !CheckedOut && !CartOpen && SecondsLeft > 0;
    public float Score => maxBudget <= 0 ? 0 : (Expired ? 50f : 100f) * Mathf.Clamp01(currentTotal / maxBudget);
    public float SecondsLeft => Started ? Mathf.Max(0, CheckedOut ? finishTime : deadline - Time.unscaledTime) : 0;
    public string Notice => Time.unscaledTime < noticeUntil ? notice : "";
    private float deadline, finishTime, noticeUntil;
    private string notice;
    private FirstPersonController player;
    private TrolleyView trolley;

    void Awake()
    {
        Instance = this;
        if (!GetComponent<SupermarketStock>()) gameObject.AddComponent<SupermarketStock>();
        gameObject.AddComponent<ShoppingUI>();
    }

    void Start()
    {
        player = FindAnyObjectByType<FirstPersonController>();
        trolley = gameObject.AddComponent<TrolleyView>();
        EnableLook(false);
    }

    void EnableLook(bool value)
    {
        if (player) player.enabled = value;
        Cursor.lockState = value ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !value;
    }

    public void Begin(int budget, int seconds)
    {
        if (Started) return;
        maxBudget = Mathf.Clamp(budget, 1000, 3000);
        deadline = Time.unscaledTime + Mathf.Clamp(seconds, 30, 900);
        Started = true;
        EnableLook(true);
    }

    void Update()
    {
        if (!Started || CheckedOut) return;
        if (SecondsLeft <= 0) { Finish(true); return; }
        var k = Keyboard.current;
        if (k == null) return;
        if (k.tabKey.wasPressedThisFrame) ToggleCart();
        if (k.backspaceKey.wasPressedThisFrame && cartItems.Count > 0) RemoveAt(cartItems.Count - 1);
    }

    public void ToggleCart()
    {
        if (!Started || CheckedOut) return;
        CartOpen = !CartOpen;
        EnableLook(!CartOpen);
    }

    void Notify(string message)
    {
        notice = message;
        noticeUntil = Time.unscaledTime + 2.3f;
    }

    public bool TryAddItem(ProductItem item)
    {
        if (!CanShop || !item || !item.isActiveAndEnabled || item.isCheckoutCounter || item.price <= 0) return false;
        if (currentTotal + item.price > maxBudget)
        {
            Notify($"Over budget by ₹{currentTotal + item.price - maxBudget:0}. Try removing an item.");
            return false;
        }
        cartItems.Add(item);
        currentTotal += item.price;
        item.gameObject.SetActive(false);
        Notify($"Added {item.productName}   +₹{item.price}");
        if (trolley) trolley.Refresh(cartItems, true);
        return true;
    }

    public void RemoveAt(int index)
    {
        if (!Started || CheckedOut || SecondsLeft <= 0 || index < 0 || index >= cartItems.Count) return;
        var item = cartItems[index];
        cartItems.RemoveAt(index);
        currentTotal -= item.price;
        item.gameObject.SetActive(true);
        Notify($"Returned {item.productName}   −₹{item.price}");
        if (trolley) trolley.Refresh(cartItems, false);
    }

    public void Checkout()
    {
        if (!CanShop) return;
        if (cartItems.Count == 0) { Notify("Pick up a product before checkout."); return; }
        Finish(false);
    }

    void Finish(bool expired)
    {
        Expired = expired;
        finishTime = Mathf.Max(0, deadline - Time.unscaledTime);
        CheckedOut = true;
        CartOpen = false;
        EnableLook(false);
        Debug.Log($"SHOPORA | {(expired ? "Time up" : "Checkout")} | ₹{currentTotal} / ₹{maxBudget} | Score {Score:0.#}%");
        foreach (var item in cartItems) Debug.Log($"{item.productName}   ₹{item.price}");
    }

    public void Restart() => SceneManager.LoadScene(gameObject.scene.name);
    void OnDestroy() { if (Instance == this) Instance = null; }
}
