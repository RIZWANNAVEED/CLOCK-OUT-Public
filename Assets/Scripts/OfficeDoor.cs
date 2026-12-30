using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace ClockOut
{
    public sealed class OfficeDoor : MonoBehaviour
    {
        [SerializeField] SpriteRenderer room, passage, panel, spill;
        [SerializeField] Light2D lightThroughDoor;
        Sprite door, recordsView, serviceView, officeView;
        public float Opening { get; private set; }
        public const float ReleaseTime = .71f;
        public const float SwingTime = .56f;

        void Awake()
        {
            // The door skin is the numbered rectangle of the 1672 x 941 office plate.
            // Scale UV bounds for player builds that downsample the source texture.
            Texture2D texture = room.sprite.texture;
            float unit = texture.width / 1672f;
            float row = texture.height / 941f;
            door = Sprite.Create(texture, new Rect(1455*unit,257*row,147*unit,323*row),
                new Vector2(1,.5f), 100 * unit, 0, SpriteMeshType.FullRect);
            door.name = "Office fire door";
            panel.sprite = door;
            Present(0);
        }

        public void SelectView(OfficeEncounter game)
        {
            // Overtime can stage the first room before this component's Awake.
            if(!recordsView)recordsView=passage.sprite;
            // Reuse the destination sets. Preserve the doorway's authored size and pivot
            // even when Android imports the textures at a lower resolution.
            if(game.Records && !serviceView)serviceView=View("Service",.43f);
            if(game.Power && !officeView)officeView=View("Workstations",.72f);
            passage.sprite=game.Records?serviceView:game.Power?officeView:recordsView;
        }

        Sprite View(string set,float centre)
        {
            var texture=Resources.Load<Texture2D>("Rescue/"+set);
            var size=recordsView.bounds.size;
            float height=texture.height*.91f, width=height*size.x/size.y;
            var rect=new Rect(texture.width*centre-width*.5f,0,width,height);
            var pivot=recordsView.pivot/recordsView.rect.size;
            return Sprite.Create(texture,rect,pivot,height/size.y,0,SpriteMeshType.FullRect);
        }

        public void Present(float age)
        {
            Opening = Mathf.SmoothStep(0, 1, (age - ReleaseTime) / SwingTime);
            bool moving = Opening > 0;
            panel.enabled = passage.enabled = spill.enabled = lightThroughDoor.enabled = moving;
            panel.transform.localRotation = Quaternion.Euler(0, 82 * Opening, 0);
            lightThroughDoor.intensity = Opening * 1.85f;
            spill.color = new Color(.12f, .75f, .9f, Opening * .17f);
        }

        void OnDestroy()
        {
            if (door) Destroy(door);
            if (serviceView) Destroy(serviceView);
            if (officeView) Destroy(officeView);
        }
    }
}
