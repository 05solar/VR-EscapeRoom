using UnityEngine;

public partial class Spring {
    const string CustomDrawer="cubeDresser";
    const string DrawerRemark="이건 제작자가 직접 만든 서랍장이다.. 에셋과 달리 부서졌을때의 효과를 구현하지 못해 부술수가 없다..";
    int drawerBlows;
    void HandmadeDresser(){
        drawerBlows=0;
        var cabinet=PropAt(CustomDrawer,"",.425f,0,.79f,90);
        var root=Instantiate(Resources.Load<GameObject>("BlockDresser"),cabinet.transform,false).transform;
        // Use the room shader, keeping the workshop's three finishes and all thirteen blocks.
        foreach(var part in root.GetComponentsInChildren<Renderer>()){
            string finish=part.sharedMaterial.name;
            part.sharedMaterial=Mat(finish=="Face"?"d59962":finish=="Frame"?"895137":"553a30");
        }
        foreach(string row in new[]{"low","middle","high"}){
            var slider=Node(root,Vector3.zero);
            foreach(Transform block in root.GetComponentsInChildren<Transform>()){
                if(block.name.EndsWith("Drawer "+row)||block.name.EndsWith("Pull "+row))
                    block.SetParent(slider,true);
            }
            Hinge(cabinet,slider,row,"서랍",.31f);
        }
        Shade(root,1.23f,.63f);
    }

    void SpillFood(Prop owner){
        if(!owner||world.name!="house")return;
        int index=0;
        foreach(var food in portions){
            if(!food||food.spilled||food.compartment.owner!=owner||r.Has(food.id))continue;
            var t=food.transform;
            t.SetParent(world,true);
            var spot=owner.home+owner.transform.right*((index%3-1)*.34f)+owner.transform.forward*(.63f+.33f*(index/3));
            if(owner.id=="prep")spot.x-=1.15f;
            spot.y=.134f;
            t.SetPositionAndRotation(spot,owner.transform.rotation);
            food.spilled=true;
            index++;
        }
    }
}
