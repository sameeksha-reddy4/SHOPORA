# SHOPORA

### An Immersive Virtual Supermarket and Smart Shopping Experience

SHOPORA is a 3D first-person supermarket simulation developed using Unity and C# as part of our academic project at Mahindra University.

We developed this project to simulate a real-life shopping experience where users can explore a supermarket, select products, manage their expenses and complete checkout within a chosen budget and time limit.

## Project Features

- First-person movement and camera controls
- 36 different products with 108 individual stock items
- Three shopping sections – Fruits & Vegetables, Dairy and Groceries
- Adjustable shopping budget from ₹1,000 to ₹3,000
- Selectable countdown timer
- Interactive product selection
- Shopping trolley with animated product collection
- Add and remove products from the cart
- Real-time budget and expenditure tracking
- Automatic prevention of over-budget purchases
- Checkout counter with an itemized bill and final score

## Software and Tools Used

| Software / Technology | Purpose |
|---|---|
| Unity 6.6 (6000.6.4f1) | Game development |
| C# | Gameplay programming |
| Universal Render Pipeline (URP) | 3D rendering and materials |
| Unity Input System | Keyboard and mouse controls |
| TextMeshPro | Section names and product labels |
| GitHub | Version control and project sharing |

## How to Download and Run the Project

### Step 1 – Install Unity

1. Download and install [Unity Hub](https://unity.com/download).
2. Open Unity Hub and sign in.
3. Go to the **Installs** section.
4. Install Unity Editor version **6000.6.4f1**.

If this version is unavailable in Unity Hub, download it from the [Unity Download Archive](https://unity.com/releases/editor/archive).

### Step 2 – Download the Project

1. Open the [SHOPORA GitHub Repository](https://github.com/sameeksha-reddy4/SHOPORA).
2. Click the green **Code** button.
3. Select **Download ZIP**.
4. Extract the downloaded ZIP file.
5. Open the extracted folder and locate the directory containing the following folders:

   - Assets
   - Packages
   - ProjectSettings

### Step 3 – Open the Project in Unity

1. Open Unity Hub.
2. Go to **Projects**.
3. Click **Add → Add project from disk**.
4. Select the extracted project folder containing Assets, Packages and ProjectSettings.
5. Open the project using Unity Editor 6000.6.4f1.
6. Wait for Unity to import all assets and install the required packages.

The first import may take a few minutes. An internet connection is recommended for downloading the required packages.

### Step 4 – Open the Main Scene

In the Unity Project window, navigate to:

    Assets → _Project → scenes → SupermarketMain.unity

Double-click **SupermarketMain.unity**.

All required scripts, GameObjects and materials are already configured in the project.

### Step 5 – Run the Game

1. Click the **Play** button at the top of the Unity Editor.
2. Open the Game tab.
3. Select your preferred shopping budget.
4. Select a time limit.
5. Click **Start shopping**.

The supermarket is now ready to explore.

**Note:** Only a few products may appear in the Scene view before entering Play Mode. The remaining products, shopping trolley and character are generated automatically when the game starts.

## Game Controls

| Key | Action |
|---|---|
| W, A, S, D | Move around the supermarket |
| Mouse | Look around |
| Arrow Keys | Alternative camera controls |
| E | Add a product to the cart |
| Tab | Open or close the shopping cart |
| Backspace | Remove the last added product |
| Return Button | Remove a selected product from the cart |
| E at Checkout Counter | Complete checkout |
| Esc | Toggle mouse cursor lock |

## How to Play

1. Choose a budget between ₹1,000 and ₹3,000.
2. Select a timer duration of 60, 90, 120, 180 or 300 seconds.
3. Explore the different sections of the supermarket.
4. Aim at a product and press **E** to add it to the cart.
5. Monitor the remaining budget and time displayed on the screen.
6. Press **Tab** to review the cart and return unwanted products.
7. Reach the checkout counter before the timer ends.
8. Aim at the counter and press **E** to generate the final bill.
9. View the score and select **New trip** to play again.

## Budget and Scoring System

The player cannot purchase products that exceed the selected budget. Returning a product restores its price to the available balance.

The final score is calculated based on the percentage of the selected budget used.

**Score = (Total Amount Spent / Selected Budget) × 100**

For example:

| Description | Amount |
|---|---|
| Selected Budget | ₹1,000 |
| Total Amount Spent | ₹995 |
| Remaining Budget | ₹5 |
| Final Score | 99.5% |

If the timer runs out before checkout, the player receives half of the calculated score.

Spending the entire budget does not automatically complete the game. The player must reach the checkout counter and press E before the timer expires to receive full credit.

## Project Structure

    SHOPORA/
    ├── Assets/
    │   └── _Project/
    │       ├── scenes/
    │       │   └── SupermarketMain.unity
    │       ├── scripts/
    │       └── materials/
    ├── Packages/
    ├── ProjectSettings/
    ├── .gitignore
    └── README.md

## Main Scripts

All gameplay scripts are available in the [scripts folder](Assets/_Project/scripts/).

| Script | Attached To | Function |
|---|---|---|
| FirstPersonController.cs | Player | Controls player movement and camera rotation |
| PlayerInteractor.cs | Main Camera | Detects products and checkout interactions using raycasting |
| ProductItem.cs | Products and CheckoutCounter | Stores product details and handles interactions |
| ShoppingManager.cs | GameManager | Manages the budget, cart, timer, billing and score |
| SupermarketStock.cs | GameManager (Runtime) | Generates and arranges products on shelves |
| ShoppingUI.cs | GameManager (Runtime) | Displays the setup screen, shopping cart, timer and final bill |
| TrolleyView.cs | GameManager (Runtime) | Creates the shopper, trolley and product collection animations |

The runtime components are added automatically by ShoppingManager. No manual script attachment is required when opening the downloaded project.

## Packages and Assets

The following Unity packages were used during development:

- [Universal Render Pipeline – 17.6.0](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.6/manual/index.html)
- [Unity Input System – 1.20.1](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.20/manual/index.html)
- [Unity UI and TextMeshPro – 2.6.0](https://docs.unity3d.com/Packages/com.unity.ugui@2.6/manual/index.html)

The required package dependencies are included in the [manifest.json](Packages/manifest.json) file.

We created the supermarket environment using Unity's built-in 3D objects, materials and C# scripts.

## Testing the Project

The following steps can be used to verify the main features of the game.

| Test | Expected Result |
|---|---|
| Start with a budget of ₹1,000 | Available balance displays ₹1,000 |
| Purchase a Milk Carton for ₹80 | Remaining balance becomes ₹920 |
| Remove the Milk Carton | Balance returns to ₹1,000 |
| Attempt to exceed the budget | The purchase is rejected |
| Add multiple products | Cart and total amount update correctly |
| Complete checkout before time runs out | Final bill and calculated score are displayed |
| Allow the timer to expire | Half of the calculated score is awarded |
| Select New trip | A new shopping session begins |

## Troubleshooting

**Products are missing from the shelves**

Enter Play Mode. The complete product catalogue is generated when the game starts.

**Keyboard or mouse controls are not responding**

Click inside the Game window. If the issue continues, check:

    Edit → Project Settings → Player → Other Settings → Configuration
    → Active Input Handling → Input System Package (New)

Restart Unity if prompted.

**The wrong scene opens**

Manually open `Assets/_Project/scenes/SupermarketMain.unity`.

**Unity is taking time to open the project**

Allow Unity to complete the initial asset import and package installation. Folders such as Library and Temp are automatically generated by Unity and are excluded from this repository.

## Team Members

- Sameeksha Reddy
- Rithika Reddy
- Abhijeeth Reddy
- Hari Reddy
- Samiksha

**Mahindra University**  
Department of Computer Science and Engineering

## Conclusion

Through SHOPORA, we learned how to create a 3D environment, implement first-person controls, use raycasting for object interaction and manage gameplay using C# scripts.

One of the main challenges we faced was making sure that products could be selected correctly and that the shopping cart, budget and timer worked together. Developing this project helped us understand how different components in Unity can be combined to create a complete interactive application.
