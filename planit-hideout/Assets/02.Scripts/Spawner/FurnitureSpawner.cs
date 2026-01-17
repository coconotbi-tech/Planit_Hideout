using UnityEngine;

/// <summary>
/// 가구 생성 및 관리 시스템
/// FurnitureData를 기반으로 가구 인스턴스를 생성
/// </summary>
public class FurnitureSpawner : MonoBehaviour
{
    private static FurnitureSpawner _instance;
    public static FurnitureSpawner Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<FurnitureSpawner>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("FurnitureSpawner");
                    _instance = go.AddComponent<FurnitureSpawner>();
                }
            }
            return _instance;
        }
    }

    [Header("Prefabs")]
    [SerializeField] private GameObject furniturePrefab;  // 범용 가구 프리팹
    
    [Header("Container")]
    [SerializeField] private Transform furnitureContainer;  // 가구들의 부모 Transform

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        
        // 컨테이너 자동 생성
        if (furnitureContainer == null)
        {
            GameObject container = new GameObject("Furnitures");
            furnitureContainer = container.transform;
        }
    }

    /// <summary>
    /// 가구 생성
    /// </summary>
    /// <param name="data">가구 데이터</param>
    /// <param name="gridPos">그리드 위치</param>
    /// <param name="skinIndex">스킨 인덱스</param>
    /// <returns>생성된 FurnitureController</returns>
    public FurnitureController SpawnFurniture(FurnitureData data, Vector3Int gridPos, int skinIndex = -1)
    {
        if (data == null)
        {
            Debug.LogError("❌ FurnitureData가 null입니다!");
            return null;
        }

        if (furniturePrefab == null)
        {
            Debug.LogError("❌ FurniturePrefab이 할당되지 않았습니다!");
            return null;
        }

        // 스킨 인덱스 검증 (기본값 사용)
        if (skinIndex < 0 || !data.IsValidSkinIndex(skinIndex))
        {
            skinIndex = data.defaultSkinIndex;
        }

        // 가구 인스턴스 생성
        GameObject furnitureObj = Instantiate(furniturePrefab, furnitureContainer);
        furnitureObj.name = $"{data.furnitureName}_{data.furnitureId}";

        // FurnitureController 초기화
        FurnitureController controller = furnitureObj.GetComponent<FurnitureController>();
        if (controller == null)
        {
            Debug.LogError($"❌ {furniturePrefab.name}에 FurnitureController가 없습니다!");
            Destroy(furnitureObj);
            return null;
        }

        controller.Initialize(data, skinIndex);
        controller.SetGridPosition(gridPos);

        Debug.Log($"✅ 가구 생성: {data.furnitureName} (스킨: {skinIndex}) at {gridPos}");
        
        return controller;
    }

    /// <summary>
    /// 가구 제거
    /// </summary>
    public void RemoveFurniture(FurnitureController furniture)
    {
        if (furniture != null)
        {
            Destroy(furniture.gameObject);
        }
    }

    /// <summary>
    /// 모든 가구 제거
    /// </summary>
    public void ClearAllFurniture()
    {
        if (furnitureContainer != null)
        {
            foreach (Transform child in furnitureContainer)
            {
                Destroy(child.gameObject);
            }
        }
    }
}
