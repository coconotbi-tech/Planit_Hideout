using UnityEngine;
using System.Collections.Generic;
using System.Runtime.InteropServices;

/// <summary>
/// 모든 가구를 관리하는 싱글톤 매니저
/// GameObject 이름 제약 없이 ID로 효율적으로 관리
/// </summary>
public class FurnitureManager : MonoBehaviour
{
    private static FurnitureManager _instance;
    public static FurnitureManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<FurnitureManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("FurnitureManager");
                    _instance = go.AddComponent<FurnitureManager>();
                    DontDestroyOnLoad(go);
                }
            }
            return _instance;
        }
    }

    // 모든 가구를 ID로 관리
    private Dictionary<string, FurnitureController> furnitureDict = new Dictionary<string, FurnitureController>();

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// 가구 등록
    /// </summary>
    public void RegisterFurniture(string id, FurnitureController controller)
    {
        if (furnitureDict.ContainsKey(id))
        {
            Debug.LogWarning($"⚠️ {id} 이미 등록됨. 덮어쓰기.");
            furnitureDict[id] = controller;
        }
        else
        {
            furnitureDict.Add(id, controller);
            Debug.Log($"✅ {id} 가구 등록 완료");
        }
    }

    /// <summary>
    /// 가구 해제
    /// </summary>
    public void UnregisterFurniture(string id)
    {
        if (furnitureDict.ContainsKey(id))
        {
            furnitureDict.Remove(id);
            Debug.Log($"🗑️ {id} 가구 해제");
        }
    }

    /// <summary>
    /// 그리드 좌표와 스킨으로 저장 (WebGL 빌드용)
    /// </summary>
    public void SaveFurnitureGridPosition(string furnitureId, Vector3Int gridPos)
    {
        // 현재 스킨 인덱스 가져오기
        int skinIndex = 0;
        if (furnitureDict.TryGetValue(furnitureId, out FurnitureController controller))
        {
            skinIndex = controller.CurrentSkinIndex;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        SendGridPositionToJS(furnitureId, gridPos.x, gridPos.y, gridPos.z, skinIndex);
#else
        Debug.Log($"[테스트] {furnitureId} 그리드 저장: {gridPos}, 스킨: {skinIndex}");
#endif

        // 가구 이동 시 자동 저장 예약 (디바운싱)
        if (RoomDataManager.Instance != null)
        {
            RoomDataManager.Instance.MarkDirtyAndScheduleSave();
        }
    }

    /// <summary>
    /// 레거시: 월드 좌표로 저장 (사용 안 함)
    /// </summary>
    public void SaveFurniturePosition(string furnitureId, float posX, float posY)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        SendPositionToJS(furnitureId, posX, posY);
#else
        Debug.Log($"[테스트] {furnitureId} 저장: X={posX:F2}, Y={posY:F2}");
#endif
    }

    /// <summary>
    /// JavaScript에서 호출: 가구 위치 로드 요청
    /// </summary>
    public void RequestFurniturePosition(string furnitureId)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        Application.ExternalCall("LoadFurniturePosition", furnitureId);
#else
        Debug.Log($"[에디터] {furnitureId} 위치 로드 요청 (Firebase 연결 불가)");
#endif
    }

    /// <summary>
    /// JavaScript에서 호출: 로드된 그리드 위치 및 스킨 적용
    /// </summary>
    public void SetFurniturePosition(string jsonData)
    {
        try
        {
            var wrapper = JsonUtility.FromJson<FurnitureGridPositionWrapper>(jsonData);
            
            if (furnitureDict.TryGetValue(wrapper.id, out FurnitureController controller))
            {
                // 그리드 위치 설정
                Vector3Int gridPos = new Vector3Int(wrapper.gridX, wrapper.gridY, 0);
                controller.SetGridPosition(gridPos);
                
                // 스킨 설정 (데이터가 있으면)
                if (wrapper.skinIndex >= 0)
                {
                    controller.ChangeSkin(wrapper.skinIndex);
                }
                
                Debug.Log($"📥 {wrapper.id} 데이터 로드: {gridPos}, 스킨: {wrapper.skinIndex}");
            }
            else
            {
                Debug.LogWarning($"⚠️ {wrapper.id} 가구를 찾을 수 없음");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"❌ JSON 파싱 실패: {e.Message}");
        }
    }

    // JavaScript 통신용
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void SendGridPositionToJS(string furnitureId, int gridX, int gridY, int gridZ, int skinIndex);
    
    [DllImport("__Internal")]
    private static extern void SendPositionToJS(string furnitureId, float posX, float posY);
#endif

    [System.Serializable]
    private class FurnitureGridPositionWrapper
    {
        public string id;
        public int gridX;
        public int gridY;
        public int skinIndex = 0;  // 스킨 인덱스 추가
    }
    
    [System.Serializable]
    private class FurniturePositionWrapper
    {
        public string id;
        public float x;
        public float y;
    }
}
