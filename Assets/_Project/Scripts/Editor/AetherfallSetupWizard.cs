using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Aetherfall
{
    public static class AetherfallSetupWizard
    {
        private const string Root = "Assets/_Project/";
        private const string Menu = "Tools/Aetherfall/Setup Prototype";
        private static readonly string[] Scenes = { "MainMenu", "LevelSelect", "Stage01", "Stage02", "Stage03" };

        private static Material stone, slate, trim, road, gold, cyan, violet, light, dark, line;
        private static Material[] elements;
        private static Mesh crystal;
        private static Sprite healthFill;
        private static TMP_FontAsset font;
        private static GameObject wisp, sentinel, golem, archon, node, nexus, shot, audio;
        private static GameObject frost, ember, storm, enemyUI, floating, shatter, lightning;
        private static ReactionConfigSO reactions;

        [MenuItem(Menu, true)]
        private static bool Available() => !EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling;

        [MenuItem(Menu)]
        public static void Setup()
        {
            if (!Available() || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            // Tunggu font, shader dan pengaturan TMP selesai diimpor sebelum membuat Canvas.
            if (Resources.Load<TMP_Settings>("TMP Settings") == null)
            {
                var package = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(TMP_Settings).Assembly);
                string path = Path.Combine(package.resolvedPath, "Package Resources", "TMP Essential Resources.unitypackage");
                AssetDatabase.importPackageCompleted -= AfterImport;
                AssetDatabase.importPackageCompleted += AfterImport;
                UnityEditor.AssetPackage.Package.Import(path, false);
                return;
            }
            Generate();
        }

        private static void AfterImport(string package)
        {
            AssetDatabase.importPackageCompleted -= AfterImport;
            if (Resources.Load<TMP_Settings>("TMP Settings") == null) return;
            EditorApplication.delayCall += () =>
            {
                // TMP Essentials menyertakan metadata font lama. Simpan dengan versi Editor proyek.
                var importer = AssetImporter.GetAtPath("Assets/TextMesh Pro/Fonts/LiberationSans.ttf");
                if (importer != null)
                {
                    EditorUtility.SetDirty(importer);
                    importer.SaveAndReimport();
                }
                if (Available() && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) Generate();
            };
        }

        // Aset yang sudah ada dipertahankan agar penyesuaian di Inspector tidak hilang.
        private static void Generate()
        {
            var settings = TMP_Settings.LoadDefaultSettings();
            font = settings != null ? TMP_Settings.defaultFontAsset : null;
            if (font == null) throw new InvalidOperationException("Font TMP Essentials belum tersedia.");
            var build = new List<EditorBuildSettingsScene>();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateMaterials();
            CreatePrefabs();
            var stages = CreateWaves();

            for (int i = 0; i < Scenes.Length; i++)
            {
                string path = Root + "Scenes/" + Scenes[i] + ".unity";
                build.Add(new EditorBuildSettingsScene(path, true));
                if (File.Exists(path)) continue;

                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var canvas = SceneBase(i);
                if (i == 0) MainMenu(canvas);
                else if (i == 1) LevelSelect(canvas);
                else Stage(canvas, i - 1, stages[i - 2]);
                if (!EditorSceneManager.SaveScene(scene, path))
                    throw new IOException("Gagal menyimpan " + path);
            }

            build.AddRange(EditorBuildSettings.scenes.Where(old => build.All(s => s.path != old.path)));
            EditorBuildSettings.scenes = build.ToArray();
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(build[0].path);
            Debug.Log("Aetherfall siap dimainkan. Buka MainMenu dan tekan Play.");
        }

        private static T Asset<T>(string file, Func<T> create) where T : Object
        {
            string path = Root + file + ".asset";
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;
            var value = create();
            AssetDatabase.CreateAsset(value, path);
            return value;
        }

        private static GameObject Prefab(string file, Action<GameObject> configure, bool ui = false)
        {
            string path = Root + "Prefabs/" + file + ".prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;
            string name = Path.GetFileName(file);
            var root = ui ? new GameObject(name, typeof(RectTransform)) : new GameObject(name);
            try
            {
                configure(root);
                return PrefabUtility.SaveAsPrefabAsset(root, path) ?? throw new IOException("Gagal membuat " + path);
            }
            finally { Object.DestroyImmediate(root); }
        }

        private static GameObject Place(GameObject prefab, Vector3 position, Transform parent = null)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.transform.SetParent(parent, false);
            instance.transform.position = position;
            return instance;
        }

        // Urutan parameter tiap baris: stage, wave, Sentinel, Wisp, Golem, interval, bonus,
        // lalu HP bos, kerusakan Nexus, jumlah panggilan dan interval Surge.
        private static WaveDataSO[][] CreateWaves() => new[]
        {
            new[]
            {
                Wave(1, 1, 6, 0, 0, 1.6f, 30),
                Wave(1, 2, 6, 5, 0, 1.3f, 35),
                Wave(1, 3, 6, 4, 2, 1.2f, 40),
                Wave(1, 4, 8, 8, 3, 0.85f, 50, health: 170, mixed: true),
                Wave(1, 5, 6, 6, 2, 0.75f, 0, 4400, 5, 3, 8, health: 205, mixed: true)
            },
            new[]
            {
                Wave(2, 1, 8, 6, 0, 1.3f, 40),
                Wave(2, 2, 10, 10, 1, 1.1f, 45, health: 120),
                Wave(2, 3, 10, 8, 3, 0.95f, 55, health: 145),
                Wave(2, 4, 12, 14, 4, 0.85f, 65, health: 180, mixed: true),
                Wave(2, 5, 10, 12, 4, 0.8f, 0, 5600, 5, 4, 7, health: 215, mixed: true)
            },
            new[]
            {
                Wave(3, 1, 10, 8, 0, 1.2f, 45),
                Wave(3, 2, 12, 12, 2, 1f, 55, health: 130),
                Wave(3, 3, 12, 12, 4, 0.9f, 65, health: 165),
                Wave(3, 4, 8, 10, 3, 0.84f, 90, 6000, 5, 4, 7, health: 200, speed: 105),
                Wave(3, 5, 16, 18, 4, 0.72f, 80, health: 270, speed: 115, mixed: true),
                Wave(3, 6, 14, 16, 6, 0.63f, 90, health: 330, speed: 125, mixed: true),
                Wave(3, 7, 12, 16, 5, 0.55f, 0, 9200, 8, 5, 6, health: 390, speed: 130, mixed: true)
            }
        };

        private static WaveDataSO Wave(int stage, int number, int guards, int wisps, int golems,
            float interval, int bonus, int hp = 0, int damage = 0, int summons = 0, float surge = 0,
            int health = 100, int speed = 100, bool mixed = false)
        {
            return Asset($"Data/Waves/Stage{stage:00}_Wave{number:00}", () =>
            {
                var wave = ScriptableObject.CreateInstance<WaveDataSO>();
                var groups = new List<WaveDataSO.EnemyGroup>();
                void Group(GameObject prefab, int count)
                {
                    if (count > 0) groups.Add(new WaveDataSO.EnemyGroup { prefab = prefab, count = count });
                }
                if (mixed)
                {
                    // Wisp mengejar barisan awal. Grup Golem berikutnya mendahului Wisp terakhir.
                    Group(golem, golems / 2);
                    Group(sentinel, guards / 2);
                    Group(wisp, wisps / 2);
                    Group(sentinel, guards - guards / 2);
                    Group(golem, golems - golems / 2);
                    Group(wisp, wisps - wisps / 2);
                }
                else
                {
                    Group(sentinel, guards);
                    Group(wisp, wisps);
                    Group(golem, golems);
                }
                wave.groups = groups.ToArray();
                wave.spawnInterval = interval;
                wave.manaBonus = bonus;
                wave.enemyHealthPercent = health;
                wave.enemySpeedPercent = speed;
                if (hp > 0)
                    wave.boss = new WaveDataSO.BossConfig
                    {
                        prefab = archon, maxHealth = hp, nexusDamage = damage, spawnDelay = 2.5f,
                        summonPrefab = wisp, summonCount = summons, surgeInterval = surge
                    };
                return wave;
            });
        }

        private static Color Hex(string rgb)
        {
            ColorUtility.TryParseHtmlString("#" + rgb, out var color);
            return color;
        }

        private static Material MaterialFor(string name, Color color, bool glow = false)
        {
            string path = Root + "Art/Models/" + name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat != null) return mat;
            mat = new Material(Shader.Find("Standard")) { color = color };
            mat.SetFloat("_Glossiness", 0.18f);
            if (glow)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color * 0.65f);
            }
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        private static void CreateMaterials()
        {
            // Sprite polos tanpa tepi transparan agar panjang bar sama dengan persentase HP.
            var white = Asset("Art/UI/White", () =>
            {
                var texture = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                texture.SetPixels(Enumerable.Repeat(Color.white, 16).ToArray());
                texture.Apply();
                return texture;
            });
            healthFill = Asset("Art/UI/HealthFill", () =>
                Sprite.Create(white, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect));

            dark = MaterialFor("Basalt", Hex("1D2241"));
            stone = MaterialFor("Stone", Hex("3A4667"));
            slate = MaterialFor("Slate", Hex("536788"));
            trim = MaterialFor("Brass", Hex("C28A51"));
            road = MaterialFor("Path", Hex("C3A080"));
            light = MaterialFor("Ivory", Hex("F4E4C4"));
            gold = MaterialFor("Amber", Hex("FFC557"), true);
            cyan = MaterialFor("Aether", Hex("3DEADB"), true);
            violet = MaterialFor("Rift", Hex("FF386D"), true);
            elements = new[] { dark, MaterialFor("Frost", ElementType.Frost.GetColor(), true),
                MaterialFor("Ember", ElementType.Ember.GetColor(), true),
                MaterialFor("Storm", ElementType.Storm.GetColor(), true) };

            const string linePath = Root + "Art/Models/Glow.mat";
            line = AssetDatabase.LoadAssetAtPath<Material>(linePath);
            if (line == null)
            {
                line = new Material(Shader.Find("Sprites/Default"));
                AssetDatabase.CreateAsset(line, linePath);
            }

            // Muka terpisah agar kristal memiliki sisi tegas saat disinari.
            crystal = Asset("Art/Models/Crystal", () =>
            {
                var mesh = new Mesh();
                var vertices = new List<Vector3>();
                Vector3 Edge(int i) => Quaternion.Euler(0, -60 * i, 0) * Vector3.right * 0.5f;
                for (int i = 0; i < 6; i++)
                {
                    var a = Edge(i);
                    var b = Edge(i + 1);
                    vertices.AddRange(new[] { Vector3.up * 0.5f, b, a, Vector3.down * 0.5f, a, b });
                }
                mesh.SetVertices(vertices);
                mesh.triangles = Enumerable.Range(0, vertices.Count).ToArray();
                mesh.RecalculateNormals();
                return mesh;
            });
        }

        private static Transform Child(Transform parent, string name, Vector3 position = default)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = position;
            return t;
        }

        private static Transform Shape(Transform parent, Material mat, Vector3 offset, Vector3 size,
            PrimitiveType type = PrimitiveType.Cube, float angle = 0)
        {
            var obj = GameObject.CreatePrimitive(type);
            Object.DestroyImmediate(obj.GetComponent<Collider>());
            obj.name = mat.name;
            obj.GetComponent<Renderer>().sharedMaterial = mat;
            var t = obj.transform;
            t.SetParent(parent, false);
            t.localPosition = offset;
            t.localScale = size;
            t.localRotation = Quaternion.Euler(0, angle, 0);
            return t;
        }

        private static void Disc(Transform parent, Material mat, float y, float diameter, float height) =>
            Shape(parent, mat, Vector3.up * y, new(diameter, height / 2, diameter), PrimitiveType.Cylinder);

        private static Transform Gem(Transform parent, Material mat, Vector3 offset, float width, float height)
        {
            var gem = Child(parent, "Crystal", offset);
            gem.gameObject.AddComponent<MeshFilter>().sharedMesh = crystal;
            gem.gameObject.AddComponent<MeshRenderer>().sharedMaterial = mat;
            gem.localScale = new Vector3(width, height, width);
            return gem;
        }

        private static LineRenderer Line(GameObject obj, Color color, float width)
        {
            var renderer = obj.AddComponent<LineRenderer>();
            renderer.sharedMaterial = line;
            renderer.startColor = renderer.endColor = color;
            renderer.widthMultiplier = width;
            renderer.positionCount = 0;
            return renderer;
        }

        private static void Kinematic(GameObject obj, float radius)
        {
            var body = obj.GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            var sphere = obj.GetComponent<SphereCollider>();
            sphere.isTrigger = true;
            sphere.radius = radius;
        }

        private static GameObject Tower<T>(string name, ElementType type) where T : BaseTower
        {
            var data = Asset("Data/Towers/" + name, () =>
            {
                var value = ScriptableObject.CreateInstance<TowerDataSO>();
                value.element = type;
                value.ApplyDefaults();
                return value;
            });
            return Prefab("Towers/" + name, root =>
            {
                var tower = root.AddComponent<T>();
                tower.data = data;
                Kinematic(root, data.level1.range);
                var model = Child(root.transform, "Visual");
                var color = elements[(int)type];
                Disc(model, dark, 0.25f, 1.36f, 0.5f);
                Disc(model, color, 0.52f, 1.28f, 0.08f);
                float height = type == ElementType.Ember ? 0.45f : type == ElementType.Frost ? 0.8f : 1.15f;
                Shape(model, slate, Vector3.up * (0.56f + height / 2), new(0.78f, height, 0.78f), angle: 45);
                var head = tower.turret = Child(model, "Turret", Vector3.up * (height + 0.6f));
                Disc(head, trim, 0, 1.18f, 0.2f);
                Shape(head, dark, new(0, 0.28f, 0.38f), new(0.46f, 0.44f, 1.08f));
                Shape(head, color, new(0, 0.28f, 0.87f), new(0.5f, 0.48f, 0.16f));
                Gem(head, color, Vector3.up * 0.57f, 0.92f, height + 0.48f);
                tower.muzzle = Child(head, "Muzzle", new(0, 0.28f, 1));
            });
        }

        private static GameObject Foe<T>(string name, Enemy.Kind kind, float scale, Material accent) where T : Enemy
        {
            return Prefab("Enemies/" + name, root =>
            {
                var enemy = root.AddComponent<T>();
                enemy.kind = kind;
                var sphere = root.GetComponent<SphereCollider>();
                sphere.isTrigger = true;
                sphere.radius = 0.37f * scale;
                sphere.center = Vector3.up * 0.42f * scale;
                var model = Child(root.transform, "Visual");
                model.localScale = Vector3.one * scale;
                if (kind == Enemy.Kind.VoidWisp)
                {
                    Gem(model, accent, Vector3.up * 0.65f, 0.95f, 1.25f);
                    Gem(model, light, new(0, 0.66f, 0.38f), 0.27f, 0.4f);
                    return;
                }
                Shape(model, dark, new(0, 0.49f, 0), new(0.68f, 0.98f, 0.66f));
                Shape(model, stone, new(0, 1.04f, 0), new(0.78f, 0.58f, 0.76f));
                Shape(model, accent, new(0, 1.06f, 0), new(0.8f, 0.15f, 0.78f));
                for (int side = -1; side <= 1; side += 2)
                {
                    Shape(model, accent, new(side * 0.48f, 0.7f, 0), new(0.32f, 0.48f, 0.65f));
                    if (enemy is BossEnemy)
                        Gem(model, gold, new(side * 0.38f, 1.46f, 0), 0.32f, 0.86f);
                }
            });
        }

        private static void CreatePrefabs()
        {
            reactions = Asset("Data/Reactions/ReactionConfig", () => ScriptableObject.CreateInstance<ReactionConfigSO>());
            audio = Prefab("Environment/AudioManager", root => root.AddComponent<AudioManager>());
            frost = Tower<FrostSpireTower>("FrostSpire", ElementType.Frost);
            ember = Tower<EmberMortarTower>("EmberMortar", ElementType.Ember);
            storm = Tower<StormObeliskTower>("StormObelisk", ElementType.Storm);
            wisp = Foe<Enemy>("VoidWisp", Enemy.Kind.VoidWisp, 0.76f, elements[3]);
            sentinel = Foe<Enemy>("CorruptedSentinel", Enemy.Kind.CorruptedSentinel, 0.87f, violet);
            golem = Foe<Enemy>("ObsidianGolem", Enemy.Kind.ObsidianGolem, 1.17f, elements[1]);
            archon = Foe<BossEnemy>("AbyssalArchon", Enemy.Kind.ObsidianGolem, 1.35f, violet);
            shot = Prefab("Projectiles/Projectile", root =>
            {
                root.AddComponent<Projectile>();
                var hit = root.GetComponent<SphereCollider>();
                hit.isTrigger = true;
                hit.radius = 0.13f;
                Shape(Child(root.transform, "Visual"), light, Vector3.zero, new(0.26f, 0.26f, 0.42f), PrimitiveType.Sphere);
            });
            nexus = Prefab("Environment/AetherNexus", root =>
            {
                root.AddComponent<Nexus>();
                Kinematic(root, 0.65f);
                var model = Child(root.transform, "Visual");
                Disc(model, dark, 0.18f, 2.2f, 0.6f);
                Disc(model, trim, 0.5f, 2, 0.15f);
                Disc(model, cyan, 0.6f, 1.56f, 0.09f);
                Gem(model, cyan, new(0, 1.94f, 0), 1.6f, 2.5f);
                for (int i = 0; i < 4; i++)
                    Gem(model, gold, Quaternion.Euler(0, 90 * i, 0) * new Vector3(1, 1.16f, 0), 0.32f, 1.1f);
            });
            node = Prefab("Environment/BuildNode", root =>
            {
                var slot = root.AddComponent<BuildNode>();
                var box = root.GetComponent<BoxCollider>();
                box.size = new(1.9f, 0.6f, 1.9f);
                box.center = Vector3.up * 0.13f;
                slot.frostPrefab = frost.GetComponent<FrostSpireTower>();
                slot.emberPrefab = ember.GetComponent<EmberMortarTower>();
                slot.stormPrefab = storm.GetComponent<StormObeliskTower>();
                slot.rangeIndicator = Line(Child(root.transform, "Range").gameObject, Hex("71F9ED"), 0.067f);
                slot.rangeIndicator.enabled = false;
                var model = Child(root.transform, "Visual");
                Disc(model, trim, -0.09f, 1.97f, 0.18f);
                Disc(model, dark, 0, 1.75f, 0.04f);
                Shape(model, gold, new(0, 0.03f, 0), new(0.85f, 0.02f, 0.17f));
                Shape(model, gold, new(0, 0.03f, 0), new(0.17f, 0.02f, 0.85f));
            });
            lightning = Prefab("Projectiles/Lightning", root => Line(root, Hex("DBACFF"), 0.12f));
            shatter = Prefab("Projectiles/Shatter", root =>
            {
                var burst = root.AddComponent<ParticleSystem>();
                burst.Stop();
                var main = burst.main;
                main.loop = main.playOnAwake = false;
                main.duration = 0.2f;
                main.startLifetime = 0.36f;
                main.startColor = Hex("92EAFF");
                main.startSize = 0.15f;
                var emission = burst.emission;
                emission.rateOverTime = 0;
                emission.SetBursts(new[] { new ParticleSystem.Burst(0, 20) });
                var shape = burst.shape;
                shape.shapeType = ParticleSystemShapeType.Sphere;
                shape.radius = 0.15f;
                root.GetComponent<ParticleSystemRenderer>().sharedMaterial = line;
            });
            enemyUI = Prefab("UI/EnemyWorldUI", EnemyBar, true);
            floating = Prefab("UI/FloatingText", Floating, true);
        }

        private static RectTransform SceneBase(int index)
        {
            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
            camera.tag = "MainCamera";
            camera.orthographic = true;
            camera.orthographicSize = index == 0 ? 7.6f : 9.8f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Hex("10152C");
            camera.transform.rotation = Quaternion.Euler(index == 0 ? 24 : 55, 0, 0);
            camera.transform.position = -camera.transform.forward * 40;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = Hex("A7B1DC");
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(46, -32, 0);
            sun.intensity = 1.15f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.6f;
            Place(audio, Vector3.zero);
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            var canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            return (RectTransform)canvas.transform;
        }

        // Titik di bidang XZ. Total panjang lintasan berturut-turut 32, 36 dan 44 unit.
        private static Vector3 P(float x, float z) => new(x, 0, z);

        private static void Stage(RectTransform canvas, int stage, WaveDataSO[] waves)
        {
            Vector3[] path = stage switch
            {
                1 => new[] { P(-11,0), P(-6,0), P(-6,3), P(1,3), P(1,-2), P(7,-2), P(7,0), P(11,0) },
                2 => new[] { P(-11,0), P(-7,0), P(-7,-3.5f), P(0,-3.5f), P(0,3.5f), P(7,3.5f), P(7,0), P(11,0) },
                _ => new[] { P(-11,0), P(-9,0), P(-9,3), P(-4,3), P(-4,-3), P(1,-3),
                    P(1,2.5f), P(6,2.5f), P(6,-2.5f), P(9,-2.5f), P(9,0), P(11,0) }
            };
            Vector3[] slots = stage switch
            {
                1 => new[] { P(-8,2.4f), P(-4,0), P(-2.6f,5.1f), P(-1.3f,-2.6f),
                    P(3.3f,1.3f), P(4,-4.1f), P(6.2f,3), P(9,-2.4f) },
                2 => new[] { P(-9,-3), P(-4.7f,-1), P(-2.2f,-1), P(2.4f,-2.4f),
                    P(-2.2f,2.9f), P(3.2f,1.4f), P(9,2.6f) },
                _ => new[] { P(-7,0.4f), P(-6.7f,-3.2f), P(-2,1.8f), P(-1.4f,-1),
                    P(3.5f,0.3f), P(3.5f,-3.2f), P(6,4.6f), P(8,1.9f), P(10.5f,-4) }
            };
            Board(stage, path);
            var systems = new GameObject("Stage Systems");
            var game = systems.AddComponent<GameManager>();
            game.stage = stage;
            game.economy = systems.AddComponent<EconomyManager>();
            game.nexus = Place(nexus, path[^1]).GetComponent<Nexus>();
            var pool = systems.AddComponent<ObjectPool>();
            pool.prefab = shot;
            var spawner = game.spawner = systems.AddComponent<WaveSpawner>();
            spawner.path = new GameObject("Route").AddComponent<WaypointPath>();
            spawner.path.points = path.Select((pos, i) => Child(spawner.path.transform, $"Point {i:00}", pos)).ToArray();
            spawner.waves = waves;
            spawner.reactions = reactions;
            spawner.shatterPrefab = shatter.GetComponent<ParticleSystem>();
            spawner.lightningPrefab = lightning.GetComponent<LineRenderer>();
            var nodes = Child(null, "Build Nodes");
            foreach (var pos in slots)
            {
                var slot = Place(node, pos, nodes).GetComponent<BuildNode>();
                slot.game = game;
                slot.projectilePool = pool;
                PrefabUtility.RecordPrefabInstancePropertyModifications(slot);
            }
            GameplayUI(canvas, game);
        }

        private static void Board(int stage, Vector3[] path)
        {
            var board = Child(null, "Courtyard");
            var floor = stage == 1 ? stone : stage == 2 ? slate : dark;
            var glow = elements[stage];
            Shape(board, dark, new(0, -1, 0), new(27.6f, 1, 14.8f));
            Shape(board, trim, new(0, -0.54f, 0), new(27.8f, 0.16f, 15));
            Shape(board, floor, new(0, -0.33f, 0), new(27.6f, 0.33f, 14.8f));
            // Jalur batu dari gerbang merah ke kristal Nexus.
            var tiles = Child(board, "Path");
            for (int i = 1; i < path.Length; i++)
            {
                var delta = path[i] - path[i - 1];
                int count = Mathf.RoundToInt(delta.magnitude);
                for (int j = 0; j < count; j++)
                {
                    var pos = path[i - 1] + delta * j / count;
                    Shape(tiles, road, pos - Vector3.up * 0.1f, new(1.02f, 0.14f, 1.02f));
                    if (j % 3 != 1) continue;
                    var arrow = Child(tiles, "Direction", pos);
                    arrow.rotation = Quaternion.LookRotation(delta);
                    foreach (int side in new[] { -1, 1 })
                        Shape(arrow, trim, new(0.13f * side, -0.02f, 0), new(0.11f, 0.02f, 0.48f), angle: -44 * side);
                }
            }
            var gate = Child(board, "Rift", path[0]);
            Disc(gate, dark, -0.09f, 2, 0.2f);
            Disc(gate, violet, 0.025f, 1.6f, 0.04f);
            for (int side = -1; side <= 1; side += 2)
            {
                Gem(gate, violet, new(-0.55f, 0.92f, side * 0.68f), 0.55f, 2.2f);
                for (int i = -2; i <= 2; i++)
                {
                    var plinth = Child(board, "Pillar", P(side * 13, i * 3.2f));
                    Shape(plinth, dark, new(0, 0.36f, 0), new(1, 1.1f, 1));
                    Shape(plinth, trim, new(0, 0.92f, 0), new(1.1f, 0.18f, 1.1f));
                    Gem(plinth, glow, new(0, 1.45f, 0), 0.6f, 1.1f);
                }
                for (int i = -5; i <= 5; i++)
                    Shape(board, floor == dark ? stone : dark, new(i * 2.24f, 0, side * 7.03f), new(2.18f, 0.63f, 0.75f));
            }
        }

        // Semua ukuran UI layar memakai koordinat referensi 1920 x 1080.
        private static readonly Color Ink = Hex("10162C"), Panel = Hex("1D2B47"), ButtonColor = Hex("324769"),
            White = Hex("F4F6FF"), Mint = Hex("72E5DA"), Gold = Hex("FFD082"), Muted = Hex("B9CBE2");

        private static RectTransform Rect(Transform parent, string name, float x, float y, float width, float height)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.sizeDelta = new(width, height);
            rect.anchoredPosition = new(x, y);
            return rect;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = rect.anchoredPosition = Vector2.zero;
        }

        private static RectTransform Anchor(Transform parent, string name, float x, float y)
        {
            var rect = Rect(parent, name, 0, 0, 0, 0);
            rect.anchorMin = rect.anchorMax = new(x, y);
            return rect;
        }

        private static Image Box(Transform parent, string name, float x, float y, float w, float h, Color color)
        {
            var img = Rect(parent, name, x, y, w, h).gameObject.AddComponent<Image>();
            img.color = color;
            return img;
        }

        private static Image Bar(Transform parent, float x, float y, float w, float h, Color color)
        {
            var bg = Box(parent, "Track", x, y, w, h, Ink);
            var fill = Box(bg.transform, "Fill", 0, 0, w, h, color);
            fill.sprite = healthFill;
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            return fill;
        }

        private static TMP_Text Text(Transform parent, string value, float x, float y, float w, float h,
            float size = 30, Color? color = null, bool bold = false)
        {
            var label = Rect(parent, value.Length > 0 ? value.Replace('/', '-') : "Value", x, y, w, h).gameObject.AddComponent<TextMeshProUGUI>();
            label.font = font;
            label.text = value;
            label.fontSize = label.fontSizeMax = size;
            label.fontSizeMin = size * 0.78f;
            label.enableAutoSizing = true;
            label.color = color ?? White;
            label.alignment = TextAlignmentOptions.Center;
            label.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            label.raycastTarget = false;
            return label;
        }

        private static Button Btn(Transform parent, string caption, float x, float y, float width = 350,
            float height = 72, bool primary = false, float size = 30)
        {
            var plate = Box(parent, caption, x, y, width, height, primary ? Gold : ButtonColor);
            var button = plate.gameObject.AddComponent<Button>();
            button.targetGraphic = plate;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            var colors = button.colors;
            colors.normalColor = new Color(0.92f, 0.92f, 0.92f);
            colors.highlightedColor = Color.white;
            colors.pressedColor = new Color(0.69f, 0.74f, 0.82f);
            colors.disabledColor = new Color(0.48f, 0.5f, 0.6f, 0.75f);
            button.colors = colors;
            Text(plate.transform, caption, 0, 0, width - 20, height - 6, size, primary ? Ink : White, true);
            return button;
        }

        private static GameObject Modal(Transform parent, string name, float width, float height, out RectTransform card)
        {
            var shade = Box(parent, name, 0, 0, 0, 0, Hex("080E20F5"));
            Stretch(shade.rectTransform);
            card = Box(shade.transform, "Panel", 0, 0, width, height, Panel).rectTransform;
            Box(card, "Trim", 0, height / 2 - 3, width, 6, Gold);
            shade.gameObject.SetActive(false);
            return shade.gameObject;
        }

        private static void WorldCanvas(GameObject obj)
        {
            obj.AddComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            var rect = (RectTransform)obj.transform;
            rect.sizeDelta = new(300, 80);
            rect.localScale = Vector3.one * 0.009f;
        }

        private static void EnemyBar(GameObject obj)
        {
            WorldCanvas(obj);
            obj.transform.localPosition = new(0, 1.92f, 0);
            var ui = obj.AddComponent<EnemyWorldUI>();
            ui.healthPanel = Rect(obj.transform, "Health", 0, 0, 164, 19).gameObject;
            ui.healthBar = Bar(ui.healthPanel.transform, 0, 0, 154, 16, Hex("FF697B"));
            ui.aura = Box(obj.transform, "Aura", 0, 39, 30, 30, White);
            ui.aura.transform.localRotation = Quaternion.Euler(0, 0, 45);
        }

        private static void Floating(GameObject obj)
        {
            WorldCanvas(obj);
            obj.AddComponent<FloatingText>().label = Text(obj.transform, "", 0, 0, 520, 100, 48, White, true);
        }

        private static void MainMenu(RectTransform canvas)
        {
            // Diorama dari prefab yang juga dipakai saat bermain.
            var island = Child(null, "Floating Sanctum", new(5.85f, -1.1f, 0));
            Disc(island, dark, -0.88f, 10.8f, 1.6f);
            Disc(island, trim, -0.28f, 11.55f, 0.23f);
            Disc(island, stone, -0.1f, 11.8f, 0.32f);
            Disc(island, slate, 0.08f, 9.6f, 0.1f);
            Disc(island, dark, 0.17f, 7.6f, 0.13f);
            for (int i = 0; i < 12; i++)
            {
                var radial = Quaternion.Euler(0, 30 * i, 0) * Vector3.forward;
                Gem(island, i % 2 == 0 ? stone : dark, radial * 3.9f - Vector3.up * 2.3f, 3.8f, 3.1f + i % 4 * 0.45f);
                Shape(island, trim, radial * 5.28f + Vector3.up * 0.1f, new(0.46f, 0.14f, 0.46f), angle: 30 * i + 45);
            }
            var center = Place(nexus, island.position + new Vector3(0, 0.28f, 0.75f), island);
            center.transform.localScale = Vector3.one * 1.92f;
            int index = 0;
            foreach (var tower in new[] { frost, ember, storm })
            {
                var pos = new Vector3((index - 1) * 3.8f, 0.16f, index == 1 ? -4 : -1.3f);
                var display = Place(tower, island.position + pos, island);
                display.transform.localRotation = Quaternion.Euler(0, 145 + index * 35, 0);
                index++;
            }
            for (int i = 0; i < 24; i++)
            {
                float angle = i * 2.4f;
                float radius = 6.4f + (i % 5) * 0.7f;
                Gem(island, i % 3 == 0 ? gold : cyan, new(Mathf.Sin(angle) * radius,
                    Mathf.Cos(angle) * radius * 0.75f, 3), 0.07f + 0.04f * (i % 3), 0.26f);
            }

            var menu = canvas.gameObject.AddComponent<MainMenuUI>();
            var area = Anchor(canvas, "Menu", 0.267f, 0.5f);
            Box(area, "Rule", 0, 329, 224, 3, Gold);
            Box(area, "Diamond", 0, 329, 21, 21, Gold).transform.localRotation = Quaternion.Euler(0, 0, 45);
            menu.title = Text(area, "Aetherfall", 0, 215, 838, 148, 123, White, true);
            menu.title.fontStyle |= FontStyles.SmallCaps;
            menu.tagline = Text(area, "Combine Elements. Hold the Nexus.", 0, 106, 736, 65, 34, Mint);
            menu.play = Btn(area, "Play", 0, -37, 510, 88, true, 38);
            menu.guide = Btn(area, GuideUI.MenuLabel, -133, -143, 244, 77);
            menu.settings = Btn(area, "Settings", 133, -143, 244, 77);
            menu.quit = Btn(area, "Quit", 0, -247, 510, 70);
            menu.quit.targetGraphic.color = Panel;
            menu.guidePanel = Guide(canvas);
            menu.settingsPanel = Settings(canvas);
        }

        private static void LevelSelect(RectTransform canvas)
        {
            var ui = canvas.gameObject.AddComponent<LevelSelectUI>();
            Text(canvas, "Select a stage", -414, 358, 690, 110, 72, White, true);
            ui.totalStars = Text(canvas, "Stars  0 / 9", 537, 358, 410, 90, 42, Gold, true);
            string[] names = { "Outer Courtyard", "Inner Sanctum", "Abyssal Core" };
            for (int i = 0; i < 3; i++)
            {
                var card = ui.cards[i];
                var plate = Box(canvas, names[i], (i - 1) * 514, -12, 474, 574, Panel).rectTransform;
                Color accent = i == 0 ? Mint : i == 1 ? Gold : Hex("CA9BFF");
                Box(plate, "Trim", 0, 283, 474, 8, accent);
                var badge = Box(plate, "Crest", 0, 166, 88, 88, accent);
                badge.transform.localRotation = Quaternion.Euler(0, 0, 45);
                Text(plate, new string('I', i + 1), 0, 166, 108, 74, 42, Ink, true);
                card.title = Text(plate, names[i], 0, 54, 457, 74, 44, White, true);
                card.waves = Text(plate, i == 2 ? "7 waves" : "5 waves", 0, -8, 410, 49, 30, Muted);
                card.stars = Text(plate, "Stars", 0, -71, 410, 53, 32, Gold);
                card.highScore = Text(plate, "High Score", 0, -122, 420, 56, 30, Muted);
                card.play = Btn(plate, "Play", 0, -205, 368, 76, true);
            }
            ui.back = Btn(canvas, "Back", 0, -391, 274);
        }

        private static GuideUI Guide(RectTransform canvas)
        {
            var ui = Modal(canvas, "Guide", 1520, 900, out var card).AddComponent<GuideUI>();
            TMP_Text Column(string label, float x, float y, float height, bool heading = false)
            {
                var text = Text(card, label, x, y, 688, height, heading ? 35 : 28, heading ? Mint : White, heading);
                text.alignment = TextAlignmentOptions.TopLeft;
                return text;
            }

            Column("Reaksi elemen", 364, 31, 50, true);
            ui.reactions = Column("", 364, -158, 324);
            ui.reactions.lineSpacing = 5;
            Column("Menara", -364, 31, 50, true);
            ui.towers = Column("", -364, -51, 110);
            ui.towers.lineSpacing = 9;
            Column("Kontrol", -364, -147, 50, true);
            ui.controls = Column("", -364, -247, 142);
            ui.controls.lineSpacing = 6;
            ui.close = Btn(card, GuideUI.BackLabel, 0, -382, 320);

            Text(card, "Panduan bermain", 0, 388, 1416, 72, 52, Gold, true);
            Text(card, "Sisa HP Aether Nexus menentukan jumlah bintang.",
                0, 324, 1416, 48, 30).name = "Objective";
            ui.ratings = new TMP_Text[4];
            for (int i = 0; i < ui.ratings.Length; i++)
            {
                var tile = Box(card, $"Rating{3 - i}", (i - 1.5f) * 358, 236, 342, 104, Ink);
                tile.raycastTarget = false;
                ui.ratings[i] = Text(tile.transform, "", 0, 0, 324, 93, 34);
            }
            Text(card, "Skor, sisa Mana, dan waktu tidak memengaruhi bintang. Satu bintang membuka arena berikutnya.\n" +
                $"Rekor bintang tiap arena tersimpan otomatis. Kumpulkan hingga {SaveData.StageCount * 3} bintang.",
                0, 132, 1416, 82, 27, Muted).name = "Progress";
            Box(card, "Divider", 0, 77, 1416, 2, ButtonColor).raycastTarget = false;
            ui.SetContent();
            return ui;
        }

        private static Slider Volume(RectTransform parent, string name, float y)
        {
            Text(parent, name, -294, y, 220, 60, 32, White, true);
            var track = Box(parent, name, 100, y, 490, 23, Ink);
            var slider = track.gameObject.AddComponent<Slider>();
            var fill = Box(track.transform, "Volume", 0, 0, 0, 0, Mint);
            Stretch(fill.rectTransform);
            var handle = Box(track.transform, "Handle", 0, 0, 26, 26, Gold);
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.navigation = new Navigation { mode = Navigation.Mode.None };
            return slider;
        }

        private static Toggle Switch(RectTransform parent, string name, float y)
        {
            var row = Box(parent, name, 0, y, 740, 73, ButtonColor);
            var toggle = row.gameObject.AddComponent<Toggle>();
            Text(row.transform, name, -78, 0, 512, 62, 31).alignment = TextAlignmentOptions.Left;
            Box(row.transform, "Box", 323, 0, 46, 46, Ink);
            toggle.graphic = Box(row.transform, "Check", 323, 0, 28, 28, Mint);
            toggle.targetGraphic = row;
            toggle.navigation = new Navigation { mode = Navigation.Mode.None };
            return toggle;
        }

        private static SettingsUI Settings(RectTransform canvas)
        {
            var ui = Modal(canvas, "Settings", 970, 831, out var card).AddComponent<SettingsUI>();
            Text(card, "Settings", 0, 322, 820, 98, 62, Gold, true);
            ui.bgm = Volume(card, "Music", 197);
            ui.sfx = Volume(card, "Effects", 103);
            ui.mute = Switch(card, "Mute", -6);
            ui.fullscreen = Switch(card, "Fullscreen", -103);
            ui.reset = Btn(card, "Reset Progress", 0, -219, 452);
            ui.close = Btn(card, "Back", 0, -319, 452, 72, true);
            ui.confirmation = Modal(ui.transform, "Confirm Reset", 900, 406, out var prompt);
            ui.confirmationText = Text(prompt, "", 0, 72, 806, 175, 37, White, true);
            ui.cancel = Btn(prompt, "Cancel", -202, -88);
            ui.confirm = Btn(prompt, "Reset", 202, -88, 350, 72, true);
            return ui;
        }

        private static void GameplayUI(RectTransform canvas, GameManager game)
        {
            var hud = canvas.gameObject.AddComponent<HUDManager>();
            hud.game = game;
            hud.enemyUIPrefab = enemyUI.GetComponent<EnemyWorldUI>();
            hud.textPrefab = floating.GetComponent<FloatingText>();
            var left = Anchor(canvas, "Top Left", 0, 1);
            var status = Box(left, "Nexus", 236, -106, 422, 169, Panel).rectTransform;
            hud.health = Text(status, HUDManager.NexusHealthLabel(Nexus.MaxHealth), 0, 43, 398, 55, 31, White, true);
            hud.healthBar = Bar(status, 0, 2, 370, 16, Mint);
            hud.mana = Text(status, "Mana", -99, -44, 200, 52, 29, Mint, true);
            hud.score = Text(status, "Score", 97, -44, 209, 52, 29, Gold, true);

            var top = Anchor(canvas, "Wave", 0.5f, 1);
            hud.wave = Text(top, "Wave", -114, -55, 238, 61, 37, White, true);
            hud.countdown = Text(top, "", 125, -55, 230, 58, 30, Mint);
            hud.startEarly = Btn(top, "Start Wave Early", 0, -131, 507, 67, true, 28);
            var boss = canvas.gameObject.AddComponent<BossHealthBarUI>();
            boss.spawner = game.spawner;
            boss.panel = Box(top, "Boss", 0, -139, 649, 96, Panel).gameObject;
            boss.health = Text(boss.panel.transform, "", 0, 13, 620, 56, 30, White, true);
            boss.bar = Bar(boss.panel.transform, 0, -25, 595, 17, Hex("FC587D"));
            boss.halfMarker = Box(boss.bar.transform.parent, "Half", 0, 0, 5, 11, White).rectTransform;
            boss.panel.SetActive(false);
            boss.warning = Text(top, "", 0, -132, 704, 82, 40, Gold, true);
            boss.warning.gameObject.SetActive(false);

            var right = Anchor(canvas, "Top Right", 1, 1);
            hud.speed = Btn(right, "1x", -296, -64, 131, 75);
            hud.pause = Btn(right, "Pause", -117, -64, 184, 75);
            var bottom = Anchor(canvas, "Hints", 0, 0);
            var hints = Box(bottom, "Reactions", 245, 119, 446, 190, Hex("10162CEA"));
            hints.raycastTarget = false;
            hud.reactions = Text(hints.transform, "", 0, 0, 429, 171, 27);
            hud.reactions.lineSpacing = 14;
            NodePanel(canvas);
            PausePanel(canvas, game);
            ResultPanel(canvas, game);
        }

        private static void NodePanel(RectTransform canvas)
        {
            var ui = canvas.gameObject.AddComponent<NodeUI>();
            var bottom = Anchor(canvas, "Build", 0.5f, 0);
            var panel = Box(bottom, "Build or upgrade", 115, 135, 945, 231, Panel).rectTransform;
            ui.panel = panel.gameObject;
            ui.title = Text(panel, "Build a tower", 0, 69, 772, 60, 35, Gold, true);
            ui.close = Btn(panel, "X", 418, 67, 61, 57, false, 27);
            ui.buildPanel = Rect(panel, "Build", 0, -35, 935, 120).gameObject;
            ui.frost = Btn(ui.buildPanel.transform, "Frost", -305, 0, 287, 110, false, 25);
            ui.ember = Btn(ui.buildPanel.transform, "Ember", 0, 0, 287, 110, false, 25);
            ui.storm = Btn(ui.buildPanel.transform, "Storm", 305, 0, 287, 110, false, 25);
            foreach (var label in ui.buildPanel.GetComponentsInChildren<TMP_Text>(true))
                label.textWrappingMode = TextWrappingModes.NoWrap;
            ui.towerPanel = Rect(panel, "Tower", 0, -32, 933, 152).gameObject;
            ui.stats = Text(ui.towerPanel.transform, "", 0, 40, 895, 70, 27);
            ui.upgrade = Btn(ui.towerPanel.transform, "Upgrade", -209, -36, 390, 64, true, 28);
            ui.sell = Btn(ui.towerPanel.transform, "Sell", 209, -36, 390, 64, false, 28);
            ui.panel.SetActive(false);
        }

        private static void PausePanel(RectTransform canvas, GameManager game)
        {
            var ui = canvas.gameObject.AddComponent<PauseUI>();
            ui.game = game;
            ui.panel = Modal(canvas, "Pause", 675, 765, out var card);
            Text(card, "Paused", 0, 277, 570, 98, 62, Gold, true);
            ui.resume = Btn(card, "Resume", 0, 149, 465, 79, true);
            ui.restart = Btn(card, "Restart Stage", 0, 40, 465);
            ui.guide = Btn(card, GuideUI.MenuLabel, 0, -61, 465);
            ui.settings = Btn(card, "Settings", 0, -162, 465);
            ui.levelSelect = Btn(card, "Level Select", 0, -263, 465);
            ui.guidePanel = Guide(canvas);
            ui.settingsPanel = Settings(canvas);
        }

        private static void ResultPanel(RectTransform canvas, GameManager game)
        {
            var ui = canvas.gameObject.AddComponent<ResultUI>();
            ui.game = game;
            ui.panel = Modal(canvas, "Results", 1170, 660, out var card);
            ui.title = Text(card, "", 0, 212, 1010, 98, 73, Gold, true);
            ui.score = Text(card, "", 0, 107, 990, 73, 49, White, true);
            ui.newRecord = Text(card, "", 0, 40, 800, 50, 32, Mint, true);
            ui.details = Text(card, "", 0, -33, 860, 69, 39);
            ui.criteria = Text(card, "", 0, -109, 1090, 59, 29, Muted);
            ui.levelSelect = Btn(card, "Level Select", -348, -221, 305);
            ui.replay = Btn(card, "Replay", 0, -221, 305);
            ui.next = Btn(card, "Next Stage", 348, -221, 305, 72, true);
            ui.mainMenu = Btn(card, "Main Menu", 348, -221, 305);
        }
    }
}
