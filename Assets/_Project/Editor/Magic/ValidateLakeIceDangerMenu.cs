using System.Collections.Generic;
using Project3DGP.Game.Danger;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Lake;
using Project3DGP.Game.Scoring;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.EditorTools
{
    /// <summary>Read-only authored-scene checks for #33. Actual shot friction and Retry need Play mode.</summary>
    public static class ValidateLakeIceDangerMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Level/Lake: Validate Ice Danger", priority = MagicMenuUtil.LevelPriority + 33)]
        static void Validate()
        {
            var scene = SceneManager.GetActiveScene();
            if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null ||
                scene.path != LakeGreyboxMenu.ScenePath)
            {
                MagicMenuUtil.Log("Exit Play mode and Prefab Mode, then open L3_Lake before validating ice danger.");
                return;
            }
            var problems = Check(scene);
            if (problems.Count > 0)
            {
                Debug.LogWarning("[Magic] Lake ice danger: " + problems.Count + " check(s) need attention. " +
                                 "No objects or assets changed.\n- " + string.Join("\n- ", problems));
                return;
            }
            MagicMenuUtil.Log("Lake ice danger: authored structural checks OK. " +
                              "Play-test crack spread, actual slippery shots, the Critical final shot, Failed route drop " +
                              "and Retry reset; material values and geometry checks do not prove gameplay fairness.");
        }

        internal static List<string> Check(Scene scene)
        {
            Physics.SyncTransforms(); // Bounds must include edits made immediately before this read-only check.
            var problems = new List<string>();
            var effects = FindAll<LakeIceDanger>(scene);
            if (effects.Count != 1)
            {
                problems.Add("Expected exactly one LakeIceDanger; run Lake: Set Up Ice Danger and resolve duplicates.");
                return problems;
            }
            var effect = effects[0];
            Active(effect, scene, "LakeIceDanger", problems);
            var data = new SerializedObject(effect);
            var timers = FindAll<DangerManager>(scene);
            var danger = data.FindProperty("danger").objectReferenceValue as DangerManager;
            if (timers.Count != 1 || danger == null || timers.Count == 1 && timers[0] != danger)
                problems.Add("LakeIceDanger must reference this scene's unique DangerManager.");
            Active(danger, scene, "danger", problems);
            if (danger != null)
            {
                var config = new SerializedObject(danger).FindProperty("config").objectReferenceValue as DangerConfig;
                if (config == null || !Finite(config.StartSeconds) || config.StartSeconds <= 0f ||
                    !Finite(config.ShotCostSeconds) || config.ShotCostSeconds < 0f ||
                    !Finite(config.WarningBelowSeconds) || !Finite(config.CriticalBelowSeconds) ||
                    config.CriticalBelowSeconds < 0f || config.CriticalBelowSeconds > config.WarningBelowSeconds ||
                    config.WarningBelowSeconds > config.StartSeconds)
                    problems.Add("DangerConfig is missing or invalid. Approved initial L3 seconds: 180 / 10 / 60 / 20.");
            }
            var managers = FindAll<LevelManager>(scene);
            if (managers.Count != 1 || !managers[0].isActiveAndEnabled || managers[0].DangerManager != danger)
                problems.Add("An enabled LevelManager must reference the same DangerManager; run Add Level Systems.");
            foreach (var root in scene.GetRootGameObjects())
                foreach (var component in root.GetComponentsInChildren<MonoBehaviour>(true))
                    if (component != null && component.GetType().Name == "GolferAvatarTestWiring")
                        problems.Add("Temporary avatar wiring remains. Run Add Level Systems again after configuring the budget and prerequisites.");

            var ground = LevelSkeleton.Find(scene, "Environment/Course/Ground")?.GetComponent<Collider>();
            if (ground == null || !ground.enabled || ground.isTrigger || !ground.gameObject.activeInHierarchy)
                problems.Add("The original main Ground must keep its active solid collider.");
            var protectedObjects = new List<Transform>();
            if (ground != null) protectedObjects.Add(ground.transform);
            var expansion = LakeCourseRouteChecks.Expansion(scene);
            if (expansion != null)
                foreach (var floor in expansion.FloorSections)
                    if (floor != null && !protectedObjects.Contains(floor.transform)) protectedObjects.Add(floor.transform);
            foreach (var ball in FindAll<GolfBall>(scene)) protectedObjects.Add(ball.transform);
            foreach (var cup in FindAll<Cup>(scene)) protectedObjects.Add(cup.transform);
            foreach (var lever in FindAll<BallHitTarget>(scene)) protectedObjects.Add(lever.transform);
            var switchObject = LevelSkeleton.Find(scene, LakeGreyboxMenu.SwitchPath);
            var cupObject = LevelSkeleton.Find(scene, "Gameplay/Goal/Cup");
            if (switchObject == null) problems.Add("Missing RescueSwitch; place the Lake temporary layout before checking the final route.");
            if (cupObject != null) protectedObjects.Add(cupObject.transform);
            else problems.Add("Missing final Cup; the final shot corridor cannot be checked.");

            var cracks = References<Renderer>(data, "crackSegments", scene, problems);
            foreach (var crack in cracks)
            {
                if (Protected(crack.transform, protectedObjects))
                    problems.Add(crack.name + " is a protected gameplay object, not a crack segment.");
                if (crack.GetComponentsInChildren<Collider>(true).Length > 0)
                    problems.Add(crack.name + " crack geometry must have no colliders, including disabled colliders.");
                if (crack is LineRenderer line && !FacesIceView(line))
                    problems.Add(crack.name + " must face upward with a visible material.");
                if (crack is LineRenderer ribbon && (ribbon.sharedMaterial == null ||
                    !ribbon.sharedMaterial.HasProperty("_Reveal") || ribbon.textureMode != LineTextureMode.Stretch))
                    problems.Add(crack.name + " needs the Lake Fracture material and Stretch texture mode for gradual growth.");
                if (crack.enabled)
                    problems.Add(crack.name + " crack renderer should start disabled so Warning visibly spreads cracks.");
            }
            var early = References<LineRenderer>(data, "earlyCracks", scene, problems);
            foreach (var line in early)
                if (!cracks.Contains(line) || line.useWorldSpace || line.loop)
                    problems.Add(line.name + " must be a local, open line in Crack Segments for early growth.");
            if (expansion != null)
            {
                foreach (var point in expansion.ShotRoute)
                {
                    if (point == null || (point.name != "Bend_01" && point.name != "Bend_02" &&
                        point.name != "FinalApproach" && point.gameObject != cupObject)) continue;
                    if (!early.Exists(line => Vector3.Distance(line.transform.position, point.position) < 4f))
                        problems.Add("No early cracks near " + point.name + ". Run Lake: Set Up Ice Danger.");
                }
            }
            var camera = data.FindProperty("collapseCamera").objectReferenceValue as Camera;
            Active(camera, scene, "Collapse camera", problems);
            if (camera != null && !camera.CompareTag("MainCamera"))
                problems.Add("The deck close-up needs the main gameplay camera.");
            var spread = data.FindProperty("crackSpreadSeconds").floatValue;
            if (!Finite(spread) || spread <= 0f)
                problems.Add("Crack Spread Seconds must be finite and positive for progressive Warning cracks.");

            var critical = data.FindProperty("criticalSurface").objectReferenceValue as PhysicsMaterial;
            if (critical == null)
                problems.Add("Assign a Critical Surface physics material.");
            else if (!Finite(critical.dynamicFriction) || !Finite(critical.staticFriction) ||
                     critical.dynamicFriction < 0f || critical.staticFriction < 0f)
                problems.Add("Critical Surface needs finite non-negative friction values.");
            var slippery = References<Collider>(data, "slipperySurfaces", scene, problems);
            var edges = References<LineRenderer>(data, "criticalOutlines", scene, problems);
            foreach (var edge in edges)
                if (edge.enabled || !edge.loop || !FacesIceView(edge) || edge.GetComponent<Collider>() != null)
                    problems.Add(edge.name + " needs a hidden, closed, non-colliding Critical outline with a material.");
            foreach (var surface in slippery)
            {
                Solid(surface, "Slippery surface", problems);
                var top = surface.bounds.center + Vector3.up * surface.bounds.extents.y;
                if (!edges.Exists(edge => Vector3.Distance(edge.transform.position, top) < 0.1f))
                    problems.Add("Missing Critical outline on " + surface.name + ". Run Lake: Set Up Ice Danger.");
                if (Protected(surface.transform, protectedObjects))
                    problems.Add(surface.name + " is a protected ball/cup/switch/main Ground object; never make it slippery.");
                var original = surface.sharedMaterial;
                var dynamicFriction = original != null ? original.dynamicFriction : 0.6f;
                var staticFriction = original != null ? original.staticFriction : 0.6f;
                if (critical != null && (critical == original ||
                    critical.dynamicFriction > dynamicFriction || critical.staticFriction > staticFriction ||
                    critical.dynamicFriction >= dynamicFriction && critical.staticFriction >= staticFriction))
                    problems.Add(surface.name + " needs a Critical Surface with lower friction than its authored material.");
                if (switchObject != null && cupObject != null &&
                    (expansion != null ? LakeCourseRouteChecks.IntersectsRoute(surface.bounds, expansion.ShotRoute, 1f) :
                    InFinalCorridor(surface.bounds, switchObject.transform.position, cupObject.transform.position)))
                    problems.Add(surface.name + " overlaps the protected switch-to-cup/return corridor; keep the final shot lane solid.");
            }

            var sections = References<Transform>(data, "rescueRouteSections", scene, problems);
            var routeColliders = References<Collider>(data, "rescueRouteColliders", scene, problems);
            foreach (var section in sections)
            {
                if (Protected(section, protectedObjects))
                    problems.Add(section.name + " contains or belongs to a protected ball/cup/switch/main Ground object; never drop it.");
                if (section.GetComponentsInChildren<Renderer>(true).Length == 0)
                    problems.Add(section.name + " needs visible authored route geometry to show the collapse.");
                foreach (var other in sections)
                    if (section != other && section.IsChildOf(other))
                        problems.Add(section.name + " is nested inside another collapsing section; assign independent sections.");
                var hasCollider = false;
                foreach (var collider in routeColliders)
                    hasCollider |= collider.transform == section || collider.transform.IsChildOf(section);
                if (!hasCollider)
                    problems.Add(section.name + " needs an assigned Rescue Route Collider belonging to that section.");
            }
            foreach (var collider in routeColliders)
            {
                Solid(collider, "Rescue-route collider", problems);
                if (Protected(collider.transform, protectedObjects))
                    problems.Add(collider.name + " is a protected gameplay collider; never disable it for collapse.");
                var belongs = false;
                foreach (var section in sections)
                    belongs |= collider.transform == section || collider.transform.IsChildOf(section);
                if (!belongs)
                    problems.Add(collider.name + " must belong to an assigned Rescue Route Section.");
                if (slippery.Contains(collider))
                    problems.Add(collider.name + " is assigned as both a slippery side patch and a collapsing route collider.");
                if (ground != null && collider.bounds.min.y <= ground.bounds.max.y + 0.01f)
                    problems.Add(collider.name + " must be elevated above main Ground; the main floor stays intact when the route drops.");
            }
            var offset = data.FindProperty("collapseOffset").vector3Value;
            if (!Finite(offset.x) || !Finite(offset.y) || !Finite(offset.z) || offset.y >= 0f)
                problems.Add("Collapse Offset must be finite and drop route sections downward (negative Y).");
            return problems;
        }

        static List<T> References<T>(SerializedObject data, string field, Scene scene, List<string> problems) where T : Component
        {
            var result = new List<T>();
            var values = data.FindProperty(field);
            if (values.arraySize == 0)
                problems.Add(field + " must contain authored scene references.");
            for (var i = 0; i < values.arraySize; i++)
            {
                var value = values.GetArrayElementAtIndex(i).objectReferenceValue as T;
                if (value == null)
                    problems.Add(field + " has an empty reference at index " + i + ".");
                else if (value.gameObject.scene != scene)
                    problems.Add(field + " references " + value.name + " outside the active scene.");
                else if (result.Contains(value))
                    problems.Add(field + " references " + value.name + " more than once.");
                else
                {
                    result.Add(value);
                    if (!value.gameObject.activeInHierarchy)
                        problems.Add(field + " references inactive object " + value.name + ".");
                }
            }
            return result;
        }

        static void Active(Behaviour value, Scene scene, string field, List<string> problems)
        {
            if (value == null || value.gameObject.scene != scene || !value.isActiveAndEnabled)
                problems.Add(field + " must be enabled on an active object in L3_Lake.");
        }

        static void Solid(Collider value, string label, List<string> problems)
        {
            if (!value.enabled || value.isTrigger || !value.gameObject.activeInHierarchy)
                problems.Add(label + " " + value.name + " must be an active, enabled solid collider.");
        }

        static bool Protected(Transform value, List<Transform> protectedObjects)
        {
            foreach (var item in protectedObjects)
                if (value == item || value.IsChildOf(item) || item.IsChildOf(value))
                    return true;
            return false;
        }

        static List<T> FindAll<T>(Scene scene) where T : Component
        {
            var result = new List<T>();
            foreach (var root in scene.GetRootGameObjects())
                result.AddRange(root.GetComponentsInChildren<T>(true));
            return result;
        }

        // Conservative XZ box checks: retain the return lane and a metre around the direct final shot.
        static bool InFinalCorridor(Bounds bounds, Vector3 from, Vector3 cup)
        {
            if (bounds.max.x >= cup.x - 2f && bounds.min.x <= cup.x + 2f &&
                bounds.max.z >= Mathf.Min(from.z, cup.z) && bounds.min.z <= Mathf.Max(from.z, cup.z))
                return true;
            var tMin = 0f;
            var tMax = 1f;
            return Clip(from.x, cup.x - from.x, bounds.min.x - 1f, bounds.max.x + 1f, ref tMin, ref tMax) &&
                   Clip(from.z, cup.z - from.z, bounds.min.z - 1f, bounds.max.z + 1f, ref tMin, ref tMax);
        }

        static bool Clip(float start, float direction, float min, float max, ref float tMin, ref float tMax)
        {
            if (Mathf.Abs(direction) < 0.00001f)
                return start >= min && start <= max;
            var enter = (min - start) / direction;
            var leave = (max - start) / direction;
            if (enter > leave) (enter, leave) = (leave, enter);
            tMin = Mathf.Max(tMin, enter);
            tMax = Mathf.Min(tMax, leave);
            return tMin <= tMax;
        }

        // A TransformZ ribbon faces local -Z. Back-face culling hides downward ribbons from the player.
        static bool FacesIceView(LineRenderer line) => line.sharedMaterial != null && line.positionCount >= 2 &&
            line.widthMultiplier > 0f && (line.alignment != LineAlignment.TransformZ || line.transform.forward.y < -0.9f ||
            line.sharedMaterial.HasProperty("_Cull") && line.sharedMaterial.GetFloat("_Cull") == 0f);

        static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
