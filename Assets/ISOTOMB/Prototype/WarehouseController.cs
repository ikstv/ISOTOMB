using Isotomb.Core;
using UnityEngine;

namespace Isotomb.Prototype
{
    public sealed class WarehouseController : MonoBehaviour
    {
        RaidSession raid;
        bool ukrainian;
        string message = "";

        static readonly Color Background = new Color32(17, 21, 21, 255);
        static readonly Color Wall = new Color32(46, 53, 51, 255);
        static readonly Color Floor = new Color32(34, 45, 43, 255);
        static readonly Color Accent = new Color32(111, 228, 190, 255);
        static readonly Color Radiation = new Color32(102, 65, 25, 255);
        static readonly Color Warning = new Color32(249, 192, 107, 255);
        static readonly Color Npc = new Color32(233, 137, 114, 255);
        static readonly Color Ink = new Color32(228, 237, 232, 255);

        void Awake() => raid = new RaidSession(WarehouseFixture.Create());

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) Move(0, -1);
            else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) Move(1, 0);
            else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) Move(0, 1);
            else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) Move(-1, 0);
            else if (Input.GetKeyDown(KeyCode.Space)) EndPhase();
        }

        void Move(int dx, int dy)
        {
            var next = new Cell(raid.Player.X + dx, raid.Player.Y + dy);
            if (!raid.TryMove(next))
                message = raid.Ap == 0 ? "ap" : "blocked";
            else
                message = raid.Grid.TileAt(next) == Tile.Exit ? "exit"
                    : raid.Grid.TileAt(next) == Tile.Radiation ? "radiation" : "";
        }

        void EndPhase() { raid.EndPlayerPhase(); message = ""; }
        string Local(string english, string ukrainianText) => ukrainian ? ukrainianText : english;

        void OnGUI()
        {
            if (raid == null) return;
            var original = GUI.matrix;
            var scale = Mathf.Min(Screen.width / 720f, Screen.height / 660f);
            GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 720 * scale) / 2, (Screen.height - 660 * scale) / 2, 0),
                Quaternion.identity, new Vector3(scale, scale, 1));
            Box(new Rect(0, 0, 720, 660), Background);
            Label(new Rect(36, 22, 640, 43), "ISOTOMB", 34, Accent);
            Label(new Rect(36, 70, 640, 29), Local("WAREHOUSE  /  RETURN RAID", "СКЛАД  /  ПОВТОРНИЙ РЕЙД"), 19, Ink);
            Label(new Rect(36, 103, 648, 31), Local($"TURN {raid.Phase}   AP {raid.Ap}/2   EXPOSURE {raid.Exposure}",
                $"ХІД {raid.Phase}   ОД {raid.Ap}/2   ОПРОМІНЕННЯ {raid.Exposure}"), 19, Ink);
            if (GUI.Button(new Rect(620, 35, 64, 32), ukrainian ? "EN" : "УК")) ukrainian = !ukrainian;

            const int pitch = 61;
            for (int y = 0; y < raid.Grid.Height; y++)
            for (int x = 0; x < raid.Grid.Width; x++)
            {
                var cell = new Cell(x, y);
                var tile = raid.Grid.TileAt(cell);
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
                if (cell.Equals(raid.Grid.Npc)) { ink = Npc; mark = "NPC"; }
                if (cell.Equals(raid.Player)) { fill = new Color32(27, 99, 84, 255); ink = Accent; mark = Local("YOU", "ТИ"); }
                Box(rect, fill);
                Label(rect, mark, 13, ink, TextAnchor.MiddleCenter);
            }

            Label(new Rect(36, 520, 648, 30), message == "ap" ? Local("No AP. End the turn.", "Немає ОД. Заверши хід.")
                : message == "blocked" ? Local("Path blocked.", "Шлях заблоковано.")
                : message == "exit" ? Local("Exit reached. Extraction comes in a later stage.", "Вихід знайдено. Евакуація з’явиться пізніше.")
                : message == "radiation" ? Local("Radiation exposure +1.", "Опромінення +1.")
                : Local("Short: through RAD. Long: around the NPC.", "Коротко: через радіацію. Довше: повз NPC."), 17, Warning);

            if (GUI.Button(new Rect(36, 561, 48, 40), "←")) Move(-1, 0);
            if (GUI.Button(new Rect(88, 561, 48, 40), "↑")) Move(0, -1);
            if (GUI.Button(new Rect(140, 561, 48, 40), "↓")) Move(0, 1);
            if (GUI.Button(new Rect(192, 561, 48, 40), "→")) Move(1, 0);
            if (GUI.Button(new Rect(265, 561, 154, 40), Local("End turn", "Завершити хід"))) EndPhase();
            if (GUI.Button(new Rect(437, 561, 92, 40), Local("Restart", "Заново"))) AwakeAndClear();
            Label(new Rect(36, 610, 640, 30), Local("Move: arrows / WASD   ·   End turn: Space",
                "Рух: стрілки / WASD   ·   Кінець ходу: пробіл"), 16, Ink);
            GUI.matrix = original;
        }

        void AwakeAndClear() { Awake(); message = ""; }
        static void Box(Rect rect, Color color)
        {
            var old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = old;
        }
        static void Label(Rect rect, string text, int size, Color color, TextAnchor anchor = TextAnchor.MiddleLeft)
        {
            if (text.Length == 0) return;
            var style = new GUIStyle(GUI.skin.label) { fontSize = size, alignment = anchor };
            style.normal.textColor = color;
            GUI.Label(rect, text, style);
        }
    }
}
