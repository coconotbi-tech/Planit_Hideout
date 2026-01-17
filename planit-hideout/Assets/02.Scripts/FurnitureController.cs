using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 그리드 기반 가구 드래그 & 배치 컨트롤러
/// 타일맵 스냅, 겹침 검사, 시각적 피드백 포함
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class FurnitureController : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Furniture Data")]
    [SerializeField] private FurnitureData furnitureData;  // 가구 데이터
    
    [Header("Visual")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    // 런타임 데이터
    private string furnitureId;
    private Vector2Int gridSize;
    private int currentSkinIndex = 0;
    
    // 그리드 상태
    private Vector3Int currentGridPos;
    private Vector3Int originalGridPos;
    private bool isValidPlacement = true;
    
    // 드래그 상태
    private bool isDragging = false;
    private Camera mainCamera;
    
    // 색상
    private Color originalColor;
    private static readonly Color invalidColor = Color.red;
    private const float draggingAlpha = 0.5f;

    // Public properties
    public string FurnitureId => furnitureId;
    public Vector3Int CurrentGridPos => currentGridPos;
    public Vector2Int GridSize => gridSize;
    public int CurrentSkinIndex => currentSkinIndex;
    public FurnitureData Data => furnitureData;

    private void Awake()
    {
        mainCamera = Camera.main;
        
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        
        originalColor = spriteRenderer.color;
    }

    /// <summary>
    /// 가구 초기화 (FurnitureSpawner에서 호출)
    /// </summary>
    public void Initialize(FurnitureData data, int skinIndex = 0)
    {
        if (data == null)
        {
            Debug.LogError("❌ FurnitureData가 null입니다!");
            return;
        }

        furnitureData = data;
        furnitureId = data.furnitureId;
        gridSize = data.gridSize;
        
        // 스킨 적용
        ChangeSkin(skinIndex);
        
        // FurnitureManager에 등록
        FurnitureManager.Instance.RegisterFurniture(furnitureId, this);
        
        Debug.Log($"✅ {data.furnitureName} 초기화: 스킨 {skinIndex}");
    }
    
    private void Start()
    {
        // 레거시 지원: FurnitureData가 없으면 경고
        if (furnitureData == null)
        {
            Debug.LogWarning($"⚠️ {gameObject.name}에 FurnitureData가 없습니다. Initialize()를 호출하세요.");
            return;
        }
        
        // 초기 그리드 위치 설정
        currentGridPos = GridManager.Instance.WorldToGrid(transform.position);
        originalGridPos = currentGridPos;
        
        // 그리드 점유
        GridManager.Instance.OccupyGrid(currentGridPos, gridSize, this);
        
        // Sorting Order 설정
        UpdateSortingOrder();
        
        // Firebase에서 위치 로드 요청
        FurnitureManager.Instance.RequestFurniturePosition(furnitureId);
    }
    
    /// <summary>
    /// 스킨 변경
    /// </summary>
    public void ChangeSkin(int skinIndex)
    {
        if (furnitureData == null)
        {
            Debug.LogError("❌ FurnitureData가 없습니다!");
            return;
        }

        if (!furnitureData.IsValidSkinIndex(skinIndex))
        {
            Debug.LogWarning($"⚠️ 유효하지 않은 스킨 인덱스: {skinIndex}. 기본값 사용");
            skinIndex = furnitureData.defaultSkinIndex;
        }

        currentSkinIndex = skinIndex;
        ApplySkin();
    }
    
    /// <summary>
    /// 현재 스킨을 SpriteRenderer에 적용
    /// </summary>
    private void ApplySkin()
    {
        if (furnitureData == null || spriteRenderer == null) return;
        
        if (furnitureData.skins != null && currentSkinIndex < furnitureData.skins.Length)
        {
            spriteRenderer.sprite = furnitureData.skins[currentSkinIndex];
            originalColor = spriteRenderer.color;  // 색상 업데이트
        }
    }

    private void OnDestroy()
    {
        // 그리드 해제
        if (GridManager.Instance != null)
            GridManager.Instance.ReleaseGrid(currentGridPos, gridSize);
        
        // Manager에서 해제
        if (FurnitureManager.Instance != null)
            FurnitureManager.Instance.UnregisterFurniture(furnitureId);
    }

    #region Drag Handlers

    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log($"👆 {furnitureId} 터치 감지!");
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
        
        // 원래 위치 저장
        originalGridPos = currentGridPos;
        
        // 그리드 해제 (드래그 중에는 점유 해제)
        GridManager.Instance.ReleaseGrid(currentGridPos, gridSize);
        
        // 시각적 피드백: 알파 0.5
        UpdateVisuals(true, true);
        
        Debug.Log($"🖱️ {furnitureId} 드래그 시작! 원래 위치: {originalGridPos}");
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging) return;
        
        // 마우스 위치 → 월드 좌표
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(
            new Vector3(eventData.position.x, eventData.position.y, -mainCamera.transform.position.z)
        );
        worldPos.z = 0;
        
        // 월드 좌표 → 그리드 좌표
        Vector3Int targetGridPos = GridManager.Instance.WorldToGrid(worldPos);
        
        // 배치 가능 여부 확인
        isValidPlacement = GridManager.Instance.IsPlaceable(targetGridPos, gridSize, this);
        
        // 그리드 중심으로 스냅
        Vector3 snappedPos = GridManager.Instance.GridToWorld(targetGridPos);
        transform.position = snappedPos;
        
        // 임시로 현재 그리드 위치 업데이트
        currentGridPos = targetGridPos;
        
        // 시각적 피드백 업데이트
        UpdateVisuals(isValidPlacement, true);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isDragging) return;
        
        isDragging = false;
        
        if (isValidPlacement)
        {
            // 배치 성공: 현재 위치에 확정
            GridManager.Instance.OccupyGrid(currentGridPos, gridSize, this);
            
            // Sorting Order 업데이트
            UpdateSortingOrder();
            
            // Firebase 저장
            FurnitureManager.Instance.SaveFurnitureGridPosition(furnitureId, currentGridPos);
            
            Debug.Log($"✅ {furnitureId} 배치 완료: {currentGridPos}");
        }
        else
        {
            // 배치 실패: 원래 위치로 복귀
            currentGridPos = originalGridPos;
            Vector3 originalWorldPos = GridManager.Instance.GridToWorld(originalGridPos);
            transform.position = originalWorldPos;
            
            // 원래 위치 다시 점유
            GridManager.Instance.OccupyGrid(currentGridPos, gridSize, this);
            
            Debug.Log($"❌ {furnitureId} 배치 실패! 원래 위치로 복귀: {currentGridPos}");
        }
        
        // 시각적 피드백: 정상 상태로
        UpdateVisuals(true, false);
    }

    #endregion

    #region Visual Feedback

    /// <summary>
    /// 시각적 피드백 업데이트
    /// </summary>
    private void UpdateVisuals(bool isValid, bool isDragging)
    {
        Color color = originalColor;
        
        if (isDragging)
        {
            // 드래그 중: 알파 0.5
            color.a = draggingAlpha;
            
            // 배치 불가: 빨간색
            if (!isValid)
            {
                color = invalidColor;
                color.a = draggingAlpha;
            }
        }
        else
        {
            // 정상 상태: 알파 1.0, 원래 색상
            color.a = 1.0f;
        }
        
        spriteRenderer.color = color;
    }

    /// <summary>
    /// Isometric Sorting Order 업데이트 (X가 낮을수록, 최상단 Y가 낮을수록 앞에 표시)
    /// </summary>
    private void UpdateSortingOrder()
    {
        if (spriteRenderer != null)
        {
            // 가구가 점유하는 최상단(최대) Y 좌표 계산
            int maxY = currentGridPos.y + gridSize.y - 1;
            
            // X축을 주 기준, Y축을 보조 기준으로 Depth Sorting
            // Unity Sorting Order: 높을수록 앞에 표시됨
            // X가 낮을수록(음수) 앞, Y가 낮을수록(음수) 앞
            spriteRenderer.sortingOrder = -currentGridPos.x * 1000 - maxY;
            
            Debug.Log($"🔢 {furnitureId} Sorting Order: {spriteRenderer.sortingOrder} (Grid: {currentGridPos}, MaxY: {maxY})");
        }
    }

    #endregion

    #region Position Management

    /// <summary>
    /// 그리드 위치로 직접 설정 (Firebase 로드 시 사용)
    /// </summary>
    public void SetGridPosition(Vector3Int gridPos)
    {
        // 기존 위치 해제
        GridManager.Instance.ReleaseGrid(currentGridPos, gridSize);
        
        // 새 위치로 이동
        currentGridPos = gridPos;
        Vector3 worldPos = GridManager.Instance.GridToWorld(gridPos);
        transform.position = worldPos;
        
        // 새 위치 점유
        GridManager.Instance.OccupyGrid(currentGridPos, gridSize, this);
        
        // Sorting Order 업데이트
        UpdateSortingOrder();
        
        Debug.Log($"📥 {furnitureId} 그리드 위치 설정: {gridPos}");
    }

    #endregion

    #region Gizmos

    private void OnDrawGizmosSelected()
    {
        if (GridManager.Instance == null || GridManager.Instance.grid == null)
            return;
        
        Grid grid = GridManager.Instance.grid;
        
        // 가구가 점유하는 각 그리드 셀을 그리기
        Color gizmoColor = isDragging ? (isValidPlacement ? Color.green : Color.red) : Color.yellow;
        gizmoColor.a = 0.3f;
        
        // Grid의 좌표 변환 사용 (Isometric 자동 처리)
        for (int x = 0; x < gridSize.x; x++)
        {
            for (int y = 0; y < gridSize.y; y++)
            {
                Vector3Int cellPos = currentGridPos + new Vector3Int(x, y, 0);
                Vector3 cellCenter = GridManager.Instance.GridToWorld(cellPos);
                //cellCenter.x += 1.0f;
                cellCenter.y -= 0.5f;
                Vector3 cellSize = grid.cellSize;
                
                // Isometric: 다이아몬드
                if (grid.cellLayout == GridLayout.CellLayout.Isometric)
                {
                    Vector3[] vertices = new Vector3[4];
                    vertices[0] = cellCenter + new Vector3(0, cellSize.y / 2, 0);          // 위
                    vertices[1] = cellCenter + new Vector3(cellSize.x / 2, 0, 0);          // 오른쪽
                    vertices[2] = cellCenter + new Vector3(0, -cellSize.y / 2, 0);         // 아래
                    vertices[3] = cellCenter + new Vector3(-cellSize.x / 2, 0, 0);         // 왼쪽
                    
                    Gizmos.color = gizmoColor;
                    Gizmos.DrawLine(vertices[0], vertices[1]);
                    Gizmos.DrawLine(vertices[1], vertices[2]);
                    Gizmos.DrawLine(vertices[2], vertices[3]);
                    Gizmos.DrawLine(vertices[3], vertices[0]);
                    
#if UNITY_EDITOR
                    UnityEditor.Handles.DrawSolidRectangleWithOutline(vertices, gizmoColor, Color.clear);
#endif
                }
                // Rectangular: 사각형
                else
                {
                    Gizmos.color = gizmoColor;
                    Gizmos.DrawWireCube(cellCenter, new Vector3(cellSize.x, cellSize.y, 0));
                }
            }
        }
        
#if UNITY_EDITOR
        // 가구 ID 표시
        UnityEditor.Handles.Label(
            transform.position + Vector3.up * 0.5f,
            $"{furnitureId} ({gridSize.x}x{gridSize.y})",
            new GUIStyle() { normal = new GUIStyleState() { textColor = Color.white } }
        );
#endif
    }

    /// <summary>
    /// 그리드 셀을 정확하게 그리기 (Isometric 지원)
    /// </summary>
    private void DrawGridCell(Grid grid, Vector3Int cellPos, Color color)
    {
        Gizmos.color = color;
        
        // 셀의 네 꼭짓점 계산 (Isometric 레이아웃 자동 반영)
        Vector3 cellCenter = grid.GetCellCenterWorld(cellPos);
        Vector3 cellSize = grid.cellSize;
        
        // Isometric의 경우 다이아몬드 모양으로 그리기
        if (grid.cellLayout == GridLayout.CellLayout.Isometric)
        {
            Vector3[] vertices = new Vector3[4];
            vertices[0] = cellCenter + new Vector3(0, cellSize.y / 2, 0);          // 위
            vertices[1] = cellCenter + new Vector3(cellSize.x / 2, 0, 0);          // 오른쪽
            vertices[2] = cellCenter + new Vector3(0, -cellSize.y / 2, 0);         // 아래
            vertices[3] = cellCenter + new Vector3(-cellSize.x / 2, 0, 0);         // 왼쪽
            
            // 다이아몬드 그리기
            Gizmos.DrawLine(vertices[0], vertices[1]);
            Gizmos.DrawLine(vertices[1], vertices[2]);
            Gizmos.DrawLine(vertices[2], vertices[3]);
            Gizmos.DrawLine(vertices[3], vertices[0]);
            
#if UNITY_EDITOR
            // 채우기 (투명)
            UnityEditor.Handles.DrawSolidRectangleWithOutline(vertices, color, Color.clear);
#endif
        }
        else
        {
            // Rectangular는 기본 큐브
            Gizmos.DrawWireCube(cellCenter, new Vector3(cellSize.x, cellSize.y, 0));
        }
    }

    #endregion
}
