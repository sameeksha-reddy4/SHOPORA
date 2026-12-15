using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Build stock at play time. The scene's original ProductItems supply their prices.
public sealed class SupermarketStock : MonoBehaviour
{
    enum Shape { Fruit, Bananas, Bottle, Carton, Cup, Block, Bag, Box, Tin }
    readonly Dictionary<string, Material> colors = new Dictionary<string, Material>();
    Material finish;
    TMP_FontAsset font;
    const string Cream = "FFF3D8", Ink = "143040", Green = "459339", Gold = "FFC548";

    void Start()
    {
        var first = GameObject.Find("ProduceShelf_1");
        if (!first) return;
        finish = first.GetComponent<Renderer>().sharedMaterial;
        var sign = GameObject.Find("DAIRY");
        if (sign) font = sign.GetComponent<TextMeshPro>().font;

        Display("ProduceShelf_1", "248358",
            ("Apple", 55, Shape.Fruit, "D72532"),
            ("Banana Bunch", 40, Shape.Bananas, "FFCD21"),
            ("Tomato Pack", 65, Shape.Fruit, "F04421"),
            ("Pear", 48, Shape.Fruit, "A2BC38"),
            ("Peach", 70, Shape.Fruit, "EF9562"),
            ("Plum", 52, Shape.Fruit, "853F69"));
        Display("ProduceShelf_2", "248358",
            ("Orange", 35, Shape.Fruit, "FF821E"),
            ("Green Apple", 60, Shape.Fruit, "8FC522"),
            ("Lemon", 25, Shape.Fruit, "FFE128"),
            ("Lime", 20, Shape.Fruit, "6DA82E"),
            ("Grapefruit", 75, Shape.Fruit, "FF7057"),
            ("Kiwi", 65, Shape.Fruit, "926438"));
        Display("DairyShelf_1", "2472AB",
            ("Yogurt Cup", 45, Shape.Cup, "2877DD"),
            ("Cheese Block", 180, Shape.Block, "FFB328"),
            ("Milk Carton", 80, Shape.Carton, "1776AE"),
            ("Greek Yogurt", 85, Shape.Cup, "204388"),
            ("Paneer", 140, Shape.Block, "EDE2C1"),
            ("Oat Milk", 155, Shape.Carton, "738A62"));
        Display("DairyShelf_2", "2472AB",
            ("Butter", 90, Shape.Block, "FFE47F"),
            ("Strawberry Curd", 50, Shape.Cup, "D43969"),
            ("Chocolate Milk", 75, Shape.Carton, "804128"),
            ("Tofu", 100, Shape.Block, "FFFAEE"),
            ("Mango Curd", 58, Shape.Cup, "FDA52D"),
            ("Buttermilk", 38, Shape.Carton, "258972"));
        Display("GroceryShelf_1", "BB532B",
            ("Rice Bag", 250, Shape.Bag, "BE342B"),
            ("Cooking Oil", 320, Shape.Bottle, "F4A913"),
            ("Oats", 120, Shape.Box, "176B67"),
            ("Wheat Flour", 210, Shape.Bag, "A87237"),
            ("Olive Oil", 450, Shape.Bottle, "708234"),
            ("Muesli", 195, Shape.Box, "9C4B66"));
        Display("GroceryShelf_2", "BB532B",
            ("Pasta", 95, Shape.Bag, "234DB3"),
            ("Corn Flakes", 150, Shape.Box, "D14328"),
            ("Baked Beans", 85, Shape.Tin, "168984"),
            ("Red Lentils", 115, Shape.Bag, "DC5730"),
            ("Tea", 160, Shape.Box, "146342"),
            ("Sweet Corn", 92, Shape.Tin, "EDAD31"));
    }

    void Display(string shelfName, string accent, params (string title, int price, Shape shape, string color)[] goods)
    {
        var shelf = GameObject.Find(shelfName);
        if (!shelf) return;
        Bounds bounds = shelf.GetComponent<Renderer>().bounds;
        var root = new GameObject(shelfName + " Stock").transform;
        root.SetParent(transform, false);
        root.position = new Vector3(bounds.center.x, bounds.max.y, bounds.center.z);
        // Work in metres, independent of the stretched cube used for the shelf.
        root.rotation = Quaternion.identity;
        Part(root, PrimitiveType.Cube, Vector3.down * .04f, new Vector3(2.02f,.08f,6.02f), accent);
        Part(root, PrimitiveType.Cube, Vector3.down * .18f, new Vector3(2.01f,.20f,6.01f), Ink);
        // Opposite sides carry different varieties. Each facing has three units.
        for (int group = 0; group < 3; group++)
        {
            bool grocery = shelfName.StartsWith("Grocery");
            float spacing = grocery ? .51f : .54f;
            float z = (group - 1) * 3 * spacing + (grocery ? .625f : 0f);
            for (int side = -1; side <= 1; side += 2)
            {
                var g = goods[group + (side == 1 ? 3 : 0)];
                var source = side == -1 ? GameObject.Find(g.title.Replace(" ", "")) : null;
                var original = source ? source.GetComponent<ProductItem>() : null;
                float price = original ? original.price : g.price;
                Quaternion facing = Quaternion.Euler(0, -90 * side, 0);
                var tag = new GameObject(g.title + " price").transform;
                tag.SetParent(root, false);
                tag.localPosition = new Vector3(side * 1.015f, -.18f, z);
                tag.localRotation = facing;
                var text = tag.gameObject.AddComponent<TextMeshPro>();
                if (font) text.font = font;
                text.rectTransform.sizeDelta = new Vector2(1.50f,.19f);
                text.alignment = TextAlignmentOptions.Center;
                text.fontSize = 1.06f;
                text.text = g.title + "  <color=#FFDA65>Rs " + price.ToString("0") + "</color>";

                for (int slot = -1; slot <= 1; slot++)
                {
                    bool reuse = original && slot == 0 && side == -1;
                    var unit = reuse ? source : new GameObject(g.title);
                    var t = unit.transform;
                    t.SetParent(root, false);
                    t.localPosition = new Vector3(side * .69f, 0, z + slot * spacing);
                    t.localRotation = facing;
                    t.localScale = Vector3.one;
                    if (reuse)
                    {
                        unit.GetComponent<Renderer>().enabled = false;
                        unit.GetComponent<Collider>().enabled = false;
                    }
                    else
                    {
                        var product = unit.AddComponent<ProductItem>();
                        product.productName = g.title;
                        product.price = price;
                    }
                    var item = unit.GetComponent<ProductItem>();
                    ColorUtility.TryParseHtmlString("#" + g.color, out item.packageColor);
                    float h = Model(t, g.shape, g.color);
                    var hit = unit.AddComponent<BoxCollider>();
                    hit.center = Vector3.up * (h / 2);
                    hit.size = new Vector3(.46f, h, .44f);
                }
            }
        }
    }

    float Model(Transform t, Shape shape, string color)
    {
        void Box(float y, float x, float h, float z, string paint) =>
            Part(t, PrimitiveType.Cube, Vector3.up*y, new Vector3(x,h,z), paint);
        void Round(float y, float width, float h, string paint) =>
            Part(t, PrimitiveType.Cylinder, Vector3.up*y, new Vector3(width,h/2,width), paint);
        switch (shape)
        {
            case Shape.Fruit:
                Part(t, PrimitiveType.Sphere, new Vector3(0,.175f,0), new Vector3(.38f,.35f,.38f),color);
                Round(.363f,.035f,.085f,"643E28");
                Part(t,PrimitiveType.Sphere,new Vector3(.07f,.367f,0),new Vector3(.17f,.045f,.087f),Green,18);
                return .41f;
            case Shape.Bananas:
                for(int i=-1;i<=1;i++)
                    Part(t,PrimitiveType.Sphere,new Vector3(i*.115f,.185f,0),new Vector3(.13f,.37f,.18f),color,i*19);
                Round(.35f,.07f,.09f,Green);
                return .4f;
            case Shape.Bottle:
                Round(.25f,.31f,.50f,color);
                Round(.255f,.315f,.21f,Cream);
                Round(.23f,.32f,.06f,Green);
                Round(.54f,.19f,.08f,color);
                Round(.62f,.14f,.08f,"A22E23");
                return .66f;
            case Shape.Cup:
            case Shape.Tin:
                bool tin = shape == Shape.Tin;
                float height = tin ? .46f : .32f;
                Round(height/2,.355f,height,color);
                Round(height*.52f,.36f,.11f,Cream);
                Round(height,.39f,.035f,tin ? "B8C4C7" : Cream);
                return height+.018f;
            case Shape.Block:
                Box(.12f,.44f,.24f,.32f,color);
                Box(.122f,.15f,.244f,.325f,Ink);
                return .244f;
            case Shape.Carton:
                Box(.32f,.33f,.64f,.32f,Cream);
                Box(.21f,.335f,.31f,.325f,color);
                Box(.625f,.34f,.045f,.33f,color);
                Round(.68f,.105f,.065f,color);
                return .713f;
            default:
                bool bag = shape == Shape.Bag;
                float h = bag ? .57f : .72f;
                Box(h/2,.42f,h,.28f,color);
                Box(h*.59f,.425f,.19f,.285f,Cream);
                Box(.085f,.425f,.04f,.285f,Gold);
                if (bag) Box(h+.028f,.44f,.056f,.12f,Cream);
                return h+(bag ? .056f : 0);
        }
    }

    void Part(Transform parent, PrimitiveType type, Vector3 position, Vector3 size, string hex, float tilt=0)
    {
        var part = GameObject.CreatePrimitive(type);
        var collider = part.GetComponent<Collider>();
        collider.enabled = false;
        Destroy(collider);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localRotation = Quaternion.Euler(0,0,tilt);
        part.transform.localScale = size;
        if (!colors.TryGetValue(hex, out var material))
        {
            ColorUtility.TryParseHtmlString("#" + hex, out Color color);
            material = new Material(finish) { color = color, name = "Stock " + hex };
            colors.Add(hex, material);
        }
        part.GetComponent<Renderer>().sharedMaterial = material;
    }

    void OnDestroy()
    {
        foreach (var material in colors.Values) Destroy(material);
    }
}
