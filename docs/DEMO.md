# SHOPORA demo and submission notes

## Two-minute, thirty-second walkthrough

| Time | On screen and narration |
| --- | --- |
| 0:00–0:15 | Start with ₹1,000 and 180 seconds. “Can I buy seven products and stay within ₹1,000? My eight-item list costs ₹1,035.” Show the empty cart and budget. |
| 0:15–0:35 | Walk with WASD and look around with the mouse. Show the aisle signs, then turn right toward Groceries. Aim at Rice Bag until the E prompt appears. |
| 0:35–0:55 | Press E for Rice Bag and Cooking Oil. “Each pickup leaves the shelf and updates my cart. I’ve spent ₹570 and have ₹430 left.” |
| 0:55–1:20 | Walk toward Dairy. Pick up Yogurt Cup, Cheese Block and Milk Carton. Show the trolley arc. Use Backspace to return the milk and pick it up again. “Five items cost ₹875. I have ₹125 left.” |
| 1:20–1:45 | Cross to Produce. Take Apple and Tomato Pack, leaving the bananas. “Seven products cost ₹995.” Try Banana Bunch. Show the ₹35 shortfall and unchanged count. |
| 1:45–2:15 | Walk to Checkout, aim at the counter and press E. Hold on the receipt. “₹995 divided by ₹1,000 times 100 gives 99.5%. This score measures how much of the budget I used.” |
| 2:15–2:30 | Show the locked bill. “Leaving one ₹40 item behind kept me under budget with ₹5 remaining.” |

## Play Mode checklist

- [ ] Open SupermarketMain and select ₹1,000 and 180 seconds. Confirm zero compile errors, ₹1,000 remaining and zero items.
- [ ] Try E at the empty checkout. No bill should appear. Click back into Game after Esc and confirm mouse look resumes.
- [ ] Walk and turn. Inspect signs from the central aisle. Check the products from the side for gaps or clipping.
- [ ] In a separate run buy Banana Bunch alone. Expect ₹40 spent and ₹960 remaining. Restart.
- [ ] Follow the route above. Verify the running total after each E press against ₹250, ₹570, ₹615, ₹795, ₹875, ₹930 and ₹995.
- [ ] Slightly shift aim after targeting milk and cheese. Confirm one purchase each. Aim through a shelf or move beyond eight units and confirm no pickup.
- [ ] At ₹995 try bananas. Confirm seven items, ₹5 remaining and bananas still visible.
- [ ] Check the seven receipt lines, 99.5% score and locked cart. Restart to reset.
- [ ] For an exact-limit test, buy two Rice Bags (₹500), one Cooking Oil (₹320) and one Cheese Block (₹180). Expect ₹1,000, ₹0 left and 100%.

## Additional Play Mode checks

- [ ] Inspect both sides of each shelf. Confirm three copies of each product, plus the waiting shopper and trolley near checkout.
- [ ] Choose ₹2,000 and 90 seconds. Buy milk. Verify the pickup arc, ₹80 spent and ₹1,920 left.
- [ ] Tab → Return restores the carton and refunds ₹80. Repeat with Backspace. Time continues in the cart.
- [ ] Buy one Rice Bag. Check out for 12.5% or let time expire for half credit. Both should lock purchases.
- [ ] Click New trip and check that all units return. Try both budget limits and every timer preset.

## Report outline

1. **Problem and objective** — Explain the ₹1,035 basket and the decision imposed by the ₹1,000 cap.
2. **Design** — Include an aisle map, input table and the shopping-to-checkout flow.
3. **Implementation** — Trace one E press from PlayerInteractor to ProductItem and ShoppingManager. Explain ray visibility, cart state and score.
4. **Testing** — Record expected and observed totals, screenshots of the rejection and receipt, plus Unity version and hardware.
5. **Evaluation** — Discuss why budget use rewards spending. Cover limited stock, session-only state and possible returns or shopping-list goals.
6. **Credits** — List actual team contributions, assets, licenses and references.

## Team presentation

| Slide | Lead | Evidence |
| --- | --- | --- |
| 1. Shopping challenge | Presenter | ₹1,035 versus ₹1,000 |
| 2. Store design | Scene lead | Annotated aisle screenshot |
| 3. Interaction | Gameplay lead | Camera → collider → product → cart |
| 4. Budget rules | Logic lead | ₹995 accepted, ₹1,035 rejected |
| 5. Live demo | Demonstrator | Pickup, warning and receipt |
| 6. Results | Team | Test outcomes, limitations and next steps |


