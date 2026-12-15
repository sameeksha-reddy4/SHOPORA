# SHOPORA

**An Immersive Virtual Supermarket and Smart Shopping Experience**

Shop in first person across six displays with 36 varieties and three units each. Set your spending limit, choose a duration and get to checkout before the clock runs out.

**Team** — Sameeksha Reddy, Rithika Reddy, Abhijeeth Reddy, Hari Reddy and Samiksha

## Run the project

1. Run `git clone https://github.com/sameeksha-reddy4/SHOPORA.git` or use **Code → Download ZIP** and extract it. In Unity Hub, add the folder containing `Assets`, `Packages` and `ProjectSettings`.
2. Open it with **Unity 6000.6.4f1**. Allow Package Manager to restore dependencies, including Universal Render Pipeline 17.6.0 and Input System 1.20.1.
3. Open [SupermarketMain](Assets/_Project/scenes/SupermarketMain.unity), press **Play** and click the Game view. Use a 16:9 view at 1280 × 720 or larger for the demo.
4. For a desktop build, install the matching build support module in Hub. In **File → Build Profiles → Scene List**, confirm SupermarketMain is enabled at index 0, including any profile override. Select the desktop target and choose **Build And Run**.

| Input | Action |
| --- | --- |
| W A S D | Walk |
| Mouse or arrow keys | Look around |
| E | Buy the prompted product or finalize the bill at checkout |
| Esc / left click | Esc toggles mouse capture. Click inside Game to resume looking |
| Tab | Open the cart or resume shopping. The timer keeps running |
| Backspace | Return the most recent item |
| Return button | Refund the selected item to its exact shelf position |

## Your trip

Pick ₹1,000–₹3,000 with the slider and ₹1 buttons. Choose 60, 90, 120, 180 or 300 seconds. The clock starts when you click **Start shopping**. Aim at an item until the marker turns green and press E. You can spend the exact budget. Any excess leaves the cart and shelf unchanged.

At the counter, keep aiming until the E prompt appears and check out with at least one item. Score equals **100 × spent / chosen budget**. If time expires, your basket locks for half credit. For example, ₹1,200 spent on a ₹2,000 trip earns 60% at checkout or 30% on timeout. Scroll through the receipt and click **New trip** to restock.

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

See the [timed demo, verification checklist, report and presentation outlines](docs/DEMO.md).


[Project report and reproduction guide](docs/REPORT.md) · [Explainer plan](docs/EXPLAINER.md)

