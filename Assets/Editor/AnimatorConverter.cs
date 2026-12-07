using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// One-click converter that replaces the tutorial's code-driven sprite
/// animation with Unity's Animator. Run via Tools > Mario > Convert to Animator.
/// </summary>
public static class AnimatorConverter
{
    private const string AnimationsDir = "Assets/Animations";
    private const string ClipsDir = "Assets/Animations/Clips";
    private const string ControllersDir = "Assets/Animations/Controllers";
    private const string PrefabsDir = "Assets/Prefabs";

    private const float MarioFrame = 1f / 6f; // 0.1667s per run frame, matches the original
    private const float EnemyFrame = 0.25f;   // matches the original Goomba/Koopa walk
    private const float PoseLength = 0.1f;    // arbitrary length for single-sprite states

    [MenuItem("Tools/Mario/Convert to Animator")]
    public static void Convert()
    {
        EnsureFolder("Assets", "Animations");
        EnsureFolder(AnimationsDir, "Clips");
        EnsureFolder(AnimationsDir, "Controllers");

        // ---- Animation clips ----
        AnimationClip smallIdle = CreateClip("Mario_Small_Idle", new[] { Sprite("316669850fc22b947a5ffd08a201559e") }, PoseLength);
        AnimationClip smallRun = CreateClip("Mario_Small_Run", new[]
        {
            Sprite("f8683836d7ce2e84ca96fcced8e51144"),
            Sprite("35672984aa1fd894da6716da8832d93a"),
            Sprite("d819e2f75eeea5242b6de17737bb2268"),
        }, MarioFrame);
        AnimationClip smallJump = CreateClip("Mario_Small_Jump", new[] { Sprite("fe0645aacf16c3c4cab67a8ac2e3bc3a") }, PoseLength);
        AnimationClip smallSlide = CreateClip("Mario_Small_Slide", new[] { Sprite("98014fa15d2f2f84495aa2512e65cfba") }, PoseLength);

        AnimationClip bigIdle = CreateClip("Mario_Big_Idle", new[] { Sprite("17d0f5a19508c994e86dbee100fa8269") }, PoseLength);
        AnimationClip bigRun = CreateClip("Mario_Big_Run", new[]
        {
            Sprite("70a814181cd2645409e832dd63d92fb0"),
            Sprite("c2e5aa3daa0fa16469ff9173a4c623fb"),
            Sprite("bd69c9ac1c7046d41862f618d99ca856"),
        }, MarioFrame);
        AnimationClip bigJump = CreateClip("Mario_Big_Jump", new[] { Sprite("5772f9c35b012a14aac1cbcef7adfcea") }, PoseLength);
        AnimationClip bigSlide = CreateClip("Mario_Big_Slide", new[] { Sprite("bfb02f37424e1504cb18192b8e445d43") }, PoseLength);

        AnimationClip goombaWalk = CreateClip("Goomba_Walk", new[]
        {
            Sprite("56edcd414648ccd46810c8fb8d71f38f"),
            Sprite("2ecd82c9f9059ce4d90acf918c441096"),
        }, EnemyFrame);

        AnimationClip koopaWalk = CreateClip("Koopa_Walk", new[]
        {
            Sprite("8b6997b812bbe4840ae3afbb20f2312b"),
            Sprite("abbbfac621fc9c549b0e50177934ecfc"),
        }, EnemyFrame);

        // ---- Animator controllers ----
        AnimatorController smallController = CreateMarioController("Mario_Small", smallIdle, smallRun, smallJump, smallSlide);
        AnimatorController bigController = CreateMarioController("Mario_Big", bigIdle, bigRun, bigJump, bigSlide);
        AnimatorController goombaController = CreateWalkController("Goomba", goombaWalk);
        AnimatorController koopaController = CreateWalkController("Koopa", koopaWalk);

        // ---- Rewire prefabs ----
        RewireMarioPrefab(smallController, bigController);
        RewireEnemyPrefab("Goomba", goombaController);
        RewireEnemyPrefab("Koopa", koopaController);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[AnimatorConverter] Done. Mario, Goomba and Koopa now use Animator. " +
                  "Generated assets live under Assets/Animations.");
    }

    private static Sprite Sprite(string guid)
    {
        string path = AssetDatabase.GUIDToAssetPath(guid);
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static AnimationClip CreateClip(string name, Sprite[] frames, float frameDuration)
    {
        string path = $"{ClipsDir}/{name}.anim";
        AssetDatabase.DeleteAsset(path);

        AnimationClip clip = new AnimationClip
        {
            name = name,
            frameRate = 60f,
        };

        EditorCurveBinding binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        ObjectReferenceKeyframe[] keys = new ObjectReferenceKeyframe[frames.Length];
        for (int i = 0; i < frames.Length; i++)
        {
            keys[i] = new ObjectReferenceKeyframe
            {
                time = i * frameDuration,
                value = frames[i],
            };
        }
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        settings.startTime = 0f;
        settings.stopTime = frames.Length * frameDuration;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }

    private static AnimatorController CreateMarioController(
        string name,
        AnimationClip idle,
        AnimationClip run,
        AnimationClip jump,
        AnimationClip slide)
    {
        string path = $"{ControllersDir}/{name}.controller";
        AssetDatabase.DeleteAsset(path);
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);

        controller.AddParameter("Running", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Jumping", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Sliding", AnimatorControllerParameterType.Bool);

        AnimatorStateMachine sm = controller.layers[0].stateMachine;

        AnimatorState idleState = sm.AddState("Idle", new Vector3(0f, 0f, 0f));
        idleState.motion = idle;

        AnimatorState runState = sm.AddState("Run", new Vector3(240f, 0f, 0f));
        runState.motion = run;

        AnimatorState jumpState = sm.AddState("Jump", new Vector3(0f, 120f, 0f));
        jumpState.motion = jump;

        AnimatorState slideState = sm.AddState("Slide", new Vector3(0f, -120f, 0f));
        slideState.motion = slide;

        sm.defaultState = idleState;

        // Idle <-> Run, only when airborne states are not active.
        Transition(idleState, runState, ("Running", true), ("Jumping", false), ("Sliding", false));
        Transition(runState, idleState, ("Running", false));

        // Jump has top priority.
        AnyTransition(sm, jumpState, ("Jumping", true));
        Transition(jumpState, idleState, ("Jumping", false));

        // Slide has priority over run / idle.
        AnyTransition(sm, slideState, ("Sliding", true), ("Jumping", false));
        Transition(slideState, idleState, ("Sliding", false));

        return controller;
    }

    private static AnimatorController CreateWalkController(string name, AnimationClip walk)
    {
        string path = $"{ControllersDir}/{name}.controller";
        AssetDatabase.DeleteAsset(path);
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);

        AnimatorStateMachine sm = controller.layers[0].stateMachine;
        AnimatorState walkState = sm.AddState("Walk", new Vector3(0f, 0f, 0f));
        walkState.motion = walk;
        sm.defaultState = walkState;

        return controller;
    }

    private static void Transition(AnimatorState from, AnimatorState to, params (string parameter, bool value)[] conditions)
    {
        AnimatorStateTransition transition = from.AddTransition(to);
        transition.hasExitTime = false;
        transition.duration = 0f;
        transition.canTransitionToSelf = false;

        foreach ((string parameter, bool value) in conditions)
        {
            transition.AddCondition(
                value ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot,
                0f,
                parameter);
        }
    }

    private static void AnyTransition(AnimatorStateMachine sm, AnimatorState to, params (string parameter, bool value)[] conditions)
    {
        AnimatorStateTransition transition = sm.AddAnyStateTransition(to);
        transition.hasExitTime = false;
        transition.duration = 0f;
        transition.canTransitionToSelf = false;

        foreach ((string parameter, bool value) in conditions)
        {
            transition.AddCondition(
                value ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot,
                0f,
                parameter);
        }
    }

    private static void RewireMarioPrefab(AnimatorController smallController, AnimatorController bigController)
    {
        string path = $"{PrefabsDir}/Mario.prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(path);

        try
        {
            RewireChild(root, "Small", smallController);
            RewireChild(root, "Big", bigController);
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static void RewireChild(GameObject root, string childName, AnimatorController controller)
    {
        Transform child = root.transform.Find(childName);
        if (child == null)
        {
            Debug.LogError($"[AnimatorConverter] Child '{childName}' not found in Mario prefab.");
            return;
        }

        Animator animator = child.GetComponent<Animator>();
        if (animator == null)
        {
            animator = child.gameObject.AddComponent<Animator>();
        }
        animator.runtimeAnimatorController = controller;

        AnimatedSprite legacy = child.GetComponent<AnimatedSprite>();
        if (legacy != null)
        {
            UnityEngine.Object.DestroyImmediate(legacy);
        }
    }

    private static void RewireEnemyPrefab(string prefabName, AnimatorController controller)
    {
        string path = $"{PrefabsDir}/{prefabName}.prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(path);

        try
        {
            Animator animator = root.GetComponent<Animator>();
            if (animator == null)
            {
                animator = root.AddComponent<Animator>();
            }
            animator.runtimeAnimatorController = controller;

            AnimatedSprite legacy = root.GetComponent<AnimatedSprite>();
            if (legacy != null)
            {
                UnityEngine.Object.DestroyImmediate(legacy);
            }

            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static void EnsureFolder(string parent, string child)
    {
        string path = $"{parent}/{child}";
        if (!AssetDatabase.IsValidFolder(path))
        {
            AssetDatabase.CreateFolder(parent, child);
        }
    }
}
