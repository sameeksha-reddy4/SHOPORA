# SHOPORA
## An Immersive Virtual Supermarket and Smart Shopping Experience

### 1. Goal and design

Can a player fill a basket close to a chosen budget and complete checkout before a deadline? SHOPORA turns that question into a first-person shopping task. A player chooses ₹1,000–₹3,000 and a duration, compares prices, adds and returns individual products, and receives an itemized bill.

We divided the problem into five steps. Build a walkable store, identify the product under the aiming marker, track each unit and its cost, give visual feedback through a trolley, and calculate a score when checkout or timeout ends the trip. The score measures use of an allowance. It does not measure savings or nutritional quality.

### 2. Software, packages and assets

Use [Unity Hub](https://unity.com/download) and [Unity 6000.6.4f1](https://unity.com/releases/editor/archive). The project records its exact editor revision in [ProjectVersion.txt](../ProjectSettings/ProjectVersion.txt).

| Dependency | Purpose |
| --- | --- |
| [Universal Render Pipeline 17.6.0](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.6/manual/index.html) | Store lighting and materials |
| [Input System 1.20.1](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.20/manual/index.html) | Keyboard and mouse controls |
| [Unity UI 2.6.0](https://docs.unity3d.com/Packages/com.unity.ugui@2.6/manual/index.html) | TextMeshPro support for signs and price labels |

The complete dependency list is in [manifest.json](../Packages/manifest.json) and [packages-lock.json](../Packages/packages-lock.json). The gameplay HUD uses Unity IMGUI. Store fixtures use Unity primitives and [project materials](../Assets/_Project/materials/). The products, waiting shopper and trolleys use shapes assembled in C# at runtime. Retain the supplied TextMeshPro resources and their license files.

### 3. Run the submitted project

1. Clone or download the repository. Extract the archive if necessary. The root must contain Assets, Packages and ProjectSettings together.
2. In Unity Hub choose Add → Add project from disk and select that root. Open with the recorded editor version. Allow package resolution and import to finish.
3. Open [SupermarketMain](../Assets/_Project/scenes/SupermarketMain.unity). Under File → Build Profiles check that it is the first enabled scene. Confirm that Active Input Handling uses the new Input System.
4. Press Play. Choose ₹1,000 and 180 seconds, then start. The eight template products in Edit Mode expand into 108 independent stock objects at runtime.

### 4. Recreate the scene from the project assets

Use the provided scripts, materials, packages and URP settings. To practice without overwriting the submission, work in a second copy of the repository. Create a fresh scene named SupermarketMain in that copy. Keep a directional light. Use the exact object names below because the runtime scripts look them up by name. All positions are world coordinates unless marked local. Use identity rotations and unit scales unless specified. For grouping, use empty parents at the origin.

#### 4.1 Floor, walls and shelves

Create a Plane for the floor and Cubes for the other objects. Retain the Mesh Collider on the plane and Box Colliders on the cubes. Assign Mat_Floor to the plane, Mat_Shelf to the shelves and Mat_Tan to checkout. Keep the colliders enabled and Is Trigger off.

| Object | Position (X, Y, Z) | Scale (X, Y, Z) |
| --- | --- | --- |
| SupermarketFloor | 0, 0.44, 0 | 4, 1, 4 |
| Wall_West and Wall_East | −20, 2, 0 and 20, 2, 0 | 0.5, 4, 40 |
| Wall_South and Wall_North | 0, 2, −2 and 0, 2, 20 | 40, 4, 0.5 |
| ProduceShelf_1 and ProduceShelf_2 | −12, 0.6, 8 and −7, 0.6, 8 | 2, 1.2, 6 |
| DairyShelf_1 and DairyShelf_2 | 0, 1, 8 and 5, 1, 8 | 2, 2, 6 |
| GroceryShelf_1 and GroceryShelf_2 | 0, 1, 0 and 5, 1, 0 | 2, 2, 6 |
| CheckoutCounter | −9.5, 0.99, 2 | 6, 1.1, 2 |

The shelf tops are at Y 1.2 for produce and Y 2 for dairy and groceries. SupermarketStock reads the renderer bounds and places the bases there. Its grocery rows shift away from the south wall. Each side carries three varieties with three units per variety. Six shelves × two sides × three varieties × three units gives **108 units and 36 varieties**.

#### 4.2 Player and interaction

Create an empty Player at (−4, 1.45, 0). Add a Character Controller with height 2 and radius 0.5. Parent one perspective Main Camera to Player with local position (0, 0.7, 0), local rotation zero, field of view 60 and tag MainCamera. Keep only one Audio Listener. Create an empty GameManager. It can remain at the origin.

Use Add Component for the first four rows before Play. The last three components are created by ShoppingManager. Adding them manually can duplicate the UI or trolley.

| Script | GameObject and timing | Configuration or responsibility |
| --- | --- | --- |
| [FirstPersonController](../Assets/_Project/scripts/player/FirstPersonController.cs) | Player, Edit Mode | Drag Main Camera into Camera Transform. Speed 6, sensitivity 0.15. |
| [PlayerInteractor](../Assets/_Project/scripts/PlayerInteractor.cs) | Main Camera, Edit Mode | Range 8, target grace 1.25 seconds. |
| [ShoppingManager](../Assets/_Project/scripts/ShoppingManager.cs) | GameManager, Edit Mode | One instance. Owns setup, countdown, cart and checkout. |
| [ProductItem](../Assets/_Project/scripts/ProductItem.cs) | CheckoutCounter and any template product, Edit Mode | Checkout flag on only for counter. Set counter price to 0. Generated units receive this component automatically. |
| [SupermarketStock](../Assets/_Project/scripts/SupermarketStock.cs) | GameManager, added in Awake | Generates both shelf faces, labels and pickup colliders. |
| [ShoppingUI](../Assets/_Project/scripts/ShoppingUI.cs) | GameManager, added in Awake | Draws trip setup, HUD, returns and receipt. |
| [TrolleyView](../Assets/_Project/scripts/TrolleyView.cs) | GameManager, added in Start | Builds the shopper by the counter and camera trolley. Animates parcels. |

For the exact Edit Mode appearance, copy the eight stock templates from the supplied scene into the corresponding departments with their names and components intact. They are Apple, BananaBunch, TomatoPack, MilkCarton, YogurtCup, CheeseBlock, RiceBag and CookingOil. Each needs a Renderer, Collider and ProductItem. If recreating the playable scene without templates, omit all eight. The generator uses the catalog defaults for missing originals. Avoid empty placeholders with these names. See the [full price list](../README.md#runtime-scene-setup).

#### 4.3 Signs and trolley

Create four root-level GameObject → 3D Object → Text - TextMeshPro signs. Import TMP Essential Resources if prompted. Match each GameObject name to its text. Center the text in a 5.6 × 1 rectangle at font size 6, unit scale. Set X and Z rotation to zero.

| Name | Position | Y rotation |
| --- | --- | --- |
| FRUITS & VEG | −9.5, 3.5, 8 | −53.13° |
| DAIRY | 2.5, 3.5, 8 | 53.13° |
| GROCERIES | 2.5, 3.5, 0 | 120.26° |
| CHECKOUT | −9.5, 2.65, 2 | −104.04° |

Save, enable the scene at build index 0 and press Play. Inspect both faces of every shelf. A successful purchase animates a colored parcel into the first-person trolley. It shows up to nine parcels. Tab lists the whole cart. Cosmetic colliders are disabled so the trolley cannot intercept the camera ray.

### 5. How one purchase works

After movement, PlayerInteractor casts a ray from the camera. The first visible collider supplies its parent ProductItem. A brief aim slip can retain a product within 12 degrees, provided the hit surface stays visible and within range. Checkout requires direct aim. E calls ProductItem.Interact. ShoppingManager rejects a purchase that would exceed the budget. On success it stores the specific object, updates the total and hides that unit. Returning it restores the same object to its original position.

The timer starts when the player confirms setup. It continues in the cart. Walking uses WASD, looking uses the mouse or arrows, Tab opens the cart and Backspace undoes the last addition. At checkout, aim at the counter body and press E while the prompt is visible. Empty checkout leaves shopping active.

### 6. Scoring and verification

An on-time checkout earns **100 × spending ÷ selected budget**. Timeout locks the basket and awards **50 × spending ÷ selected budget**. Spending the exact budget does not finish the trip. With ₹2,000 spent against ₹2,000, pressing E at checkout in time earns 100%. Reaching zero on the clock first earns 50%.

| Check | Expected and observed in automated Play Mode |
| --- | --- |
| Stock | 36 varieties, three units each, correct base heights and separate pickup colliders |
| Setup | Purchases blocked before start. ₹1,750 and 90 seconds accepted |
| Pickup and return | Simulated E bought milk for ₹80, created a parcel, then returning milk refunded ₹80 and reactivated the unit |
| Limit | Three olive oils at ₹450, cooking oil at ₹320 and milk at ₹80 reached ₹1,750. Another lime was rejected |
| Checkout | Empty checkout was blocked. Exact-budget checkout earned 100% and locked the basket |
| Timeout | Forced deadline expiry applied half credit |

The automated run checked logic and object creation. Use the [manual checklist](DEMO.md) for visual framing, mouse response, the live countdown and the full shopping route. The trolley uses simplified parcel models, and stock resets on a new trip. A future version could score a shopping list and savings alongside budget utilization.

