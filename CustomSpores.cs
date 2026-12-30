using Modding;
using UnityEngine;
using Satchel.BetterMenus;

namespace CustomSpores {
    public class CustomSpores: Mod, ICustomMenuMod, IGlobalSettings<SporeSettings> {
        new public string GetName() => "CustomSpores";
        public override string GetVersion() => "1.0.0.0";

        private Menu MenuRef;

        public static SporeSettings gs = new();
        public void OnLoadGlobal(SporeSettings s) => gs = s;
        public SporeSettings OnSaveGlobal() => gs;

        internal static readonly Color defaults = new(1, 0.9725f, 0, 1);
        
        public override void Initialize() {
            On.PlayMakerFSM.OnEnable += editFsm;
        }

        private void editFsm(On.PlayMakerFSM.orig_OnEnable orig, PlayMakerFSM self) {
            orig(self);
            if(self.gameObject.name.StartsWith("Knight Spore Cloud") && self.FsmName == "Control") {
                foreach(Transform child in self.transform) {
                    if(child.TryGetComponent(out ParticleSystem ps)) {
                        ParticleSystem.MainModule main = ps.main;
                        main.startColor = gs.Enabled ? new Color(gs.Red, gs.Green, gs.Blue, gs.Alpha) : defaults;
                    }
                }
            }
        }

        public MenuScreen GetMenuScreen(MenuScreen modListMenu, ModToggleDelegates? modtoggledelegates) {
            MenuRef ??= new Menu(
                name: "Custom Sporeshroom",
                elements: new Element[] {
                    new HorizontalOption(
                        name: "Enabled",
                        description: "",
                        values: [ "On\n", "Off\n" ],
                        applySetting: index => gs.Enabled = index == 0,
                        loadSetting: () => gs.Enabled ? 0 : 1
                    ),
                    new CustomSlider(
                        name: "Red",
                        storeValue: val => gs.Red = val,
                        loadValue: () => gs.Red,
                        minValue: 0,
                        maxValue: 1,
                        wholeNumbers: false,
                        Id: "CustomSporeR"
                    ),
                    new CustomSlider(
                        name: "Green",
                        storeValue: val => gs.Green = val,
                        loadValue: () => gs.Green,
                        minValue: 0,
                        maxValue: 1,
                        wholeNumbers: false,
                        Id: "CustomSporeG"
                    ),
                    new CustomSlider(
                        name: "Blue",
                        storeValue: val => gs.Blue = val,
                        loadValue: () => gs.Blue,
                        minValue: 0,
                        maxValue: 1,
                        wholeNumbers: false,
                        Id: "CustomSporeB"
                    ),
                    new CustomSlider(
                        name: "Alpha",
                        storeValue: val => gs.Alpha = val,
                        loadValue: () => gs.Alpha,
                        minValue: 0,
                        maxValue: 1,
                        wholeNumbers: false,
                        Id: "CustomSporeA"
                    ),
                    new TextPanel(""),
                    new MenuButton(
                        name: "Reset to defaults",
                        description: "",
                        submitAction: (Mbutton) => {
                            ((CustomSlider)MenuRef.Find("CustomSporeR")).value = defaults.r;
                            ((CustomSlider)MenuRef.Find("CustomSporeG")).value = defaults.g;
                            ((CustomSlider)MenuRef.Find("CustomSporeB")).value = defaults.b;
                            ((CustomSlider)MenuRef.Find("CustomSporeA")).value = defaults.a;
                            gs.Red = defaults.r;
                            gs.Green = defaults.g;
                            gs.Blue = defaults.b;
                            gs.Alpha = defaults.a;
                            MenuRef.Update();
                        }
                    )
                }
            );
            return MenuRef.GetMenuScreen(modListMenu);
        }

        public bool ToggleButtonInsideMenu { get; }
    }

    public class SporeSettings {
        public bool Enabled = true;
        public float Red = 1;
        public float Green = 0.9725f;
        public float Blue = 0;
        public float Alpha = 1;
    }
}