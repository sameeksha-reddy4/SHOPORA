# SHOPORA

**An Immersive Virtual Supermarket and Smart Shopping Experience**

Shop for 36 products across produce, dairy and groceries in this first-person Unity game. Choose a budget of ₹1,000–₹3,000, fill your trolley and check out before time runs out.

## Run in Unity

1. Select **Code → Download ZIP** on GitHub and extract the ZIP.
2. In Unity Hub, select **Add project from disk**. Choose the folder containing `Assets`, `Packages` and `ProjectSettings`.
3. Open it with **Unity 6000.6.4f1** and wait for the packages to finish loading.
4. Open `Assets/_Project/scenes/SupermarketMain.unity` and press **Play**. Choose a budget and timer, then click **Start shopping**.

The full stock and trolley appear in Play Mode. No extra scene setup is needed.

## Controls

| Input | Action |
| --- | --- |
| WASD | Walk |
| Mouse or arrow keys | Look around |
| E | Pick up the highlighted product or check out at the counter |
| Tab | Open or close the cart. Click **Return** to refund an item |
| Backspace | Return the last item |
| Esc / left click | Release the mouse / resume looking |

## How to score

Your score is the percentage of your budget spent. Purchases over budget are blocked. The timer keeps running while the cart is open.

**Press E at the checkout counter before time runs out**, even if you’ve spent your entire budget. Spending ₹2,000 out of ₹2,000 earns 100% at checkout or 50% if the timer expires first. Click **New trip** to play again.

[Project report and recreation guide](docs/REPORT.md) · [Demo and test checklist](docs/DEMO.md) · [Explainer outline](docs/EXPLAINER.md)

**Team** — Sameeksha Reddy Se24ucse030, Rithika Reddy Se24ucse006, Abhijeeth Reddy Se24ucse037, Hari Reddy Se24ucse008 and Samiksha Se24ucse019.

<details>
<summary>Technical details, product prices and desktop build instructions</summary>

## Setup and desktop build

The project uses Universal Render Pipeline 17.6.0 and Input System 1.20.1. Unity restores both from the included package files. Timer options are 60, 90, 120, 180 and 300 seconds.

To build a desktop app, install the target platform’s build support in Unity Hub. In **File → Build Profiles → Scene List**, make sure SupermarketMain is enabled at index 0. Select the desktop target and choose **Build And Run**.

## Project map

| Location | Responsibility |
| --- | --- |
| [SupermarketMain](Assets/_Project/scenes/SupermarketMain.unity) | Player, camera, GameManager, stock, shelves, signs and counter |
| [FirstPersonController](Assets/_Project/scripts/player/FirstPersonController.cs) | CharacterController movement, gravity, cursor and camera rotation |
| [PlayerInteractor](Assets/_Project/scripts/PlayerInteractor.cs) | Camera ray, E input, target validation and prompt |
| [ProductItem](Assets/_Project/scripts/ProductItem.cs) | Per-object name, price and checkout flag. Hides stock only after a successful purchase |
| [ShoppingManager](Assets/_Project/scripts/ShoppingManager.cs) | Component on GameManager that owns the session cart, budget, HUD, score and bill |
| [Materials](Assets/_Project/materials/) | URP materials shared by store geometry and products |

The camera checks the first collider along an eight-unit ray after player movement. A small aim slip can retain the last hit for up to 1.25 seconds within 12°. E rechecks the visible surface of the prompted item. Blocking geometry and out-of-range targets fail that check.

## Runtime scene setup

GameManager creates the following components when SupermarketMain starts. No manual prefab assignment is required. The eight original templates remain in Edit Mode. Walk around the shelves in Play Mode to see all 108 units.

- [SupermarketStock](Assets/_Project/scripts/SupermarketStock.cs) creates three units per variety with one active pickup collider each. Template prices override catalog defaults.
- [ShoppingUI](Assets/_Project/scripts/ShoppingUI.cs) draws setup, HUD, scrollable cart and receipt.
- [TrolleyView](Assets/_Project/scripts/TrolleyView.cs) creates a shopper with a trolley by checkout and first-person hands on a trolley. The last nine items appear as colored parcels. Tab shows the entire cart.

| Shelf | West face | East face |
| --- | --- | --- |
| ProduceShelf_1 | Apple ₹55, Banana Bunch ₹40, Tomato Pack ₹65 | Pear ₹48, Peach ₹70, Plum ₹52 |
| ProduceShelf_2 | Orange ₹35, Green Apple ₹60, Lemon ₹25 | Lime ₹20, Grapefruit ₹75, Kiwi ₹65 |
| DairyShelf_1 | Yogurt Cup ₹45, Cheese Block ₹180, Milk Carton ₹80 | Greek Yogurt ₹85, Paneer ₹140, Oat Milk ₹155 |
| DairyShelf_2 | Butter ₹90, Strawberry Curd ₹50, Chocolate Milk ₹75 | Tofu ₹100, Mango Curd ₹58, Buttermilk ₹38 |
| GroceryShelf_1 | Rice Bag ₹250, Cooking Oil ₹320, Oats ₹120 | Wheat Flour ₹210, Olive Oil ₹450, Muesli ₹195 |
| GroceryShelf_2 | Pasta ₹95, Corn Flakes ₹150, Baked Beans ₹85 | Red Lentils ₹115, Tea ₹160, Sweet Corn ₹92 |

### Signs and counter

The four root-level 3D TextMeshPro signs use centered alignment, font size 6, unit scale and a 5.6 × 1 rectangle. Their readable faces point toward the aisle near (−3.5, 3.5) in X/Z. Adjust text size with **Font Size**, then adjust the rectangle if needed.

| Sign | World position | Y rotation |
| --- | --- | ---: |
| FRUITS & VEG | −9.5, 3.5, 8 | −53.13° |
| DAIRY | 2.5, 3.5, 8 | 53.13° |
| GROCERIES | 2.5, 3.5, 0 | 120.26° |
| CHECKOUT | −9.5, 2.65, 2 | −104.04° |

CheckoutCounter sits at (−9.5, 0.99, 2) with a Box Collider, Mat_Tan and **Is Checkout Counter** enabled. Aim at the counter body below its sign. The six shelves use Mat_Shelf and the floor uses Mat_Floor.

</details>
