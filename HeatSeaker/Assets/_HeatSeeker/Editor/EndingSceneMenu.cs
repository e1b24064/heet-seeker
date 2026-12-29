using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Audio;
using HeatSeeker.Core;
using HeatSeeker.Ending;
using HeatSeeker.Guest;
using HeatSeeker.Mansion;
using HeatSeeker.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// エンディングのシーンを作る。除雪車で逃げる7つの場面、クレジット、クリア時間。
    /// もう一度実行すると、Timelineの調整も含めて、中身を全部作り直す。
    /// </summary>
    public static class EndingSceneMenu
    {
        private const string EndingScene = "Assets/_HeatSeeker/Scenes/Ending.unity";
        private const string ArtFolder = "Assets/_HeatSeeker/Art/Ending/";
        private const string CreditsPath = "Assets/_HeatSeeker/Data/Credits.txt";
        private const string InsideDarkness = "Assets/_HeatSeeker/Data/EndingGarageDarkness.asset";
        private const string OutsideDarkness = "Assets/_HeatSeeker/Data/EndingOutsideDarkness.asset";
        private const string SnowPath = "Assets/_HeatSeeker/Art/Ending/M_SnowSpray.mat";
        private const int FlakeCount = 3200;
        private const int PieceKinds = 4;

        private static readonly Color LampColor = new Color(1f, 0.82f, 0.58f);
        // 山道は、館から見えない所に置く
        private static readonly Vector3 RoadPlace = new Vector3(600f, 0f, 0f);

        [MenuItem("HeatSeeker/エンディングのシーンを作る")]
        private static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            if (!AssetDatabase.IsValidFolder("Assets/_HeatSeeker/Art/Ending")) AssetDatabase.CreateFolder("Assets/_HeatSeeker/Art", "Ending");
            SoundMenu.UpdateCatalog();
            Scene scene = EditorSceneManager.OpenScene(EndingScene, OpenSceneMode.Single);
            foreach (GameObject old in scene.GetRootGameObjects()) Object.DestroyImmediate(old);
            RenderSettings.skybox = null;
            RenderSettings.reflectionIntensity = 0f;
            IntroArrival.SaveDarkness(InsideDarkness, new Color(0.06f, 0.07f, 0.1f), new Color(0.04f, 0.045f, 0.065f), new Color(0.02f, 0.02f, 0.03f), 5f, 26f);
            IntroArrival.SaveDarkness(OutsideDarkness, new Color(0.24f, 0.28f, 0.38f), new Color(0.15f, 0.16f, 0.21f), new Color(0.07f, 0.07f, 0.08f), 18f, 95f);

            var stage = new GameObject("Stage");
            AddHouse(stage.transform);
            AddMountain(stage.transform);
            var timeline = new EndingTimeline(stage);
            var cameras = new List<GameObject>();
            var guests = new EndingGuestCopy();
            for (EndingShot shot = 0; (int)shot < EndingShots.Count; shot++) cameras.Add(AddShot(stage.transform, timeline, shot, scene, guests));
            timeline.Save();

            AddScreens(stage, timeline);
            for (int i = 0; i < cameras.Count; i++)
                IntroSceneMenu.CopyRetroCamera(scene, cameras[i], EndingShots.IsInCab((EndingShot)i) ? IntroSceneMenu.VertexGrid : (float?)null);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = stage;
            Debug.Log("エンディングのシーンができた。このまま再生すると、最初から流れる");
        }

        private static void AddHouse(Transform stage)
        {
            Transform house = IntroSceneMenu.AddChild(stage, "House", Vector3.zero);
            AddMansion(house);

            ArrivalModel land = ArrivalModel.Build(Enumerable.Range(0, 10).Select(i => new Vector3(EndingShots.Garage.x, 0f, 5f + i * 2f)));
            AddLand(house, "House", land.Ground, land.Tracks, land.Trees);
        }

        // 館と、横に付いたガレージ。原点は玄関の真ん中
        private static void AddMansion(Transform parent)
        {
            var mansion = (GameObject)PrefabUtility.InstantiatePrefab(MansionExteriorMenu.LoadOrCreate(), parent);
            mansion.transform.localPosition = Vector3.zero;

            Mesh garage = MansionExteriorMenu.SaveMesh(EndingGarageModel.Build(), ArtFolder + "Garage.asset");
            Transform placed = IntroRoad.AddRenderer(parent, "Garage", garage, null);
            placed.GetComponent<Renderer>().sharedMaterials = mansion.GetComponent<Renderer>().sharedMaterials;
            placed.localPosition = EndingShots.Garage;
            AddGarageRoom(parent);
            IntroCar.AddLight(parent, "PorchGlow", new Vector3(0f, 3.3f, 7.4f), new Color(0.5f, 0.6f, 0.9f), 15f, 0.4f);
        }

        // ゲーム中のガレージと、同じ内装を置く。家具は、カメラに入る所へ並べる
        private static void AddGarageRoom(Transform house)
        {
            Transform room = AddRoomOrigin(house, "GarageRoom");
            GarageRoomMenu.AddRoom(room);

            var vertices = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();
            const float Size = GarageModel.Size;
            List<Rect> areas = WallPanels.FindAreas(Mathf.RoundToInt(Size / RoomCatalog.CellSize), -1, Vector2.zero, GarageModel.Height);
            WallPanels.Add(vertices, uvs, triangles, areas, new Vector3(-Size / 2f, 0f, Size / 2f), Vector3.right, Size, GarageModel.Height);
            WallPanels.Add(vertices, uvs, triangles, areas, new Vector3(Size / 2f, 0f, Size / 2f), Vector3.left, Size, GarageModel.Height);
            WallPanels.Add(vertices, uvs, triangles, areas, new Vector3(0f, 0f, Size), Vector3.back, Size, GarageModel.Height);
            var walls = new AtlasMesh();
            walls.Vertices.AddRange(vertices);
            walls.Uvs.AddRange(uvs);
            walls.Triangles.AddRange(triangles);
            SnowcatMenu.AddPart(room, "Walls", SnowcatMenu.SaveMeshAt(ArtFolder + "GarageWalls.asset", walls), GarageRoomMenu.LoadWall());

            PlaceFurniture(room, FurnitureKind.Workbench, new Vector3(3.34f, 0f, 2.6f), -90f);
            PlaceFurniture(room, FurnitureKind.Shelf, new Vector3(-3.45f, 0f, 1.7f), 90f);
        }

        // ゲーム中のガレージの原点と、同じ場所と向き
        private static Transform AddRoomOrigin(Transform parent, string name)
        {
            Transform room = IntroSceneMenu.AddChild(parent, name, EndingShots.Garage + new Vector3(0f, 0f, EndingGarageModel.RoomZ));
            room.localRotation = Quaternion.Euler(0f, 180f, 0f);
            return room;
        }

        private static void PlaceFurniture(Transform room, FurnitureKind kind, Vector3 position, float angle)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/_HeatSeeker/Prefabs/Rooms/Furniture/{kind}.prefab");
            if (prefab == null) return;

            Transform placed = ((GameObject)PrefabUtility.InstantiatePrefab(prefab, room)).transform;
            placed.localPosition = position;
            placed.localRotation = Quaternion.Euler(0f, angle, 0f);
        }

        private static void AddMountain(Transform stage)
        {
            Transform mountain = IntroSceneMenu.AddChild(stage, "Mountain", RoadPlace);
            EndingRoadModel model = EndingRoadModel.Build();
            // Guestの足を、地面に合わせるのに使う
            Transform ground = AddLand(mountain, "Mountain", model.Ground, model.Road, model.Trees);
            ground.gameObject.AddComponent<MeshCollider>().sharedMesh = ground.GetComponent<MeshFilter>().sharedMesh;
        }

        /// <returns>雪の地面</returns>
        private static Transform AddLand(Transform parent, string name, ExteriorMesh ground, ExteriorMesh road, ExteriorMesh trees)
        {
            Texture2D roadside = IntroRoad.LoadTexture();
            Transform land = IntroRoad.AddRenderer(parent, "Ground", MansionExteriorMenu.SaveMesh(ground, $"{ArtFolder}{name}Ground.asset", isSingle: true, isSmooth: true),
                IntroArrival.LoadMaterial("M_Snowfield", MansionExteriorMenu.LoadTexture(ExteriorSurface.Snow)));
            IntroRoad.AddRenderer(parent, "Road", MansionExteriorMenu.SaveMesh(road, $"{ArtFolder}{name}Road.asset", isSingle: true),
                IntroArrival.LoadMaterial("M_SnowTracks", roadside));
            Material leaves = IntroArrival.LoadMaterial("M_SnowTrees", roadside);
            leaves.SetFloat("_Cutoff", 0.5f);
            Transform placed = IntroRoad.AddRenderer(parent, "Trees", MansionExteriorMenu.SaveMesh(trees, $"{ArtFolder}{name}Trees.asset", isSingle: true), leaves);
            // 影は絵の形に切り抜けないので、付けない
            placed.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return land;
        }

        /// <returns>その場面のカメラ</returns>
        private static GameObject AddShot(Transform stage, EndingTimeline timeline, EndingShot shot, Scene scene, EndingGuestCopy guests)
        {
            string name = $"Shot{(int)shot + 1}";
            Transform root = IntroSceneMenu.AddChild(stage, name, EndingShots.IsOnRoad(shot) ? RoadPlace : Vector3.zero);
            IntroSceneMenu.AddDarkness(root.gameObject, shot < EndingShot.Burst ? InsideDarkness : OutsideDarkness);
            Transform snowcat = AddSnowcat(root, shot, out Transform body);

            Transform cameraParent = EndingShots.IsInCab(shot) ? body : root;
            GameObject camera = IntroArrival.AddCamera(cameraParent, "Camera", Vector3.zero, EndingShots.ViewOf(shot));
            timeline.AddMotion(shot, name, EndingShots.IsInCab(shot) ? name + "/Snowcat/Body/Camera" : name + "/Camera");

            AddProps(root, snowcat, timeline, shot);
            AddGuest(root, snowcat.GetComponent<EndingSnowcat>(), body, camera.transform, timeline, shot, scene, guests);
            new EndingSounds(timeline, camera.transform, shot).Add();
            timeline.Show(root.gameObject, name, EndingTimeline.StartOf(shot), EndingShots.LengthOf(shot));
            return camera;
        }

        private static Transform AddSnowcat(Transform root, EndingShot shot, out Transform body)
        {
            Transform snowcat = IntroSceneMenu.AddChild(root, "Snowcat", Vector3.zero);
            SnowcatMenu.Look look = SnowcatMenu.Build(snowcat.gameObject);
            body = look.Body;
            Material paint = SnowcatMenu.LoadMaterial();
            // 最後の場面は後ろを振り返っているので、手も体も見えない
            if (shot != EndingShot.LookBack) SnowcatMenu.AddPart(look.SteeringWheel, "Hands", SnowcatMenu.SaveMeshAt(ArtFolder + "Hands.asset", DriverModel.BuildHands()), paint);
            if (!EndingShots.IsInCab(shot)) SnowcatMenu.AddPart(body, "Daniel", SnowcatMenu.SaveMeshAt(ArtFolder + "Daniel.asset", DriverModel.BuildBody()), paint);

            var beam = IntroSceneMenu.AddChild(snowcat, "Beam", new Vector3(0f, 0.95f, 1.9f)).gameObject.AddComponent<Light>();
            beam.transform.localRotation = Quaternion.Euler(2.9f, 0f, 0f);
            beam.type = LightType.Spot;
            beam.color = LampColor;
            beam.range = 45f;
            beam.spotAngle = EndingShots.IsOnRoad(shot) ? 92f : 78f;
            beam.intensity = 1.5f;
            beam.shadows = LightShadows.Hard;
            beam.renderMode = LightRenderMode.ForcePixel;
            // 山道の雪に、排土板の細い影が落ちないようにする
            if (EndingShots.IsOnRoad(shot)) beam.shadowNearPlane = 2.4f;

            // 計器の明かりと、外では、雪から返ってくるライトの明かり
            IntroCar.AddLight(body, "GaugeLight", new Vector3(0f, 1.45f, -0.1f), new Color(1f, 0.78f, 0.52f), 1.6f, shot == EndingShot.Door ? 0.95f : 0.5f);
            bool isSeenFromOutside = shot >= EndingShot.Burst && !EndingShots.IsInCab(shot);
            if (isSeenFromOutside) IntroCar.AddLight(snowcat, "SnowGlow", new Vector3(0f, 1.15f, 3.3f), LampColor, 5f, 0.9f);
            // 後ろの赤いライト。つかまったGuestを照らす。運転席の中から見る場面では、窓の霜が赤く光るので付けない
            if (EndingShots.IsOnRoad(shot) && isSeenFromOutside) IntroCar.AddLight(snowcat, "TailLight", new Vector3(0f, 1.9f, -2.9f), new Color(1f, 0.36f, 0.28f), 4.5f, 0.75f);

            var driving = snowcat.gameObject.AddComponent<EndingSnowcat>();
            UiParts.Assign(driving, "_tracks", look.Tracks);
            UiParts.Assign(driving, "_body", body);
            UiParts.Assign(driving, "_beam", beam);
            SnowcatMenu.AssignList(driving, "_lenses", look.Lenses);
            SnowcatMenu.AssignList(driving, "_lamps", look.Lamps);
            return snowcat;
        }

        private static void AddProps(Transform root, Transform snowcat, EndingTimeline timeline, EndingShot shot)
        {
            float start = EndingTimeline.StartOf(shot), length = EndingShots.LengthOf(shot);
            if (shot >= EndingShot.Burst) AddBlizzard(root, EndingShots.IsInCab(shot));
            switch (shot)
            {
                case EndingShot.Door:
                    GarageRoomMenu.AddShutterAndSnow(AddRoomOrigin(root, "Shutter"));
                    break;
                case EndingShot.Launch:
                    GarageRoomMenu.AddShutterAndSnow(AddRoomOrigin(root, "Shutter"));
                    IntroCar.AddLight(root, "GarageGlow", EndingShots.Garage + new Vector3(2.7f, 1.9f, -5.2f), new Color(0.71f, 0.79f, 1f), 6f, 0.7f);
                    AddTrackSpray(snowcat, timeline, "2 Spray", start, length, 1.4f);
                    break;
                case EndingShot.Burst:
                    AddBurst(root, snowcat, timeline, start, length);
                    break;
                case EndingShot.Cling:
                    AddTrackSpray(snowcat, timeline, "4 Spray", start, length, 1.6f);
                    break;
                case EndingShot.Slide:
                    AddTrackSpray(snowcat, timeline, "6 Spray", start, length, 1.8f);
                    AddGlow(snowcat);
                    // 雪に落ちた所で、雪が舞い上がる
                    AddPowder(root, EndingShots.Guest(shot, EndingShots.Landing).Position + Vector3.up * 0.2f, new Vector3(1.6f, 0.3f, 1.2f), 260, 3f, timeline,
                        "6 Fall Powder", start + EndingShots.Landing - 0.05f, length - EndingShots.Landing);
                    break;
            }
        }

        private static void AddGuest(Transform root, EndingSnowcat snowcat, Transform body, Transform camera, EndingTimeline timeline, EndingShot shot, Scene scene, EndingGuestCopy guests)
        {
            const float Always = 999f;
            var pale = new Color(0.78f, 0.86f, 1f);
            float start = EndingTimeline.StartOf(shot), length = EndingShots.LengthOf(shot);
            switch (shot)
            {
                case EndingShot.Door:
                    // エンジンが止まって静かになった所へ、左の窓に飛びついてくる
                    const float Appear = 0.8f;
                    Transform side = IntroSceneMenu.AddChild(body, "Guest", new Vector3(-1.1f, 0f, -0.28f));
                    side.localRotation = Quaternion.Euler(0f, 90f, 0f);
                    EndingGuest attacker = guests.Build(scene, side, camera, staysOnGround: false);
                    if (attacker == null) return;
                    Attach(attacker, snowcat, body, new Vector3(-0.9f, 1.6f, -0.28f), new Vector3(-0.76f, 1.66f, 0f), new Vector3(-0.76f, 1.57f, -0.6f), EndingShots.DoorBangs, usesBothHands: true, Always);
                    SetNumber(attacker, "_startTime", Appear);
                    timeline.Show(side.gameObject, "1 Guest", start + Appear, length - Appear);
                    IntroCar.AddLight(body, "WindowLight", new Vector3(-0.6f, 1.74f, -0.1f), pale, 1.15f, 1f);
                    break;
                case EndingShot.Cling:
                case EndingShot.Cab:
                    Transform rear = IntroSceneMenu.AddChild(body, "Guest", new Vector3(0f, 0f, -1.7f));
                    EndingGuest clinging = guests.Build(scene, rear, camera, staysOnGround: false);
                    if (clinging == null) return;
                    AttachBehind(clinging, snowcat, body, shot == EndingShot.Cab ? EndingShots.CabBangs : EndingShots.ClingBangs, Always);
                    if (shot == EndingShot.Cling) SetFlag(clinging, "_facesDriver", true);
                    if (shot == EndingShot.Cab) IntroCar.AddLight(body, "WindowLight", new Vector3(0.1f, 1.76f, -1f), pale, 1.2f, 1f);
                    break;
                case EndingShot.Slide:
                    Transform thrown = IntroSceneMenu.AddChild(root, "Guest", Vector3.zero);
                    EndingGuest falling = guests.Build(scene, thrown, camera, staysOnGround: false);
                    if (falling == null) return;
                    AttachBehind(falling, snowcat, body, new[] { 0.3f, 0.7f }, EndingShots.Fall);
                    SetFlag(falling, "_facesDriver", true);
                    SetNumber(falling, "_airSeconds", EndingShots.Landing - EndingShots.Fall);
                    IntroCar.AddLight(thrown, "FaceLight", new Vector3(0f, 1.9f, 1.4f), pale, 3.4f, 0.8f);
                    break;
                case EndingShot.LookBack:
                    Transform standing = IntroSceneMenu.AddChild(root, "Guest", Vector3.zero);
                    EndingGuest staring = guests.Build(scene, standing, camera, staysOnGround: true);
                    if (staring == null) return;
                    // 体は動かさず、時々だけ首をカクッと傾ける
                    var head = staring.GetComponent<GuestHead>();
                    SetNumber(head, "_snapIntervalMin", 2f);
                    SetNumber(head, "_snapIntervalMax", 3.5f);
                    IntroCar.AddLight(standing, "FaceLight", new Vector3(0.4f, 2.1f, 1.7f), pale, 4.5f, 1.5f);
                    break;
            }
        }

        // 運転席の後ろの窓の外で、荷台にしゃがんで左手でつかまらせる
        private static void AttachBehind(EndingGuest guest, EndingSnowcat snowcat, Transform body, float[] bangs, float fallTime)
        {
            // 荷台の上にしゃがませる。高さは、荷台の面に足首の高さを足した所
            UiParts.Assign(guest, "_leftFootPoint", IntroSceneMenu.AddChild(body, "GuestLeftFoot", new Vector3(-0.27f, 1.16f, -1.5f)));
            UiParts.Assign(guest, "_rightFootPoint", IntroSceneMenu.AddChild(body, "GuestRightFoot", new Vector3(0.27f, 1.16f, -1.5f)));
            Attach(guest, snowcat, body, new Vector3(0f, 1.66f, -1.37f), new Vector3(-0.5f, 1.92f, -1.2f), new Vector3(0.3f, 1.66f, -1.2f), bangs, usesBothHands: false, fallTime);
        }

        private static void Attach(EndingGuest guest, EndingSnowcat snowcat, Transform body, Vector3 face, Vector3 left, Vector3 right, float[] bangs, bool usesBothHands, float fallTime)
        {
            UiParts.Assign(guest, "_snowcat", snowcat);
            UiParts.Assign(guest, "_facePoint", IntroSceneMenu.AddChild(body, "GuestFace", face));
            UiParts.Assign(guest, "_leftPoint", IntroSceneMenu.AddChild(body, "GuestLeftHand", left));
            UiParts.Assign(guest, "_rightPoint", IntroSceneMenu.AddChild(body, "GuestRightHand", right));
            var values = new SerializedObject(guest);
            values.FindProperty("_usesBothHands").boolValue = usesBothHands;
            values.FindProperty("_fallTime").floatValue = fallTime;
            SerializedProperty list = values.FindProperty("_bangs");
            list.arraySize = bangs.Length;
            for (int i = 0; i < bangs.Length; i++) list.GetArrayElementAtIndex(i).floatValue = bangs[i];
            values.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetFlag(Object target, string field, bool value)
        {
            var values = new SerializedObject(target);
            values.FindProperty(field).boolValue = value;
            values.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetNumber(Object target, string field, float value)
        {
            var values = new SerializedObject(target);
            values.FindProperty(field).floatValue = value;
            values.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject AddTornShutter(Transform root)
        {
            Transform placed = SnowcatMenu.AddPart(root, "ShutterTorn", SnowcatMenu.SaveMeshAt(ArtFolder + "ShutterTorn.asset", EndingShutterModel.BuildTorn()), SnowcatMenu.LoadMaterial()).transform;
            placed.localPosition = EndingShots.Garage;
            return placed.gameObject;
        }

        // シャッターが破れて、破片と雪が飛び散る
        private static void AddBurst(Transform root, Transform snowcat, EndingTimeline timeline, float start, float length)
        {
            const float Burst = EndingShots.Break;
            Transform shutter = AddRoomOrigin(root, "Shutter");
            GarageRoomMenu.AddShutterAndSnow(shutter);
            timeline.Show(shutter.gameObject, "3 Shutter Whole", start, Burst);
            timeline.Show(AddTornShutter(root), "3 Shutter Torn", start + Burst, length - Burst);

            Transform pieces = IntroSceneMenu.AddChild(root, "Pieces", EndingShots.Garage);
            Material paint = SnowcatMenu.LoadMaterial();
            Mesh[] shapes = Enumerable.Range(0, PieceKinds).Select(kind => SnowcatMenu.SaveMeshAt($"{ArtFolder}Piece{kind}.asset", EndingShutterModel.BuildPiece(kind))).ToArray();
            for (int i = 0; i < EndingShots.PieceCount; i++) SnowcatMenu.AddPart(pieces, $"Piece{i}", shapes[i % PieceKinds], paint);
            timeline.Show(pieces.gameObject, "3 Pieces", start + Burst, length - Burst);

            // 破れた瞬間に、まとめて出す
            AddPowder(root, EndingShots.Garage + new Vector3(0f, 0.6f, 0.2f), new Vector3(2.8f, 1.1f, 0.2f), 650, 6f, timeline, "3 Powder", start + Burst, length - Burst);

            // 排土板が押しのける雪
            Transform plow = IntroSceneMenu.AddChild(snowcat, "Plow", Vector3.zero);
            foreach (int side in new[] { -1, 1 })
                AddSpray(plow, new Vector3(side * 0.8f, 0.15f, 2.1f), new Vector3(-35f, side * 55f, 0f), new Vector3(0.7f, 0.1f, 0.1f), 130f, 4f);
            timeline.Show(plow.gameObject, "3 Plow", start + Burst + 0.2f, length - Burst - 0.2f);

            AddGlow(snowcat);
        }

        // 一度に舞い上がる雪
        private static void AddPowder(Transform root, Vector3 position, Vector3 size, short count, float speed, EndingTimeline timeline, string name, float start, float length)
        {
            Transform powder = IntroSceneMenu.AddChild(root, "Powder", position);
            ParticleSystem.EmissionModule emission = AddSpray(powder, Vector3.zero, new Vector3(-60f, 0f, 0f), size, 0f, speed).emission;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, count) });
            timeline.Show(powder.gameObject, name, start, length);
        }

        // 前のライトの、光のにじみ。前から見る場面だけに付ける
        private static void AddGlow(Transform snowcat)
        {
            Material glow = LoadOrCreate("M_LightGlow", "HeatSeeker/Light Glow");
            Mesh quad = SnowcatMenu.SaveMeshAt(ArtFolder + "Glow.asset", BuildGlow());
            foreach (int side in new[] { -1, 1 })
                SnowcatMenu.AddPart(snowcat, "Glow", quad, glow).transform.localPosition = SnowcatModel.LightPoint(side) + Vector3.forward * 0.05f;
        }

        private static AtlasMesh BuildGlow()
        {
            const float Half = 0.75f;
            var mesh = new AtlasMesh();
            mesh.Quad(new Vector3(Half, -Half, 0f), new Vector3(-Half, -Half, 0f), new Vector3(-Half, Half, 0f), new Vector3(Half, Half, 0f), new Rect(0f, 0f, 1f, 1f));
            return mesh;
        }

        // キャタピラが、後ろへ跳ね上げる雪
        /// <param name="strength">量と勢いの倍率</param>
        private static void AddTrackSpray(Transform snowcat, EndingTimeline timeline, string name, float start, float length, float strength)
        {
            Transform spray = IntroSceneMenu.AddChild(snowcat, "Spray", Vector3.zero);
            foreach (int side in new[] { -1, 1 })
            {
                AddSpray(spray, new Vector3(side * SnowcatModel.TrackSide, 0.12f, -1.5f), new Vector3(-28f, 180f, 0f), new Vector3(0.4f, 0.08f, 0.1f), 330f * strength, 3.6f * strength);
                AddSpray(spray, new Vector3(side * SnowcatModel.TrackSide, 0.06f, 1.35f), new Vector3(-30f, side * 100f, 0f), new Vector3(0.4f, 0.05f, 0.1f), 200f * strength, 2.4f * strength);
            }
            timeline.Show(spray.gameObject, name, start, length);
        }

        private static ParticleSystem AddSpray(Transform parent, Vector3 position, Vector3 angles, Vector3 size, float perSecond, float speed)
        {
            Transform placed = IntroSceneMenu.AddChild(parent, "Snow", position);
            placed.localRotation = Quaternion.Euler(angles);
            var particles = placed.gameObject.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = particles.main;
            main.startLifetime = 1.3f;
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.4f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(0.015f, 0.05f);
            main.gravityModifier = 0.55f;
            main.maxParticles = 1500;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = perSecond;
            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = size;
            shape.randomDirectionAmount = 0.25f;
            var snow = placed.GetComponent<ParticleSystemRenderer>();
            snow.sharedMaterial = LoadOrCreateSnow();
            // カメラのすぐ前に来た粒が、大きな四角に見えないようにする（画面の高さに対する割合）
            snow.maxParticleSize = 0.012f;
            return particles;
        }

        // 光を受けない色にして、夜の雪の明るさに合わせておく
        private static Material LoadOrCreateSnow()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(SnowPath);
            if (material == null)
            {
                material = new Material(Shader.Find("Particles/Standard Unlit"));
                AssetDatabase.CreateAsset(material, SnowPath);
            }
            material.color = new Color(0.25f, 0.27f, 0.32f);
            return material;
        }

        private static void AddBlizzard(Transform root, bool isInCab)
        {
            Material material = isInCab ? LoadOrCreate("M_BlizzardFromCab", "HeatSeeker/Blizzard") : IntroRoad.LoadOrCreate("M_Blizzard", "HeatSeeker/Blizzard");
            // 運転席の中に、雪が舞わないようにする
            if (isInCab) material.SetFloat("_HiddenDistance", 1.2f);
            IntroRoad.AddRenderer(root, "Blizzard", IntroRoad.CreateFlakes("Blizzard", FlakeCount), material);
        }

        private static Material LoadOrCreate(string name, string shader)
        {
            string path = $"{ArtFolder}{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;

            material = new Material(Shader.Find(shader));
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void AddScreens(GameObject stage, EndingTimeline timeline)
        {
            TextTable texts = HudMenu.LoadOrCreateTexts();
            HudMenu.WriteTexts(texts, new Dictionary<string, string> { { TextKeys.SkipHint, "[Hold Space] Skip" } }, overwrites: false);
            GameObject canvas = UiParts.CreateCanvas("Screens");
            Curtain curtain = IntroSceneMenu.AddCurtain(canvas.transform);

            Text credits = UiParts.AddPlainText(canvas.transform, "Credits", 24, Vector2.zero, new Vector2(1500f, 100f), UiParts.Pale);
            credits.rectTransform.pivot = new Vector2(0.5f, 1f);
            credits.alignment = TextAnchor.UpperCenter;
            credits.verticalOverflow = VerticalWrapMode.Overflow;
            credits.lineSpacing = 1.7f;
            credits.supportRichText = true;

            RectTransform clearTime = UiParts.CreateFull(canvas.transform, "ClearTimeScreen");
            UiParts.AddText(clearTime, texts, TextKeys.Escaped, 64, new Vector2(0f, 120f), UiParts.Pale);
            Text time = UiParts.AddPlainText(clearTime, "Time", 40, new Vector2(0f, -20f), new Vector2(1500f, 80f), UiParts.Pale);
            UiParts.Assign(time.gameObject.AddComponent<ClearTimeText>(), "_texts", texts);
            UiParts.AddText(clearTime, texts, TextKeys.PressAnyKey, 24, new Vector2(0f, -220f), UiParts.Pale);

            var skip = canvas.AddComponent<SkipView>();
            IntroConversationView.AddSkip(canvas.transform, texts, out CanvasGroup group, out RectTransform gauge);
            UiParts.Assign(skip, "_group", group);
            UiParts.Assign(skip, "_gauge", gauge);

            GameObject screenCamera = IntroArrival.AddCamera(null, "ScreenCamera", Vector3.zero, 60f);
            var camera = screenCamera.GetComponent<Camera>();
            camera.backgroundColor = Color.black;
            // 画面の文字だけを見せる
            camera.cullingMask = 0;
            screenCamera.SetActive(false);

            var director = new GameObject("EndingDirector").AddComponent<EndingDirector>();
            UiParts.Assign(director, "_timeline", timeline.Director);
            UiParts.Assign(director, "_chase", new GameObject("ChaseMusic").AddComponent<ChaseMusic>());
            var serialized = new SerializedObject(director);
            serialized.FindProperty("_chaseEnd").floatValue = EndingTimeline.StartOf(EndingShot.Slide) + EndingShots.Fall;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            UiParts.Assign(director, "_stage", stage);
            UiParts.Assign(director, "_screenCamera", screenCamera);
            UiParts.Assign(director, "_curtain", curtain);
            UiParts.Assign(director, "_credits", credits.gameObject.AddComponent<CreditsView>());
            UiParts.Assign(director, "_creditText", AssetDatabase.LoadAssetAtPath<TextAsset>(CreditsPath));
            UiParts.Assign(director, "_clearTime", clearTime.gameObject);
            UiParts.Assign(director, "_skipView", skip);
        }
    }
}
