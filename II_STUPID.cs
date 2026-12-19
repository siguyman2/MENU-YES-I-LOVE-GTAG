using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(IISTUPID.MenuMod), "II STUPID", "1.0.0", "II STUPID")]
[assembly: MelonGame(null, null)]

namespace IISTUPID
{
    public class MenuMod : MelonMod
    {
        private bool menuOpen = true;
        private int selectedTab = 0;
        private int selectedTheme = 0;
        private Rect windowRect = new Rect(35, 35, 520, 390);

        private readonly string[] tabs =
        {
            "Movement", "Rig", "Cosmetics", "Platforms", "Settings"
        };

        private readonly string[] themes =
        {
            "Orange", "Purple", "Red", "Blue", "Green", "Pink", "Black", "White", "Galaxy"
        };

        private Color Background
        {
            get
            {
                switch (selectedTheme)
                {
                    case 1: return new Color(0.82f, 0.68f, 1f);
                    case 2: return new Color(1f, 0.70f, 0.70f);
                    case 3: return new Color(0.68f, 0.83f, 1f);
                    case 4: return new Color(0.70f, 1f, 0.72f);
                    case 5: return new Color(1f, 0.72f, 0.88f);
                    case 6: return new Color(0.13f, 0.13f, 0.13f);
                    case 7: return new Color(0.92f, 0.92f, 0.92f);
                    case 8: return new Color(0.16f, 0.12f, 0.25f);
                    default: return new Color(1f, 0.68f, 0.35f); // light orange
                }
            }
        }

        private Color Accent
        {
            get
            {
                switch (selectedTheme)
                {
                    case 1: return new Color(0.48f, 0.20f, 0.85f);
                    case 2: return new Color(0.82f, 0.12f, 0.16f);
                    case 3: return new Color(0.12f, 0.38f, 0.90f);
                    case 4: return new Color(0.12f, 0.55f, 0.22f);
                    case 5: return new Color(0.92f, 0.20f, 0.55f);
                    case 6: return new Color(0.02f, 0.02f, 0.02f);
                    case 7: return new Color(0.72f, 0.72f, 0.72f);
                    case 8: return new Color(0.55f, 0.30f, 0.95f);
                    default: return new Color(1f, 0.39f, 0.04f); // bright orange
                }
            }
        }

        public override void OnUpdate()
        {
            if (Input.GetKeyDown(KeyCode.Insert))
                menuOpen = !menuOpen;
        }

        public override void OnGUI()
        {
            if (!menuOpen) return;

            GUI.color = Color.white;
            windowRect = GUI.Window(7331, windowRect, DrawWindow, "");
        }

        private void DrawWindow(int id)
        {
            Color old = GUI.color;

            GUI.color = Background;
            GUI.DrawTexture(new Rect(0, 0, windowRect.width, windowRect.height), Texture2D.whiteTexture);

            GUI.color = Accent;
            GUI.DrawTexture(new Rect(0, 0, windowRect.width, 48), Texture2D.whiteTexture);

            GUI.color = selectedTheme == 6 || selectedTheme == 8 ? Color.white : Color.black;
            GUI.Label(new Rect(16, 12, 260, 28), "II STUPID");

            GUI.color = old;
            GUILayout.BeginArea(new Rect(12, 58, 125, windowRect.height - 70));
            for (int i = 0; i < tabs.Length; i++)
            {
                GUI.backgroundColor = Accent;
                if (GUILayout.Button(tabs[i], GUILayout.Height(38)))
                    selectedTab = i;
                GUILayout.Space(5);
            }
            GUILayout.EndArea();

            GUILayout.BeginArea(new Rect(150, 60, windowRect.width - 165, windowRect.height - 72));
            GUI.backgroundColor = Accent;

            if (selectedTab == 0)
            {
                GUILayout.Label("MOVEMENT");
                GUILayout.Label("Movement feature slots");
                GUILayout.Label("This starter build contains the menu UI only.");
            }
            else if (selectedTab == 1)
            {
                GUILayout.Label("RIG");
                GUILayout.Label("Rig customization feature slots");
            }
            else if (selectedTab == 2)
            {
                GUILayout.Label("COSMETICS");
                GUILayout.Label("Local cosmetic preview feature slot");
            }
            else if (selectedTab == 3)
            {
                GUILayout.Label("PLATFORMS");
                GUILayout.Label("Platform feature slots");
            }
            else
            {
                GUILayout.Label("SETTINGS");
                GUILayout.Label("SELECT THEME");
                for (int i = 0; i < themes.Length; i++)
                {
                    if (GUILayout.Button((selectedTheme == i ? "> " : "") + themes[i],
                        GUILayout.Height(27)))
                        selectedTheme = i;
                }
            }

            GUILayout.EndArea();

            GUI.DragWindow(new Rect(0, 0, windowRect.width, 48));
            GUI.backgroundColor = Color.white;
            GUI.color = old;
        }
    }
}
