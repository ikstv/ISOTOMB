using Isotomb.Core;
using UnityEngine;

namespace Isotomb.Prototype
{
    public sealed class WarehouseController : MonoBehaviour
    {
        RaidSession raid;
        bool ukrainian;
        string message = "";
        Font hudFont;
        GUIStyle buttonStyle;
        GUIStyle arrowStyle;

        static readonly Color Background = new Color32(17, 21, 21, 255);
        static readonly Color Wall = new Color32(46, 53, 51, 255);
        static readonly Color Floor = new Color32(34, 45, 43, 255);
        static readonly Color Accent = new Color32(111, 228, 190, 255);
        static readonly Color Radiation = new Color32(102, 65, 25, 255);
        static readonly Color Warning = new Color32(249, 192, 107, 255);
        static readonly Color Npc = new Color32(233, 137, 114, 255);
        static readonly Color Ink = new Color32(228, 237, 232, 255);

        void Awake()
        {
            hudFont = Resources.Load<Font>("ISOTOMB/DejaVuSans");
            AwakeAndClear();
        }

        public bool IsAtBase => raid != null && raid.IsAtBase;

        void Update()
        {
            if (IsAtBase)
            {
                if (Input.GetKeyDown(KeyCode.R)) RequestReturn();
                return;
            }
            if (Input.GetKeyDown(KeyCode.Return)) { RequestExtraction(); return; }
            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) RequestMove(0, -1);
            else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) RequestMove(1, 0);
            else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) RequestMove(0, 1);
            else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) RequestMove(-1, 0);
            else if (Input.GetKeyDown(KeyCode.Space)) EndPhase();
            else if (Input.GetKeyDown(KeyCode.E)) SearchBody();
            else if (Input.GetKeyDown(KeyCode.F)) TalkToNpc();
        }

        public bool RequestMove(int dx, int dy)
        {
            var next = new Cell(raid.Player.X + dx, raid.Player.Y + dy);
            bool moved = raid.TryMove(next);
            if (!moved)
                message = raid.Ap == 0 ? "ap" : "blocked";
            else
                message = raid.Grid.TileAt(next) == Tile.Exit ? "exit"
                    : raid.Grid.TileAt(next) == Tile.Radiation ? "radiation" : "";
            return moved;
        }

        public bool RequestExtraction()
        {
            if (raid.TryExtract()) { message = ""; return true; }
            message = "offexit";
            return false;
        }

        public bool RequestReturn()
        {
            if (!raid.ReturnToWarehouse()) return false;
            message = "";
            return true;
        }

        public void EndPhase()
        {
            raid.EndPlayerPhase();
            message = raid.GetVisibleView().SawNpcLootThisPhase ? "witness" : "";
        }

        void SearchBody()
        {
            if (!raid.CanInteractWith(Holder.Body)) { message = "reach"; return; }
            message = raid.TryTakeDatapadFrom(Holder.Body) ? "recovered" : "empty";
        }

        void TalkToNpc()
        {
            if (!raid.CanInteractWith(Holder.Npc)) { message = "reach"; return; }
            message = raid.TryTakeDatapadFrom(Holder.Npc) ? "recovered" : "nothing";
        }
        string Local(string english, string ukrainianText) => ukrainian ? ukrainianText : english;

        void OnGUI()
        {
            if (raid == null) return;
            buttonStyle ??= new GUIStyle(GUI.skin.button) { font = hudFont };
            arrowStyle ??= new GUIStyle(buttonStyle) { fontSize = 18 };
            var original = GUI.matrix;
            var scale = Mathf.Min(Screen.width / 720f, Screen.height / 710f);
            GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 720 * scale) / 2, (Screen.height - 710 * scale) / 2, 0),
                Quaternion.identity, new Vector3(scale, scale, 1));
            Box(new Rect(0, 0, 720, 710), Background);
            Label(new Rect(36, 22, 640, 43), "ISOTOMB", 34, Accent);
            Label(new Rect(36, 70, 640, 29), Local("WAREHOUSE  /  RETURN RAID", "СКЛАД  /  ПОВТОРНИЙ РЕЙД"), 19, Ink);
            Label(new Rect(36, 103, 648, 31), Local($"TURN {raid.Phase}   AP {raid.Ap}/2   EXPOSURE {raid.Exposure}",
                $"ХІД {raid.Phase}   ОД {raid.Ap}/2   ОПРОМІНЕННЯ {raid.Exposure}"), 19, Ink);
            if (Button(new Rect(620, 35, 64, 32), ukrainian ? "EN" : "УК")) ukrainian = !ukrainian;

            var view = raid.GetVisibleView();
            if (raid.IsAtBase)
            {
                DrawBase();
                GUI.matrix = original;
                return;
            }

            const int pitch = 61;
            for (int y = 0; y < view.Height; y++)
            for (int x = 0; x < view.Width; x++)
            {
                var cell = new Cell(x, y);
                var projected = view.At(cell);
                var tile = projected.Layout;
                var rect = new Rect(85 + x * pitch, 148 + y * pitch, pitch - 3, pitch - 3);
                string mark = "";
                Color ink = Ink;
                Color fill = tile == Tile.Wall ? Wall : Floor;
                switch (tile)
                {
                    case Tile.Exit: fill = new Color32(32, 78, 64, 255); mark = Local("EXIT", "ВИХІД"); ink = Accent; break;
                    case Tile.Radiation: fill = Radiation; mark = Local("RAD", "РАД"); ink = Warning; break;
                    case Tile.Body: mark = Local("BODY", "ТІЛО"); break;
                    case Tile.Container: mark = Local("BOX", "ЯЩИК"); break;
                }
                if (projected.HasNpc) { ink = Npc; mark = "NPC"; }
                if (cell.Equals(raid.Player)) { fill = new Color32(27, 99, 84, 255); ink = Accent; mark = Local("YOU", "ТИ"); }
                if (projected.Sight == Sight.Unseen) { fill = Background; mark = ""; }
                else if (projected.Sight == Sight.Remembered)
                {
                    fill = Color.Lerp(fill, Background, 0.52f);
                    ink = Color.Lerp(ink, Background, 0.30f);
                }
                Box(rect, fill);
                Label(rect, mark, 13, ink, TextAnchor.MiddleCenter);
            }

            Label(new Rect(36, 520, 648, 30), message == "ap" ? Local("No AP. End the turn.", "Немає ОД. Заверши хід.")
                : message == "blocked" ? Local("Path blocked.", "Шлях заблоковано.")
                : message == "witness" ? Local("You saw the NPC search the body.", "Ти бачиш, як NPC обшукав тіло.")
                : message == "recovered" ? Local("Tech Datapad recovered.", "Tech Datapad знайдено.")
                : message == "empty" ? Local("No Datapad on the body.", "На тілі немає Datapad.")
                : message == "nothing" ? Local("The NPC has no Datapad to hand over.", "NPC не має Datapad, щоб його віддати.")
                : message == "reach" ? Local("Move to an adjacent tile.", "Підійди до сусідньої клітинки.")
                : message == "exit" ? Local("Exit reached. Press Enter to extract.", "Вихід знайдено. Натисни Enter.")
                : message == "offexit" ? Local("Extraction requires the exit tile.", "Для евакуації стань на клітинку виходу.")
                : message == "radiation" ? Local("Radiation exposure +1.", "Опромінення +1.")
                : Local("Short: through RAD. Long: around the NPC.", "Коротко: через радіацію. Довше: повз NPC."), 17, Warning);

            if (Button(new Rect(36, 561, 48, 40), "←", arrowStyle)) RequestMove(-1, 0);
            if (Button(new Rect(88, 561, 48, 40), "↑", arrowStyle)) RequestMove(0, -1);
            if (Button(new Rect(140, 561, 48, 40), "↓", arrowStyle)) RequestMove(0, 1);
            if (Button(new Rect(192, 561, 48, 40), "→", arrowStyle)) RequestMove(1, 0);
            if (Button(new Rect(265, 561, 154, 40), Local("End turn", "Завершити хід"))) EndPhase();
            if (Button(new Rect(437, 561, 92, 40), Local("Restart", "Заново"))) AwakeAndClear();
            if (Button(new Rect(36, 613, 174, 38), Local("Search body [E]", "Обшукати тіло [E]"))) SearchBody();
            if (Button(new Rect(223, 613, 159, 38), Local("Talk to NPC [F]", "До NPC [F]"))) TalkToNpc();
            if (Button(new Rect(395, 613, 160, 38), Local("Extract [Enter]", "Вийти [Enter]"))) RequestExtraction();
            if (view.CarriesDatapad) Label(new Rect(560, 613, 135, 38), "DATAPAD", 15, Accent);
            Label(new Rect(36, 666, 640, 30), Local("Move: arrows / WASD   ·   End turn: Space",
                "Рух: стрілки / WASD   ·   Кінець ходу: пробіл"), 16, Ink);
            GUI.matrix = original;
        }

        void DrawBase()
        {
            Label(new Rect(36, 176, 648, 44), Local("BASE", "БАЗА"), 33, Accent);
            if (raid.IsTechnologyAvailable)
            {
                Label(new Rect(36, 238, 648, 34), Local("Tech Datapad delivered.", "Tech Datapad доставлено."), 23, Ink);
                Label(new Rect(36, 280, 648, 34), Local("Technology available to learn.", "Технологія доступна для вивчення."), 20, Ink);
                if (Button(new Rect(36, 350, 250, 42), Local("Restart prototype", "Почати прототип заново"))) AwakeAndClear();
            }
            else
            {
                Label(new Rect(36, 238, 648, 34), Local("Extracted without the Datapad.", "Евакуювався без Datapad."), 23, Ink);
                Label(new Rect(36, 280, 648, 34), Local("The warehouse is unchanged.", "Стан складу збережено."), 20, Ink);
                if (Button(new Rect(36, 350, 250, 42), Local("Return to warehouse [R]", "Повернутися на склад [R]"))) RequestReturn();
            }
        }

        void AwakeAndClear() { raid = WarehouseFixture.Start(); message = ""; }

        bool Button(Rect rect, string text, GUIStyle style = null) =>
            GUI.Button(rect, text, style ?? buttonStyle);
        static void Box(Rect rect, Color color)
        {
            var old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = old;
        }
        void Label(Rect rect, string text, int size, Color color, TextAnchor anchor = TextAnchor.MiddleLeft)
        {
            if (text.Length == 0) return;
            var style = new GUIStyle(GUI.skin.label) { font = hudFont, fontSize = size, alignment = anchor };
            style.normal.textColor = color;
            GUI.Label(rect, text, style);
        }
    }
}
