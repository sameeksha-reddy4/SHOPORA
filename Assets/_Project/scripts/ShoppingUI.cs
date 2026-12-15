using UnityEngine;

public class ShoppingUI : MonoBehaviour
{
    ShoppingManager shop;
    int budget = 1000, seconds = 180;
    Vector2 scroll;
    GUIStyle heading, line, small, action;
    static readonly Color Ink = new Color(.035f,.105f,.145f,.97f);
    static readonly Color Mint = new Color(.29f,.93f,.73f);
    static readonly int[] Times = {60,90,120,180,300};
    void Awake() => shop = GetComponent<ShoppingManager>();

    static void Fill(Rect rect, Color color)
    {
        var old = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = old;
    }
    void Styles()
    {
        line = new GUIStyle(GUI.skin.label) {fontSize=16, alignment=TextAnchor.MiddleLeft};
        line.normal.textColor = Color.white;
        heading = new GUIStyle(line) {fontSize=25,fontStyle=FontStyle.Bold};
        small = new GUIStyle(line) {fontSize=13};
        action = new GUIStyle(GUI.skin.button) {fontSize=15,fontStyle=FontStyle.Bold};
    }
    bool Button(Rect r,string text,bool active=false)
    {
        var old = GUI.backgroundColor;
        GUI.backgroundColor = active ? Mint : Color.white;
        bool clicked = GUI.Button(r,text,action);
        GUI.backgroundColor = old;
        return clicked;
    }
    void OnGUI()
    {
        if (line == null) Styles();
        var previous = GUI.matrix;
        float scale = Mathf.Min(1.4f, Screen.width/800f, Screen.height/490f);
        float w = Screen.width/scale, h = Screen.height/scale;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale,scale,1));
        int remaining = Mathf.CeilToInt(shop.SecondsLeft);
        string clock = $"{remaining/60:00}:{remaining%60:00}";
        if (shop.Started && !shop.CheckedOut && !shop.CartOpen)
        {
            Fill(new Rect(14,14,290,76),Ink);
            GUI.Label(new Rect(26,19,265,28),$"₹{shop.currentTotal} / ₹{shop.maxBudget}    •    {shop.cartItems.Count} items",line);
            GUI.Label(new Rect(26,46,270,26),$"₹{shop.maxBudget-shop.currentTotal} left     Tab   View cart",small);
            Fill(new Rect(26,78,264 * shop.currentTotal/shop.maxBudget,4),Mint);
            Fill(new Rect(w-126,14,112,48),remaining<=15 ? new Color(.76f,.21f,.14f) : Ink);
            GUI.Label(new Rect(w-105,17,100,40),clock,heading);
            if (!string.IsNullOrEmpty(shop.Notice))
            {
                Fill(new Rect(14,96,340,33),Ink);
                GUI.Label(new Rect(26,98,320,28),shop.Notice,small);
            }
            GUI.matrix = previous;
            return;
        }
        Fill(new Rect(0,0,w,h),new Color(0,0,0,.33f));
        GUI.BeginGroup(new Rect((w-540)/2,(h-454)/2,540,454));
        Fill(new Rect(0,0,540,454),Ink);
        Fill(new Rect(0,0,540,5),Mint);
        if (!shop.Started) Setup();
        else Basket(clock);
        GUI.EndGroup();
        GUI.matrix = previous;
    }

    void Setup()
    {
        GUI.Label(new Rect(28,16,490,40),"SHOPORA    /    Plan your trip",heading);
        GUI.Label(new Rect(28,60,490,24),"Use your budget and reach checkout before time runs out.",small);
        GUI.Label(new Rect(28,98,490,27),$"Budget     ₹{budget}",line);
        budget = Mathf.RoundToInt(GUI.HorizontalSlider(new Rect(30,136,480,22),budget,1000,3000));
        if(Button(new Rect(28,157,100,30),"− ₹1")) budget=Mathf.Max(1000,budget-1);
        if(Button(new Rect(136,157,100,30),"+ ₹1")) budget=Mathf.Min(3000,budget+1);
        if(Button(new Rect(280,157,110,30),"₹2,000")) budget=2000;
        if(Button(new Rect(398,157,114,30),"₹3,000")) budget=3000;
        GUI.Label(new Rect(28,208,480,28),"Trip duration",line);
        for(int i=0;i<Times.Length;i++)
            if(Button(new Rect(28+i*98,244,92,36),Times[i]+" sec",Times[i]==seconds)) seconds=Times[i];
        GUI.Label(new Rect(28,295,490,26),"WASD move    •    Mouse look    •    E shop    •    Tab cart",small);
        GUI.Label(new Rect(28,323,490,26),"Score = budget used. Time up locks the cart for half credit.",small);
        if(Button(new Rect(28,380,484,46),$"Start shopping     /     ₹{budget}     /     {seconds}s",true))
            shop.Begin(budget,seconds);
    }

    void Basket(string clock)
    {
        bool final = shop.CheckedOut;
        string title = final ? (shop.Expired ? "Time up   /   Half credit" : "Final bill") : "Your cart";
        GUI.Label(new Rect(28,17,480,42),title+"     "+clock,heading);
        GUI.Label(new Rect(28,60,490,26),$"{shop.cartItems.Count} items    •    Total ₹{shop.currentTotal}    •    Left ₹{shop.maxBudget-shop.currentTotal}",line);
        scroll = GUI.BeginScrollView(new Rect(24,98,492,227),scroll,new Rect(0,0,465,shop.cartItems.Count*38));
        int remove = -1;
        for (int i=0;i<shop.cartItems.Count;i++)
        {
            var item = shop.cartItems[i];
            GUI.Label(new Rect(4,i*38,230,34),item.productName,line);
            GUI.Label(new Rect(244,i*38,100,34),"₹"+item.price,line);
            if (!final && Button(new Rect(350,i*38,110,32),"Return")) remove=i;
        }
        GUI.EndScrollView();
        if(remove>=0) shop.RemoveAt(remove);
        GUI.Label(new Rect(28,334,490,32),final ? $"Score   {shop.Score:0.#}%" : "Timer runs in cart. Backspace returns the last item.",line);
        if(Button(new Rect(28,382,484,44),final ? "New trip" : "Continue shopping   /   Tab",true))
        {
            if(final) shop.Restart(); else shop.ToggleCart();
        }
    }
}
