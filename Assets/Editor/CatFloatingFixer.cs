#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class CatFloatingFixer
{
    private const string SessionKey = "H1_CatFloatingFixed_v1";

    static CatFloatingFixer()
    {
        EditorApplication.delayCall += TryAutoFixOnce;
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredEditMode)
        {
            TryAutoFixOnce();
        }
    }

    private static void TryAutoFixOnce()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        if (SessionState.GetBool(SessionKey, false))
            return;

        Scene activeScene = SceneManager.GetActiveScene();
        if (!activeScene.IsValid() || !activeScene.isLoaded)
            return;

        SessionState.SetBool(SessionKey, true);
        ApplyFixes(logWhenUnchanged: false);
    }

    [MenuItem("Tools/고양이 공중부양 수정 (Fix Cat Floating)")]
    public static void FixFromMenu()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("[CatFloatingFixer] 플레이 모드를 종료한 뒤 실행해 주세요.");
            return;
        }

        ApplyFixes(logWhenUnchanged: true);
    }

    private static void ApplyFixes(bool logWhenUnchanged)
    {
        int fixedConvexCount = 0;
        int fixedCatCount = 0;

        // 1. 정적 배경/바닥(Plane (1), su 1 등 Rigidbody가 없는 오브젝트)의 MeshCollider에서 Convex 해제
        //    평면이나 오목한 지형에 Convex가 켜져 있으면 물리 충돌체가 허공으로 부풀어 올라 고양이가 공중에 뜹니다.
        MeshCollider[] meshColliders = Object.FindObjectsByType<MeshCollider>(FindObjectsInactive.Include);
        foreach (MeshCollider mc in meshColliders)
        {
            if (mc == null) continue;
            if (mc.convex && !mc.isTrigger && mc.GetComponentInParent<Rigidbody>() == null)
            {
                Undo.RecordObject(mc, "Disable Convex on Static MeshCollider");
                mc.convex = false;
                EditorUtility.SetDirty(mc);
                fixedConvexCount++;
            }
        }

        // 2. Cat_05 (PlayerNewInput)의 Rigidbody 및 CapsuleCollider를 발바닥(로컬 Y=0) 기준으로 정확히 맞춤
        PlayerNewInput[] players = Object.FindObjectsByType<PlayerNewInput>(FindObjectsInactive.Include);
        foreach (PlayerNewInput player in players)
        {
            if (player == null) continue;
            GameObject go = player.gameObject;

            Rigidbody rb = go.GetComponent<Rigidbody>();
            if (rb == null)
            {
                rb = Undo.AddComponent<Rigidbody>(go);
            }
            else
            {
                Undo.RecordObject(rb, "Configure Cat Rigidbody");
            }

            rb.useGravity = true;
            rb.isKinematic = false;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            EditorUtility.SetDirty(rb);

            CapsuleCollider cap = go.GetComponent<CapsuleCollider>();
            if (cap == null && go.GetComponent<Collider>() == null)
            {
                cap = Undo.AddComponent<CapsuleCollider>(go);
            }
            else if (cap != null)
            {
                Undo.RecordObject(cap, "Configure Cat CapsuleCollider");
            }

            if (cap != null)
            {
                cap.direction = 2; // Z축 (고양이 앞뒤 방향)
                cap.radius = 0.12f;
                cap.height = 0.50f;
                cap.center = new Vector3(0f, 0.12f, 0f); // center.y == radius -> 하단이 발바닥(Y=0)에 일치
                EditorUtility.SetDirty(cap);
            }

            Physics.SyncTransforms();

            // 바닥 높이에 맞춰 고양이 Y 좌표 스냅
            float scaleY = Mathf.Max(0.1f, go.transform.lossyScale.y);
            Vector3 rayOrigin = go.transform.position + Vector3.up * (1.0f * scaleY);
            RaycastHit[] hits = Physics.RaycastAll(rayOrigin, Vector3.down, 5.0f * scaleY, ~0, QueryTriggerInteraction.Ignore);

            float bestDist = float.MaxValue;
            float targetY = go.transform.position.y;
            bool hitGround = false;

            foreach (RaycastHit hit in hits)
            {
                if (hit.collider == null || hit.collider.transform.IsChildOf(go.transform))
                    continue;

                if (hit.distance < bestDist)
                {
                    bestDist = hit.distance;
                    targetY = hit.point.y;
                    hitGround = true;
                }
            }

            if (hitGround && Mathf.Abs(go.transform.position.y - targetY) > 0.0005f)
            {
                Undo.RecordObject(go.transform, "Snap Cat to Ground");
                Vector3 pos = go.transform.position;
                pos.y = targetY;
                go.transform.position = pos;
                EditorUtility.SetDirty(go.transform);
            }

            fixedCatCount++;
        }

        if (fixedConvexCount > 0 || fixedCatCount > 0)
        {
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log($"[CatFloatingFixer] 고양이 공중부양 수정 완료: 정적 MeshCollider Convex 해제 {fixedConvexCount}개, 플레이어 콜라이더/물리 보정 {fixedCatCount}개. (Ctrl+S로 씬을 저장해 주세요)");
        }
        else if (logWhenUnchanged)
        {
            Debug.Log("[CatFloatingFixer] 이미 모든 설정이 정상적으로 적용되어 있습니다.");
        }
    }
}
#endif
