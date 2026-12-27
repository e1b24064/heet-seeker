using System;
using System.Collections.Generic;
using HeatSeeker.Guest;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// Guestの動きを、数値からHumanoidのアニメーションとして作る。
    /// 数値を変えてもう一度実行すると、同じファイルが上書きされる。
    /// </summary>
    public static class GuestAnimationBuilder
    {
        private const string Folder = "Assets/_HeatSeeker/Art/Guest/Animations";
        private const string ControllerPath = Folder + "/Guest.controller";
        private const int KeysPerLoop = 32;

        private const string TornHeadModelPath =
            "Assets/_HeatSeeker/Art/Guest/Meshy_AI_The_Hollow_Gentleman_20261227_texture_remesh_tri_fbx/Meshy_AI_The_Hollow_Gentleman_20261227_texture_remesh_tri.fbx";
        private const string TornHeadMaterialPath = "Assets/_HeatSeeker/Art/Guest/M_GuestHead.mat";
        // 帽子のつばの幅を、体の頭とそろえる倍率
        private const float TornHeadScale = 1.1f;

        // Humanoidの関節は-1〜1で表す。まっすぐ立った時の値と、1あたりの角度
        private const float LegStraight = 0.58f;
        private const float LegBackDegrees = 50f;
        private const float LegFrontDegrees = 90f;
        private const float KneeStraight = 0.97f;
        private const float KneeDegrees = 80f;
        private const float FootDegrees = 50f;
        private const float LegLength = 0.9f;

        [MenuItem("HeatSeeker/Guestの動きを作る")]
        private static void Build()
        {
            if (!AssetDatabase.IsValidFolder(Folder))
                AssetDatabase.CreateFolder("Assets/_HeatSeeker/Art/Guest", "Animations");

            var clips = new Dictionary<GuestPose, AnimationClip>
            {
                [GuestPose.Stand] = SaveClip(GuestPose.Stand, 1f, Stand),
                [GuestPose.Glide] = SaveClip(GuestPose.Glide, 0.9f, Glide),
                [GuestPose.WarmHands] = SaveClip(GuestPose.WarmHands, 1f, WarmHands),
                [GuestPose.Chase] = SaveClip(GuestPose.Chase, 0.52f, Chase),
                [GuestPose.Grab] = SaveClip(GuestPose.Grab, 1f, Grab)
            };

            AnimatorController controller = SaveController(clips);
            // 見比べて使わないと決めた、前の追跡の案
            AssetDatabase.DeleteAsset(Folder + "/ChaseSway.anim");
            AssetDatabase.DeleteAsset(Folder + "/ChaseReach.anim");
            AssetDatabase.SaveAssets();
            AttachToGuest(controller);
        }

        // ---- それぞれの動き。timeは0〜1で1周 ----

        private static void Stand(Pose pose, float time)
        {
            ArmsDown(pose);
        }

        private static void Glide(Pose pose, float time)
        {
            ArmsDown(pose);
            Steps(pose, time, strideDegrees: 17f, kneeDegrees: 28f);
        }

        // 這いつくばる姿勢そのものは、GuestCrawlが骨を直接動かして作る。ここでは指だけを開いておく
        private static void WarmHands(Pose pose, float time)
        {
            ArmsDown(pose);
            pose.StretchFingers(0.55f);
        }

        private static void Chase(Pose pose, float time)
        {
            Steps(pose, time, strideDegrees: 31f, kneeDegrees: 50f);

            // 口に引っ張られるように、頭から突っ込む。頭そのものの向きはGuestHeadが決める
            pose.Set("Spine Front-Back", -0.35f);
            pose.Set("Chest Front-Back", -0.35f);
            pose.Set("UpperChest Front-Back", -0.3f);
            pose.Set("Neck Nod Down-Up", 0.3f);

            // 腕は振らずに、後ろへ置いていかれる。人の走り方に見せないため
            pose.Both("Arm Down-Up", -0.6f);
            pose.Both("Arm Front-Back", 0.55f);
            pose.Both("Forearm Stretch", 0.9f);
        }

        private static void Grab(Pose pose, float time)
        {
            // 片足を前に出して踏ん張り、覆いかぶさる
            const float HipHeight = 0.8f;
            SetLeg(pose, "Left", ahead: 0.24f, HipHeight, extraBend: 0f, footLimit: 0.6f);
            SetLeg(pose, "Right", ahead: -0.2f, HipHeight, extraBend: 0f, footLimit: 0.6f);
            pose.Height = 1f - (LegLength - HipHeight);

            pose.Set("Spine Front-Back", -0.4f);
            pose.Set("Chest Front-Back", -0.4f);
            pose.Set("UpperChest Front-Back", -0.35f);

            // 両肩をつかみに来る。左右の高さを変えて、人形に見えないようにする
            pose.Set("Left Arm Down-Up", -0.05f);
            pose.Set("Right Arm Down-Up", -0.2f);
            pose.Both("Arm Front-Back", -0.5f);
            pose.Both("Arm Twist In-Out", 0.4f);
            pose.Set("Left Forearm Stretch", 0.7f);
            pose.Set("Right Forearm Stretch", 0.6f);
            pose.StretchFingers(0.35f);
        }

        // ---- 部品 ----

        private static void ArmsDown(Pose pose)
        {
            pose.Both("Arm Down-Up", -0.68f);
            pose.Both("Arm Front-Back", 0.2f);
            pose.Both("Forearm Stretch", 0.92f);
        }

        // 腰の高さを変えずに歩かせる。上下の揺れがないと、滑って見える
        private static void Steps(Pose pose, float time, float strideDegrees, float kneeDegrees)
        {
            float hipHeight = LegLength * Mathf.Cos(strideDegrees * Mathf.Deg2Rad);
            float reach = LegLength * Mathf.Sin(strideDegrees * Mathf.Deg2Rad);

            Leg(pose, "Left", time, hipHeight, reach, kneeDegrees);
            Leg(pose, "Right", time + 0.5f, hipHeight, reach, kneeDegrees);
            pose.Height = 1f - (LegLength - hipHeight);
        }

        private static void Leg(Pose pose, string side, float time, float hipHeight, float reach, float kneeDegrees)
        {
            float ahead = reach * Wave(time);
            // 足を前へ運んでいる間だけ、膝をさらに曲げて床から離す
            float extraBend = kneeDegrees * Mathf.Max(0f, Mathf.Cos(time * 2f * Mathf.PI));
            SetLeg(pose, side, ahead, hipHeight, extraBend, footLimit: 0.6f);
        }

        // 足首を置きたい場所から、ももと膝の角度を逆算する
        private static void SetLeg(Pose pose, string side, float ahead, float hipHeight, float extraBend, float footLimit)
        {
            float distance = Mathf.Min(LegLength, Mathf.Sqrt(ahead * ahead + hipHeight * hipHeight));
            float bend = 2f * Mathf.Acos(distance / LegLength) * Mathf.Rad2Deg + extraBend;
            float thigh = Mathf.Atan2(ahead, hipHeight) * Mathf.Rad2Deg + bend / 2f;

            float legAngle = LegStraight * LegBackDegrees - thigh;
            pose.Set(side + " Upper Leg Front-Back", legAngle / (legAngle >= 0f ? LegBackDegrees : LegFrontDegrees));
            pose.Set(side + " Lower Leg Stretch", KneeStraight - bend / KneeDegrees);
            // 足の裏を、なるべく床と平行に保つ
            pose.Set(side + " Foot Up-Down", Mathf.Clamp((thigh - bend) / FootDegrees, -footLimit, footLimit));
        }

        private static float Wave(float time) => Mathf.Sin(time * 2f * Mathf.PI);

        // ---- ファイルに保存 ----

        private static AnimationClip SaveClip(GuestPose name, float seconds, Action<Pose, float> motion)
        {
            var curves = new Dictionary<string, AnimationCurve>();
            for (int i = 0; i <= KeysPerLoop; i++)
            {
                float time = i / (float)KeysPerLoop;
                var pose = new Pose();
                motion(pose, time);
                foreach (KeyValuePair<string, float> value in pose.ToCurveValues())
                {
                    if (!curves.TryGetValue(value.Key, out AnimationCurve curve))
                        curves[value.Key] = curve = new AnimationCurve();
                    curve.AddKey(time * seconds, value.Value);
                }
            }

            string path = $"{Folder}/{name}.anim";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            bool isNew = clip == null;
            if (isNew) clip = new AnimationClip();
            clip.ClearCurves();

            foreach (KeyValuePair<string, AnimationCurve> pair in curves)
            {
                EditorCurveBinding binding = EditorCurveBinding.FloatCurve("", typeof(Animator), pair.Key);
                AnimationUtility.SetEditorCurve(clip, binding, pair.Value);
            }

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            settings.loopBlendOrientation = true;
            settings.loopBlendPositionY = true;
            settings.loopBlendPositionXZ = true;
            settings.keepOriginalOrientation = true;
            settings.keepOriginalPositionXZ = true;
            // 高さはRootT.yで決める。「足を基準にする」設定は、足の位置の情報を書いていないと
            // 正しく働かず、体が腰のあたりまで床に沈む。細かいずれはGuestGroundingが直す
            settings.keepOriginalPositionY = true;
            settings.heightFromFeet = false;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            if (isNew) AssetDatabase.CreateAsset(clip, path);
            else EditorUtility.SetDirty(clip);
            return clip;
        }

        private static AnimatorController SaveController(Dictionary<GuestPose, AnimationClip> clips)
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null) controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);

            // 動きの種類を増減しても合うように、状態は毎回作り直す
            AnimatorStateMachine states = controller.layers[0].stateMachine;
            foreach (ChildAnimatorState old in states.states) states.RemoveState(old.state);
            foreach (KeyValuePair<GuestPose, AnimationClip> pair in clips)
            {
                AnimatorState state = states.AddState(pair.Key.ToString());
                state.motion = pair.Value;
                if (pair.Key == GuestPose.Stand) states.defaultState = state;
            }
            return controller;
        }

        private static void AttachToGuest(AnimatorController controller)
        {
            GameObject guest = Selection.activeGameObject;
            Animator animator = guest != null ? guest.GetComponent<Animator>() : null;
            if (animator == null || animator.avatar == null || !animator.avatar.isHuman)
            {
                Debug.LogWarning("動きのファイルは作った。HierarchyでGuestの体を選んでから、もう一度実行すると、Guestに付く");
                return;
            }

            Undo.RecordObject(animator, "Guestに動きを付ける");
            animator.runtimeAnimatorController = controller;
            if (guest.GetComponent<GuestAnimation>() == null) Undo.AddComponent<GuestAnimation>(guest);
            AttachTornHead(guest);
            if (guest.GetComponent<GuestPosePreview>() == null) Undo.AddComponent<GuestPosePreview>(guest);
            Debug.Log("Guestに動きを付けた", guest);
        }

        private static void AttachTornHead(GameObject guest)
        {
            var head = guest.GetComponent<GuestHead>();
            if (head == null) head = Undo.AddComponent<GuestHead>(guest);

            var serialized = new SerializedObject(head);
            SerializedProperty tornHead = serialized.FindProperty("_tornHead");
            if (tornHead.objectReferenceValue == null) tornHead.objectReferenceValue = CreateTornHead(guest.transform);

            SerializedProperty target = serialized.FindProperty("_target");
            if (target.objectReferenceValue == null && Camera.main != null)
                target.objectReferenceValue = Camera.main.transform;
            serialized.ApplyModifiedProperties();
        }

        private static Transform CreateTornHead(Transform guest)
        {
            // モデル自体が持つ回転を残したまま向きを変えられるように、空の親を挟む
            var root = new GameObject("TornHead");
            Undo.RegisterCreatedObjectUndo(root, "裂けた頭を付ける");
            root.transform.SetParent(guest, false);
            root.transform.localScale = Vector3.one * TornHeadScale;

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(TornHeadModelPath);
            var material = AssetDatabase.LoadAssetAtPath<Material>(TornHeadMaterialPath);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(model, root.transform);
            foreach (Renderer renderer in instance.GetComponentsInChildren<Renderer>())
                renderer.sharedMaterial = material;

            root.SetActive(false);
            return root.transform;
        }

        /// <summary>ある瞬間の姿勢。何も指定しない関節は、まっすぐ立った時の値になる。</summary>
        private sealed class Pose
        {
            private static readonly HashSet<string> KnownMuscles = new HashSet<string>(HumanTrait.MuscleName);

            private readonly Dictionary<string, float> _muscles = new Dictionary<string, float>();

            /// <summary>腰の高さ。1が、まっすぐ立った時。</summary>
            public float Height { get; set; } = 1f;

            /// <summary>体の左右のずれ。</summary>
            public float Sideways { get; set; }

            public Pose()
            {
                Both("Upper Leg Front-Back", LegStraight);
                Both("Lower Leg Stretch", KneeStraight);
            }

            public void Both(string muscle, float value)
            {
                Set("Left " + muscle, value);
                Set("Right " + muscle, value);
            }

            public void Set(string muscle, float value)
            {
                if (!KnownMuscles.Contains(muscle)) throw new ArgumentException($"関節「{muscle}」はない");
                _muscles[muscle] = value;
            }

            /// <summary>両手の指を伸ばす。0は軽く握った形、1はまっすぐ。</summary>
            public void StretchFingers(float value)
            {
                foreach (string side in new[] { "Left", "Right" })
                foreach (string finger in new[] { "Thumb", "Index", "Middle", "Ring", "Little" })
                for (int joint = 1; joint <= 3; joint++)
                {
                    // 指だけは、アニメーションに書く時の名前の付け方が他の関節と違う
                    _muscles[$"{side}Hand.{finger}.{joint} Stretched"] = value;
                }
            }

            public IEnumerable<KeyValuePair<string, float>> ToCurveValues()
            {
                foreach (KeyValuePair<string, float> muscle in _muscles) yield return muscle;

                yield return new KeyValuePair<string, float>("RootT.x", Sideways);
                yield return new KeyValuePair<string, float>("RootT.y", Height);
                yield return new KeyValuePair<string, float>("RootT.z", 0f);
                yield return new KeyValuePair<string, float>("RootQ.x", 0f);
                yield return new KeyValuePair<string, float>("RootQ.y", 0f);
                yield return new KeyValuePair<string, float>("RootQ.z", 0f);
                yield return new KeyValuePair<string, float>("RootQ.w", 1f);
            }
        }
    }
}
