
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(IISTUPID.MenuMod), "II STUPID", "1.0.0", "II STUPID")]

namespace IISTUPID
{
    public class MenuMod : MelonMod
    {
        private bool open = true;
        private int tab = 0;
        private int theme = 0;

        private Rect window = new Rect(40, 40, 500, 400);

        private readonly string[] tabs =
        {
            "Movement",
            "Rig",
            "Cosmetics",
            "Platforms",
            "Settings"
        };

        private readonly string[] themes =
        {
            "Orange", "Purple", "Red",
            "Blue", "Green", "Pink",
            "Black", "White", "Galaxy"
        };

        private Color Background
        {
            get
            {
                switch (theme)
                {
                    case 1: return new Color(.82f,.68f,1f);
                    case 2: return new Color(1f,.7f,.7f);
                    case 3: return new Color(.68f,.83f,1f);
                    case 4: return new Color(.7f,1f,.72f);
                    case 5: return new Color(1f,.72f,.88f);
                    case 6: return new Color(.13f,.13f,.13f);
                    case 7: return new Color(.92f,.92f,.92f);
                    case 8: return new Color(.16f,.12f,.25f);
                    default: return new Color(1f,.68f,.35f);
                }
            }
        }

        private Color Accent
        {
            get
            {
                switch (theme)
                {
                    case 1: return new Color(.48f,.2f,.85f);
                    case 2: return Color.red;
                    case 3: return Color.blue;
                    case 4: return Color.green;
                    case 5: return new Color(.92f,.2f,.55f);
                    case 6: return Color.black;
                    case 7: return Color.gray;
                    case 8: return new Color(.55f,.3f,.95f);
                    default: return new Color(1f,.39f,.04f);
                }
            }
        }

        public override void OnUpdate()
        {
            if (Input.GetKeyDown(KeyCode.Insert))
                open = !open;
        }

        public override void OnGUI()
        {
            if (!open) return;

            GUI.backgroundColor = Background;
            window = GUI.Window(7331, window, DrawMenu, "");
        }

        private void DrawMenu(int id)
        {
            Color old = GUI.color;

            GUI.color = Background;
            GUI.DrawTexture(
                new Rect(0, 0, 500, 400),
                Texture2D.whiteTexture
            );

            GUI.color = Accent;
            GUI.DrawTexture(
                new Rect(0, 0, 500, 45),
                Texture2D.whiteTexture
            );

            GUI.color = Color.black;
            GUI.Label(new Rect(15, 12, 250, 25), "II STUPID");

            GUI.color = old;

            GUILayout.BeginArea(new Rect(10, 55, 130, 335));

            for (int i = 0; i < tabs.Length; i++)
            {
                GUI.backgroundColor = Accent;

                if (GUILayout.Button(tabs[i], GUILayout.Height(42)))
                    tab = i;

                GUILayout.Space(5);
            }

            GUILayout.EndArea();

            GUILayout.BeginArea(new Rect(150, 55, 335, 335));

            GUI.backgroundColor = Accent;

            GUILayout.Label(tabs[tab].ToUpper());

            if (tab == 0)
            {
                GUILayout.Label("Movement feature slots");
                GUILayout.Label("Long Arms / Fly / Speed / Jump");
            }
            else if (tab == 1)
            {
                GUILayout.Label("Rig customization");
                GUILayout.Label("Rig feature slots");
            }
            else if (tab == 2)
            {
                GUILayout.Label("Local cosmetic previews");
            }
            else if (tab == 3)
            {
                GUILayout.Label("Platform feature slots");
            }
            else if (tab == 4)
            {
                GUILayout.Label("SELECT THEME");

                for (int i = 0; i < themes.Length; i++)
                {
                    if (GUILayout.Button(themes[i],
                        GUILayout.Height(27)))
                    {
                        theme = i;
                    }
                }
            }

            GUILayout.EndArea();

            GUI.color = old;
            GUI.DragWindow(new Rect(0, 0, 500, 45));
        }
    }
}
