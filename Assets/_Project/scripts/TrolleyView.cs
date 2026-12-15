using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class TrolleyView : MonoBehaviour
{
    readonly Dictionary<Color,Material> colors = new Dictionary<Color,Material>();
    readonly List<Transform> cargo = new List<Transform>();
    readonly Color steel = new Color(.54f,.69f,.74f), teal = new Color(.02f,.42f,.39f),
        skin = new Color(.68f,.38f,.22f), dark = new Color(.065f,.10f,.15f);
    Material basis;
    Transform basket;

    void Start()
    {
        var counter = GameObject.Find("CheckoutCounter");
        if (!counter || !Camera.main) return;
        basis = counter.GetComponent<Renderer>().sharedMaterial;
        var shopper = new GameObject("Shopper waiting at checkout").transform;
        shopper.SetParent(transform,false);
        shopper.position = counter.transform.position + new Vector3(1.4f,-.55f,1.72f);
        shopper.rotation = Quaternion.Euler(0,148,0);
        Person(shopper);

        basket = new GameObject("First person trolley").transform;
        basket.SetParent(Camera.main.transform,false);
        basket.localPosition = new Vector3(.17f,-.43f,1.02f);
        basket.localScale = Vector3.one*.78f;
        Frame(basket,true);
    }

    Transform Piece(Transform parent, string name, Vector3 p, Vector3 size, Color tint, bool round=false)
    {
        var part = GameObject.CreatePrimitive(round ? PrimitiveType.Sphere : PrimitiveType.Cube);
        part.name = name;
        var c = part.GetComponent<Collider>();
        c.enabled = false;
        Destroy(c);
        var t = part.transform;
        t.SetParent(parent,false);
        t.localPosition=p;
        t.localScale=size;
        var renderer=part.GetComponent<Renderer>();
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        if(!colors.TryGetValue(tint,out var mat))
        {
            mat=new Material(basis){color=tint};
            colors[tint]=mat;
        }
        renderer.sharedMaterial=mat;
        return t;
    }

    void Frame(Transform root, bool firstPerson)
    {
        Piece(root,"Tray",new Vector3(0,-.1f,0),new Vector3(.62f,.025f,.68f),steel);
        for(int i=-1;i<=1;i+=2)
        {
            for(int j=0;j<3;j++)
            {
                float y = -.09f + j*.12f;
                Piece(root,"Rail",new Vector3(i*.31f,y,0),new Vector3(.015f,.016f,.69f),steel);
                Piece(root,"Rail",new Vector3(0,y,i*.34f),new Vector3(.63f,.016f,.015f),steel);
            }
            for(int j=-3;j<=3;j++)
            {
                Piece(root,"Wire",new Vector3(i*.31f,.03f,j*.11f),new Vector3(.009f,.25f,.009f),steel);
                Piece(root,"Wire",new Vector3(j*.10f,.03f,i*.34f),new Vector3(.009f,.25f,.009f),steel);
            }
            if(firstPerson)
                Piece(root,"Hand",new Vector3(i*.246f,.16f,-.35f),new Vector3(.11f,.093f,.13f),skin,true);
            else for(int j=-1;j<=1;j+=2)
            {
                Piece(root,"Leg",new Vector3(i*.25f,-.39f,j*.25f),new Vector3(.033f,.57f,.033f),steel);
                Piece(root,"Wheel",new Vector3(i*.25f,-.68f,j*.25f),new Vector3(.06f,.14f,.14f),dark,true);
            }
        }
        Piece(root,"Handle",new Vector3(0,.16f,-.34f),new Vector3(.72f,.055f,.055f),teal);
    }

    void Person(Transform root)
    {
        Piece(root,"Jacket",new Vector3(0,1.1f,0),new Vector3(.53f,.77f,.34f),teal,true);
        Piece(root,"Neck",new Vector3(0,1.47f,0),new Vector3(.16f,.20f,.16f),skin,true);
        Piece(root,"Head",new Vector3(0,1.65f,0),new Vector3(.34f,.41f,.35f),skin,true);
        Piece(root,"Hair",new Vector3(0,1.77f,-.03f),new Vector3(.37f,.25f,.37f),dark,true);
        for(int i=-1;i<=1;i+=2)
        {
            Piece(root,"Eye",new Vector3(i*.064f,1.66f,.164f),new Vector3(.026f,.035f,.025f),dark,true);
            Piece(root,"Jeans",new Vector3(i*.116f,.49f,0),new Vector3(.19f,.84f,.23f),dark);
            Piece(root,"Shoe",new Vector3(i*.116f,.065f,.057f),new Vector3(.2f,.13f,.34f),Color.white,true);
            Piece(root,"Sleeve",new Vector3(i*.24f,1.14f,.14f),new Vector3(.16f,.55f,.17f),teal,true).localRotation=Quaternion.Euler(-40,0,0);
            Piece(root,"Hand",new Vector3(i*.24f,.93f,.34f),new Vector3(.115f,.14f,.15f),skin,true);
        }
        var cart=new GameObject("Shopping trolley").transform;
        cart.SetParent(root,false);
        cart.localPosition=new Vector3(0,.75f,.68f);
        Frame(cart,false);
    }

    public void Refresh(List<ProductItem> items,bool animate)
    {
        if(!basket)return;
        StopAllCoroutines();
        foreach(var t in cargo) Destroy(t.gameObject);
        cargo.Clear();
        int count=Mathf.Min(items.Count,9);
        for(int i=0;i<count;i++)
        {
            var item=items[items.Count-count+i];
            var end=new Vector3((i%3-1)*.18f,.015f,.21f-i/3*.19f);
            var box=Piece(basket,item.productName,end,new Vector3(.155f,.21f,.155f),item.packageColor);
            Piece(box,"Band",new Vector3(0,.18f,0),new Vector3(1.015f,.19f,1.015f),Color.white);
            cargo.Add(box);
            if(animate && i==count-1)StartCoroutine(Drop(box,end));
        }
    }

    IEnumerator Drop(Transform box, Vector3 end)
    {
        var start=new Vector3(-.57f,.43f,.45f);
        for(float u=0;u<1;u+=Time.unscaledDeltaTime/.44f)
        {
            box.localPosition=Vector3.Lerp(start,end,u)+Vector3.up*(.58f*u*(1-u));
            box.localRotation=Quaternion.Euler(0,50*(1-u),25*(1-u));
            yield return null;
        }
        box.localPosition=end;
        box.localRotation=Quaternion.identity;
    }

    void OnDestroy()
    {
        foreach(var mat in colors.Values) Destroy(mat);
    }
}
