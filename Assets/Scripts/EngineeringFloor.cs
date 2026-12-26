using UnityEngine;
using UnityEngine.Rendering.Universal;
using static ClockOut.OfficeEncounter;

namespace ClockOut
{
    // The original office supplies the western workstation and the eastern fire door.
    // The three intervening spans share its geometry, materials and textures.
    public sealed class EngineeringFloor : MonoBehaviour
    {
        [SerializeField] SpriteRenderer shell, sky, clouds, reflection;
        [SerializeField] Transform[] endWall, station, weather;
        [SerializeField] Sprite[] interiors;
        [SerializeField] Transform cabinets, plant, files, chairShadow, bench, meeting, copier, debris;
        [SerializeField] Light2D lamp, monitor, window;
        [SerializeField] SpriteRenderer callGlow;
        [SerializeField] CharacterMotion original, grey;
        // Unity restores the extension across Play mode script reloads. Its private arrays
        // must also be restorable or the surviving bays lose their Walker and light references.
        CharacterMotion[] guards = new CharacterMotion[BayCount];
        Light2D[] lamps = new Light2D[BayCount];
        Light2D[] monitors = new Light2D[BayCount];
        Light2D[] fills = new Light2D[BayCount];
        SpriteRenderer eastCloud, eastReflection;
        Sprite span;
        Vector3[] origins;
        Vector3 glowOrigin;
        GameObject extension;
        static readonly int Lighting = Shader.PropertyToID("_EngineeringSpan");

        public CharacterMotion WalkerAt(int bay) => guards[bay];

        void Prepare()
        {
            extension = new GameObject("Engineering extension");
            extension.transform.SetParent(transform, false);
            origins = new Vector3[endWall.Length];
            for (int i = 0; i < origins.Length; i++) origins[i] = endWall[i].position;
            glowOrigin = callGlow.transform.position;
            // The imported source may be scaled down on Android. Preserve its world width.
            Texture2D tex = shell.sprite.texture;
            float unit = tex.width / 16.72f;
            float width = (Span + .014f) * unit;
            span = Sprite.Create(tex, new Rect(0, 0, width, tex.height), new Vector2(8.36f * unit / width, .5f),
                unit, 0, SpriteMeshType.FullRect);
            span.name = "Continuous window and tile";
            guards[0] = original;
            monitors[0] = monitor;
            fills[0] = window;
            for (int i = 0; i < BayCount; i++)
            {
                var group = new GameObject("Engineering bay " + (i + 1)).transform;
                group.SetParent(extension.transform, false);
                float shift = i * Span;
                Transform Copy(Transform src, float dx = 0)
                {
                    var t = Instantiate(src, group, true);
                    t.name = src.name;
                    t.position = src.position + Vector3.right * (shift + dx);
                    return t;
                }
                if (i < BayCount - 1)
                    Copy(shell.transform).GetComponent<SpriteRenderer>().sprite = span;
                if (i == 0) continue;
                void Shadow(string label, float x, float y, float w, float h, float alpha)
                {
                    var shadow = Copy(chairShadow).GetComponent<SpriteRenderer>();
                    shadow.name = label;
                    shadow.sortingOrder = -5;
                    shadow.transform.position = new Vector3(shift + x, y, 0);
                    var bounds = shadow.sprite.bounds.size;
                    shadow.transform.localScale = new Vector3(w / bounds.x, h / bounds.y, 1);
                    shadow.color = new Color(.003f, .008f, .012f, alpha);
                }
                Shadow("Window post shadow", -8.36f, -2.86f, 2.35f, 4.85f, .92f);
                foreach (var item in station) Copy(item);
                lamps[i] = Copy(lamp.transform).GetComponent<Light2D>();
                monitors[i] = Copy(monitor.transform).GetComponent<Light2D>();
                fills[i] = Copy(window.transform).GetComponent<Light2D>();
                if (i == BayCount - 1)
                {
                    foreach (var item in weather) Copy(item);
                    Copy(sky.transform).GetComponent<SpriteRenderer>().flipX = true;
                    eastCloud = Copy(clouds.transform).GetComponent<SpriteRenderer>();
                    eastReflection = Copy(reflection.transform).GetComponent<SpriteRenderer>();
                    Copy(meeting, -5.1f);
                    Shadow("Table shadow", -3.26f, -2.31f, 4.1f, .44f, .68f);
                    Copy(bench, 7.5f);
                    Shadow("Bench shadow", 1.53f, -2.14f, 3.92f, .4f, .72f);
                    Copy(plant, 12.86f);
                    Copy(cabinets, -.13f);
                    Copy(files, -.75f);
                    Copy(chairShadow, -.75f);
                }
                else
                {
                    var backdrop = Copy(sky.transform).GetComponent<SpriteRenderer>();
                    backdrop.sprite = interiors[i - 1];
                    backdrop.sortingOrder = -11;
                    var size = backdrop.sprite.bounds.size;
                    backdrop.transform.localScale = new Vector3(13.73f / size.x, 4.14f / size.y, 1);
                    backdrop.color = Color.white;
                    fills[i].color = i == 1 ? new Color(.32f,.81f,.71f) : new Color(.37f,.61f,.96f);
                    if (i == 1)
                    {
                        Copy(copier, -1.28f);
                        Shadow("Copier shadow", 3.52f, -2.28f, 2.8f, .41f, .72f);
                        Copy(cabinets, -.30f);
                        Copy(plant, 9.07f);
                        Copy(debris, 6.1f);
                    }
                    else
                    {
                        Copy(plant, .49f);
                        Copy(files, -.67f);
                        Copy(chairShadow, -.67f);
                        Copy(bench, 8.34f);
                        Shadow("Bench shadow", 2.37f, -2.14f, 3.92f, .4f, .72f);
                    }
                }
                var source = i == 2 ? original : grey;
                var actor = guards[i] = Copy(source.transform).GetComponent<CharacterMotion>();
                actor.name = "Engineering Walker " + (i + 1);
                actor.transform.Find("Body").GetComponent<SpriteRenderer>().color = i switch
                {
                    1 => new Color(.62f, .79f, .69f),
                    2 => new Color(.88f, .53f, .44f),
                    _ => new Color(.49f, .67f, .94f)
                };
            }
        }

        GameObject records, service;
        Sprite westTile,powerTile;
        GameObject PrepareAisle(bool power)
        {
            var records=new GameObject(power?"Power Failure service aisle":"Blind Spot archive aisle");
            records.transform.SetParent(transform,false);
            var tex=shell.sprite.texture;
            float unit=tex.width/16.72f;
            var tile=Sprite.Create(tex,new Rect(0,0,((power?PowerExtra:Extra)+.02f)*unit,tex.height),new Vector2(0,.5f),unit,0,SpriteMeshType.FullRect);
            var strip=Instantiate(shell,records.transform,true);
            strip.sprite=tile;
            if(power)powerTile=tile;else westTile=tile;
            strip.transform.position=new Vector3(-8.36f,shell.transform.position.y,0);
            Transform Duplicate(Transform src,float offset)
            {
                var t=Instantiate(src,records.transform,true);
                t.position=src.position+Vector3.right*offset;
                t.gameObject.SetActive(true);
                return t;
            }
            for(int i=2;i<=3;i++)
            {
                foreach(var item in station)
                    if(item.name=="Workstation"||item.name=="Recess and cables"||item.name=="Screen haze")
                        Duplicate(item,Station(i)-Station(1));
                var lampCopy=Duplicate(monitor.transform,Station(i)-Station(1)).GetComponent<Light2D>();
                lampCopy.color=i==2?new Color(.38f,.72f,.69f):new Color(.93f,.38f,.19f);
            }
            var glass=GameObject.Find("Operations beyond glass");
            if(glass)Duplicate(glass.transform,13.69f);

            Duplicate(cabinets,4.25f);
            Duplicate(files,3.97f);
            if(power)
            {
                var emergency=Duplicate(window.transform,PowerExtra).GetComponent<Light2D>();
                emergency.color=new Color(.98f,.13f,.05f);
                emergency.intensity=.62f;
                Duplicate(cabinets,-5.02f);
                Duplicate(files,5.64f);
            }
            return records;
        }

        public void Enter(OfficeEncounter game)
        {
            if (!extension) Prepare();
            extension.SetActive(game.Engineering);
            if(game.Records && !records)records=PrepareAisle(false);
            if(game.Power && !service)service=PrepareAisle(true);
            if(service)service.SetActive(game.Power);
            if(records)records.SetActive(game.Records);
            for (int i = 0; i < origins.Length; i++)
                endWall[i].position = origins[i] + Vector3.right * game.LengthAdded;
            Shader.SetGlobalFloat(Lighting, game.Engineering ? Span : 0);
            callGlow.transform.position = glowOrigin;
        }

        public void Illuminate(OfficeEncounter game, OfficeAtmosphere lighting)
        {
            if (!game.Engineering) return;
            callGlow.transform.position = glowOrigin + Vector3.right * (game.CallingBay * Span);
            eastCloud.color = clouds.color;
            eastReflection.color = reflection.color;
            eastReflection.enabled = reflection.enabled;
            for (int i = 1; i < BayCount; i++)
            {
                lamps[i].intensity = lighting.DeskIntensity(i);
                monitors[i].intensity = monitors[0].intensity;
                fills[i].intensity = fills[0].intensity * (i == 3 ? 1 : .82f);
            }
        }

        void OnDisable() => Shader.SetGlobalFloat(Lighting, 0);
        void OnDestroy()
        {
            if (span) Destroy(span);
            if (westTile) Destroy(westTile);
            if (powerTile) Destroy(powerTile);
        }
    }
}
