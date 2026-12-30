using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using Piece=ClockOut.OfficeRig.Piece;

namespace ClockOut
{
    // A single skinned mesh, built once for the chase. Dimensions in metres.
    // Cross sections are ordered bottom to top in each joint's local space.
    sealed partial class RunningMan
    {
        sealed class Tailor
        {
            readonly CharacterMotion source;
            readonly List<Vector3> vertices=new(),uv=new();
            readonly List<Color> colors=new();
            readonly List<int> faces=new();
            readonly List<BoneWeight> weights=new();
            readonly List<Transform> bones=new();
            readonly Transform root;
            int joint;
            readonly int pursuit;
            public Tailor(Transform parent,CharacterMotion source,int pursuit)
            {
                this.source=source;root=parent;this.pursuit=pursuit;
            }
            public Transform Joint(string name)
            {
                var t=new GameObject(name).transform;
                t.SetParent(root,false);
                joint=bones.Count;bones.Add(t);
                return t;
            }
            public void Finish(SkinnedMeshRenderer skin,Mesh mesh)
            {
                var bind=new Matrix4x4[bones.Count];
                for(int i=0;i<bind.Length;i++)bind[i]=Matrix4x4.identity;
                mesh.SetVertices(vertices);mesh.SetColors(colors);mesh.SetUVs(0,uv);
                mesh.SetTriangles(faces,0);mesh.RecalculateNormals();
                mesh.boneWeights=weights.ToArray();mesh.bindposes=bind;
                mesh.UploadMeshData(true);
                skin.rootBone=root;skin.bones=bones.ToArray();skin.sharedMesh=mesh;
                skin.localBounds=new Bounds(new Vector3(0,1,0),new Vector3(2.6f,2.6f,3));
            }

            public readonly struct Ring
            {
                public readonly float y,xRadius,zRadius,z,x;
                public Ring(float y,float width,float depth,float z=0,float x=0)
                {this.y=y;xRadius=width;zRadius=depth;this.z=z;this.x=x;}
            }
            public void Surface(Color color,Piece art,float u,float bottom,float top,params Ring[] rings)
            {
                const int sides=16;
                var sprite=source.RunningPart(art);
                bool plain=color.a==0;
                bool uniform=pursuit!=0 && color==Shirt;
                bool flesh=pursuit!=0 && color==Skin;
                if(uniform)color=pursuit<0?new Color(.028f,.039f,.043f,.91f):new Color(.07f,.025f,.024f,.9f);
                if(flesh)color=new Color(.099f,.083f,.068f,.89f);
                int sheet=plain?3:art>=Piece.BackAngle?1:art==Piece.HeadFront?2:0;
                Rect rect=sprite.rect;
                float invW=1f/sprite.texture.width,invH=1f/sprite.texture.height;
                bool face=art==Piece.HeadFront;
                for(int row=0;row<rings.Length;row++)
                {
                    var ring=rings[row];
                    float h=InverseLerp(rings[0].y,rings[^1].y,ring.y);
                    for(int i=0;i<sides;i++)
                    {
                        float a=i*2*PI/sides;
                        float x=Sin(a),z=-Cos(a);
                        int j=vertices.Count;
                        float hem=uniform && row<=1?(art==Piece.Sleeve?-.041f:-.062f)*Abs(Sin(7*a+pursuit)*Sin(3*a)):0;
                        vertices.Add(new Vector3(ring.x+ring.xRadius*x,ring.y+hem,ring.z+ring.zRadius*z));
                        if(uniform || flesh || pursuit!=0 && art==Piece.Nape)
                            uv.Add(InfectedUV(art,h,x,z));
                        else uv.Add(new Vector3((rect.x+rect.width*(.5f+(face?-x:x)*u))*invW,
                            (rect.y+rect.height*Lerp(bottom,top,h))*invH,sheet));
                        weights.Add(new BoneWeight{boneIndex0=joint,weight0=1});
                        var vertex=color;
                        if(uniform || flesh)
                        {
                            float worn=.48f+.47f*Abs(Sin(5*a+row*2+pursuit));
                            if(worn<.61f)vertex=new Color(.078f,.009f,.006f,.17f);
                            vertex.r*=worn;vertex.g*=worn;vertex.b*=worn;
                        }
                        colors.Add(vertex);
                        if(row==0)continue;
                        int k=i==sides-1?j-sides+1:j+1;
                        faces.Add(j-sides);faces.Add(j);faces.Add(k);
                        faces.Add(j-sides);faces.Add(k);faces.Add(k-sides);
                    }
                }
            }
            // The cast plates have profile heads above the uniform row. Map rear
            // scalp to rear scalp and side to ear, never project a face onto the back.
            Vector3 InfectedUV(Piece part,float h,float x,float z)
            {
                bool service=pursuit<0;
                switch(part)
                {
                    case Piece.HeadFront:
                        float arc=Sqrt(Max(0,1-Pow(2*h-1,2)));
                        return new Vector3(.167f+z*arc*.092f,.61f+.35f*h,2);
                    case Piece.Nape:return new Vector3(.145f+x*.035f,.806f+h*.121f,2);
                    case Piece.Back:return service?new Vector3(.158f+x*.044f,.039f+.16f*h,2):
                        new Vector3(.83f+x*.078f,.05f+.206f*h,2);
                    case Piece.Sleeve:return new Vector3(.142f+x*.026f,.304f+.108f*h,2);
                    default:return new Vector3(service?.144f+.039f*x:.202f+.022f*x,.583f+h*.059f,2);
                }
            }
            public void Solid(Color color,params Ring[] rings)
            {
                if(pursuit==0 || color!=Skin)color.a=0;
                Surface(color,Piece.Profile,0,0,0,rings);
            }
        }
        static readonly Color Shirt=new(.092f,.125f,.19f,.88f),Pants=new(.017f,.018f,.026f,.89f),
            Skin=new(.25f,.118f,.079f,.78f),Leather=new(.018f,.014f,.014f,.87f),
            Belt=new(.014f,.011f,.012f),Hair=new(.013f,.01f,.011f,.96f);
        void Clothes(Tailor t)
        {
            hips=t.Joint("Pelvis");
            t.Surface(Pants,Piece.Thigh,.254f,.62f,.94f,
                new(-.085f,.06f,.064f),new(-.065f,.143f,.101f,-.02f),
                new(.013f,.184f,.141f,-.017f),new(.093f,.161f,.113f),new(.102f,.08f,.065f));
            t.Solid(Belt,new(.058f,.172f,.124f),new(.097f,.169f,.118f));
            for(int i=-1;i<=1;i++)
                t.Solid(Pants,new(.055f,.012f,.009f,-.124f+.032f*Abs(i),i*.116f),
                    new(.095f,.012f,.009f,-.12f+.032f*Abs(i),i*.116f));
            spine=t.Joint("Chest");
            t.Surface(Shirt,Piece.Back,.275f,.117f,.92f,
                new(.06f,.149f,.105f),new(.092f,.166f,.121f),new(.104f,.183f,.126f,-.003f),
                new(.127f,.168f,.112f),new(.144f,.177f,.117f,-.006f),
                new(.16f,.161f,.113f),new(.208f,.167f,.125f),new(.26f,.174f,.122f),
                new(.337f,.199f,.138f),new(.4f,.212f,.136f),
                new(.458f,.207f,.117f),new(.493f,.168f,.093f),new(.524f,.077f,.074f));
            t.Surface(Skin,Piece.NearArm,.085f,.61f,.78f,new(.466f,.076f,.072f),new(.623f,.069f,.068f,.01f));
            t.Surface(Shirt,Piece.Back,.117f,.824f,.952f,new(.49f,.096f,.093f),new(.543f,.088f,.082f));
            head=t.Joint("Head");
            if(pursuit!=0)
            {
                // One continuous skull, with a low knot on the executive.
                t.Surface(Skin,Piece.HeadFront,0,0,1,new(-.017f,.039f,.048f,.054f),
                    new(.02f,.068f,.091f,.024f),new(.061f,.079f,.101f),
                    new(.116f,.093f,.119f,-.009f),new(.161f,.088f,.108f,-.012f),
                    new(.198f,.068f,.087f,-.017f),new(.22f,.039f,.049f,-.021f),new(.226f,.001f,.001f,-.023f));
                if(pursuit>0)t.Surface(Hair,Piece.Nape,0,0,1,new(-.012f,.016f,.012f,-.113f),
                    new(.022f,.062f,.062f,-.116f),new(.071f,.069f,.062f,-.113f),new(.112f,.012f,.012f,-.097f));
                return;
            }
            t.Surface(Skin,Piece.HeadFront,.267f,.139f,.907f,
                new(-.017f,.034f,.041f,.061f),new(.018f,.069f,.086f,.032f),
                new(.08f,.091f,.116f,.012f),new(.137f,.093f,.106f,.013f),
                new(.191f,.079f,.091f),new(.218f,.006f,.008f));
            // Nape sits behind the face and extends over the crown.
            t.Surface(Hair,Piece.Nape,.297f,.222f,.954f,
                new(.022f,.032f,.021f,-.077f),new(.044f,.078f,.05f,-.071f),
                new(.102f,.101f,.085f,-.054f),new(.135f,.111f,.113f,-.029f),
                new(.178f,.108f,.132f,-.007f),new(.203f,.092f,.119f,-.007f),
                new(.23f,.054f,.072f),new(.238f,.001f,.001f));
            foreach(int side in new[]{-1,1})
                t.Solid(Skin,new(.052f,.008f,.011f,.004f,side*.088f),new(.08f,.016f,.02f,0,side*.09f),
                    new(.105f,.006f,.01f,0,side*.089f));
        }

        void Limbs(Tailor t,int i)
        {
            string side=i==0?"Left ":"Right ";
            thigh[i]=t.Joint(side+"thigh");
            t.Surface(Pants,Piece.Thigh,.245f,.066f,.91f,
                new(-.468f,.034f,.042f),new(-.436f,.068f,.077f),new(-.398f,.072f,.069f),
                new(-.32f,.073f,.077f),new(-.203f,.086f,.093f,.007f),new(-.09f,.097f,.114f),
                new(-.027f,.102f,.115f),new(.048f,.083f,.091f),new(.066f,.017f,.026f));
            shin[i]=t.Joint(side+"shin");
            t.Surface(Pants,Piece.Calf,.194f,.046f,.922f,
                new(-.468f,.061f,.074f),new(-.436f,.067f,.078f),new(-.411f,.055f,.064f),
                new(-.394f,.065f,.072f),new(-.36f,.056f,.067f),new(-.20f,.066f,.078f,-.018f),
                new(-.14f,.072f,.083f,-.017f),new(-.068f,.064f,.068f),new(-.035f,.07f,.074f),
                new(.009f,.064f,.068f),new(.039f,.02f,.024f));
            shoe[i]=t.Joint(side+"shoe");
            t.Solid(Belt,new(-.086f,.001f,.001f,.058f),new(-.085f,.063f,.15f,.065f),
                new(-.066f,.066f,.152f,.065f));
            var tread=new Color(.039f,.039f,.043f);
            for(int j=0;j<10;j++)
            {
                if(j==3 || j==4)continue;
                float z=-.059f+.027f*j;
                float width=.056f*Sqrt(1-Pow((z-.065f)/.153f,2));
                t.Solid(tread,new(-.091f,.001f,.001f,z),new(-.09f,width,.009f,z),new(-.083f,width,.012f,z));
            }
            t.Surface(Leather,Piece.Heel,.219f,.134f,.78f,
                new(-.067f,.066f,.15f,.065f),new(-.034f,.064f,.149f,.065f),new(-.007f,.059f,.12f,.042f),
                new(.017f,.057f,.085f,.009f),new(.056f,.05f,.061f));
            upper[i]=t.Joint(side+"upper arm");
            t.Surface(Shirt,Piece.Sleeve,.154f,.113f,.789f,
                new(-.303f,.002f,.002f),new(-.301f,.063f,.067f),new(-.294f,.069f,.071f),new(-.274f,.073f,.071f),
                new(-.254f,.068f,.067f),new(-.235f,.073f,.073f),new(-.21f,.065f,.069f),
                new(-.144f,.071f,.075f),new(-.044f,.079f,.085f),new(.008f,.078f,.083f),
                new(.051f,.053f,.064f),new(.067f,.006f,.005f));
            arm[i]=t.Joint(side+"forearm");
            t.Solid(Skin,new(-.047f,.007f,.007f),new(-.024f,.047f,.047f),new(.002f,.053f,.052f),
                new(.037f,.039f,.038f),new(.052f,.001f,.001f));
            t.Surface(Skin,Piece.FarArm,.113f,.436f,.92f,
                new(-.279f,.035f,.033f),new(-.234f,.036f,.035f),
                new(-.103f,.048f,.043f),new(-.054f,.051f,.049f),new(.007f,.046f,.044f),
                new(.037f,.02f,.02f));
            if(pursuit==0 && i==0)
            {
                t.Solid(Belt,new(-.251f,.04f,.04f),new(-.223f,.041f,.041f));
                t.Solid(new Color(.22f,.24f,.26f),new(-.258f,.007f,.004f,0,-.041f),
                    new(-.237f,.012f,.024f,0,-.042f),new(-.216f,.007f,.004f,0,-.041f));
            }
            // Palm, curled fingers and thumb share the wrist rotation.
            float inward=i==0?1:-1;
            hand[i]=t.Joint(side+"hand");
            t.Solid(Skin,new(-.096f,.027f,.033f),new(-.074f,.035f,.049f),
                new(-.041f,.033f,.046f),new(.011f,.031f,.031f));
            for(int j=0;j<4;j++)
            {
                float z=(j-1.5f)*.022f,x=inward*.018f;
                if(pursuit!=0)
                {
                    float tip=-.181f+.011f*Abs(j-1);
                    t.Solid(Skin,new(tip+.012f,.004f,.004f,z*1.62f,x*2.2f),
                        new(tip+.026f,.009f,.009f,z*1.56f,-x*.38f),new(-.119f,.012f,.011f,z*1.35f,-x*.69f),
                        new(-.075f,.016f,.012f,z,0));
                    continue;
                }
                t.Solid(Skin,new(-.119f+.005f*Abs(j-1),.009f,.008f,z,x),
                    new(-.102f,.024f,.012f,z,x),new(-.079f,.024f,.012f,z,x));
            }
            t.Solid(Skin,new(-.095f,.009f,.012f,.018f,.04f*inward),new(-.078f,.017f,.017f,.028f,.038f*inward),
                new(-.032f,.012f,.013f,.031f,.017f*inward));
        }
    }
}
