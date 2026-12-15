# SHOPORA explainer video

## Explainer recording plan

Suggested length is about 8 minutes. This is a production recommendation. The instructor specifies that the demo comes last.

| Time | Capture | Suggested narration |
| --- | --- | --- |
| 0:00–0:30 | Title and objective | “SHOPORA asks whether a shopper can use a budget effectively and still reach checkout on time. We built the store, interaction, cart, visual feedback and scoring as separate parts.” |
| 0:30–1:15 | Repository root, Unity Hub version and Packages | “Open the project root in Unity 6000.6.4f1. Keep the package manifests and meta files. URP renders the store, the Input System reads the controls and TextMeshPro labels the aisles.” |
| 1:15–2:10 | Scene hierarchy and one shelf Inspector | “Create the floor, walls and checkout using the measurements in the report. Produce shelves are 1.2 units tall. The other shelves are two units tall. The script reads their upper bounds.” Show all six names and the root-level signs. |
| 2:10–3:00 | Player, Main Camera and counter | “Attach FirstPersonController to Player and assign its child camera. Add PlayerInteractor to Main Camera. Set ProductItem on CheckoutCounter and enable the checkout flag only here.” Show both colliders. |
| 3:00–4:00 | GameManager, scripts and runtime hierarchy | “ShoppingManager adds the stock generator, UI and trolley automatically. Every shelf has six varieties. Each variety has three units. One collider per unit makes the copies independently selectable.” |
| 4:00–4:50 | PlayerInteractor, ProductItem, ShoppingManager | “E rechecks the target. We validate cost before hiding the product. The cart retains the object reference, so a return can restore the exact unit.” Show TryAddItem and RemoveAt. |
| 4:50–5:30 | Countdown and score code | “The timer keeps running in the cart. Spending ₹2,000 of ₹2,000 gives 100% if we check out in time and 50% if we let the timer expire.” |
| 5:30–8:00 | Full-screen live game | Follow the [2½-minute route](DEMO.md). Start at ₹1,000 and 180 seconds. Show the trolley, return milk and pick it up again. At ₹995 attempt bananas, then check out. End the video with the seven-item bill and 99.5% score visible. |
