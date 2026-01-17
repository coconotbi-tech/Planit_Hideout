using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

/// <summary>
/// 그리드 점유 및 타일맵 관리 싱글톤
/// Ground 타일 감지, 그리드 좌표 변환, 배치 가능 여부 검증
/// </summary>
public class GridManager : MonoBehaviour
{
    private static GridManager _instance;
    public static GridManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<GridManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("GridManager");
                    _instance = go.AddComponent<GridManager>();
                }
            }
            return _instance;
        }
    }

    [Header("Tilemap References")]
    [SerializeField] private Tilemap groundTilemap;  // Ground 타일맵
    [SerializeField] private Grid _grid;              // Grid 컴포넌트

    // Public property for other scripts
    public Grid grid => _grid;

    // 그리드 점유 상태 (그리드 좌표 → 가구)
    private Dictionary<Vector3Int, FurnitureController> gridOccupancy = new Dictionary<Vector3Int, FurnitureController>();

    //tessst
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;

        // Auto-find if not set
        if (_grid == null)
            _grid = FindObjectOfType<Grid>();
        
        if (groundTilemap == null)
        {
            // Find tilemap with "Ground" in name or tag
            foreach (var tilemap in FindObjectsOfType<Tilemap>())
            {
                if (tilemap.gameObject.name.Contains("Ground"))
                {
                    groundTilemap = tilemap;
                    break;
                }
            }
        }
    }

    /// <summary>
    /// 월드 좌표를 그리드 좌표로 변환
    /// </summary>
    public Vector3Int WorldToGrid(Vector3 worldPos)
    {
        if (_grid == null) return Vector3Int.zero;
        
        Vector3Int gridPos = _grid.WorldToCell(worldPos);
        
        return gridPos;
    }

    /// <summary>
    /// 그리드 좌표를 월드 좌표로 변환 (중심점)
    /// </summary>
    public Vector3 GridToWorld(Vector3Int gridPos)
    {
        if (_grid == null) return Vector3.zero;
        
        Vector3 worldPos = _grid.GetCellCenterWorld(gridPos);
        worldPos.y += 0.25f;  // Isometric 그리드 정렬
        
        return worldPos;
    }

    /// <summary>
    /// 해당 위치에 배치 가능한지 확인
    /// </summary>
    /// <param name="gridPos">배치 위치 (좌하단 기준)</param>
    /// <param name="size">가구 크기 (width x height)</param>
    /// <param name="exclude">체크에서 제외할 가구 (자기 자신)</param>
    public bool IsPlaceable(Vector3Int gridPos, Vector2Int size, FurnitureController exclude = null)
    {
        // 1. Ground 타일 체크
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                Vector3Int checkPos = gridPos + new Vector3Int(x, y, 0);
                
                // Ground 타일이 있는지 확인
                if (groundTilemap != null && !groundTilemap.HasTile(checkPos))
                {
                    return false;  // Ground 타일 없음
                }
            }
        }

        // 2. 다른 가구와 겹치는지 체크
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                Vector3Int checkPos = gridPos + new Vector3Int(x, y, 0);
                
                if (gridOccupancy.TryGetValue(checkPos, out FurnitureController occupyingFurniture))
                {
                    // 자기 자신이 아니면 겹침
                    if (occupyingFurniture != exclude)
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    /// <summary>
    /// 그리드 점유
    /// </summary>
    public void OccupyGrid(Vector3Int gridPos, Vector2Int size, FurnitureController furniture)
    {
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                Vector3Int occupyPos = gridPos + new Vector3Int(x, y, 0);
                gridOccupancy[occupyPos] = furniture;
            }
        }
        
        Debug.Log($"🟢 Grid Occupied: {furniture.FurnitureId} at {gridPos} (size: {size})");
    }

    /// <summary>
    /// 그리드 해제
    /// </summary>
    public void ReleaseGrid(Vector3Int gridPos, Vector2Int size)
    {
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                Vector3Int releasePos = gridPos + new Vector3Int(x, y, 0);
                gridOccupancy.Remove(releasePos);
            }
        }
        
        Debug.Log($"🔴 Grid Released: {gridPos} (size: {size})");
    }

    /// <summary>
    /// 가장 가까운 유효한 그리드 위치 찾기 (스냅)
    /// </summary>
    public Vector3Int GetNearestValidGrid(Vector3 worldPos, Vector2Int size, FurnitureController exclude = null)
    {
        Vector3Int gridPos = WorldToGrid(worldPos);
        
        // 현재 위치가 유효하면 반환
        if (IsPlaceable(gridPos, size, exclude))
        {
            return gridPos;
        }

        // 주변 탐색 (간단한 버전)
        int searchRange = 3;
        for (int range = 1; range <= searchRange; range++)
        {
            for (int dx = -range; dx <= range; dx++)
            {
                for (int dy = -range; dy <= range; dy++)
                {
                    Vector3Int checkPos = gridPos + new Vector3Int(dx, dy, 0);
                    if (IsPlaceable(checkPos, size, exclude))
                    {
                        return checkPos;
                    }
                }
            }
        }

        // 유효한 위치 못 찾음
        return gridPos;  // 원래 위치 반환
    }

    /// <summary>
    /// 디버그용: 그리드 시각화
    /// </summary>
    private void OnDrawGizmos()
    {
        if (_grid == null || groundTilemap == null) return;

        // Ground 타일맵의 실제 타일 위치 표시 (파란색)
        BoundsInt bounds = groundTilemap.cellBounds;
        
        Gizmos.color = new Color(0, 0, 1, 0.2f);  // 파란색
        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int tilePos = new Vector3Int(x, y, 0);
                if (groundTilemap.HasTile(tilePos))
                {
                    Vector3 worldPos = _grid.GetCellCenterWorld(tilePos);
                    
                    //worldPos.x -= 0.5f;
                    worldPos.y -= 0.25f;
                    
                    // 타일 경계 그리기
                    Vector3 cellSize = _grid.cellSize;
                    if (_grid.cellLayout == GridLayout.CellLayout.Isometric)
                    {
                        // Isometric 다이아몬드
                        Vector3[] vertices = new Vector3[4];
                        vertices[0] = worldPos + new Vector3(0, cellSize.y / 2, 0);
                        vertices[1] = worldPos + new Vector3(cellSize.x / 2, 0, 0);
                        vertices[2] = worldPos + new Vector3(0, -cellSize.y / 2, 0);
                        vertices[3] = worldPos + new Vector3(-cellSize.x / 2, 0, 0);
                        
                        Gizmos.DrawLine(vertices[0], vertices[1]);
                        Gizmos.DrawLine(vertices[1], vertices[2]);
                        Gizmos.DrawLine(vertices[2], vertices[3]);
                        Gizmos.DrawLine(vertices[3], vertices[0]);
                    }
                    else
                    {
                        Gizmos.DrawWireCube(worldPos, new Vector3(cellSize.x, cellSize.y, 0));
                    }
                }
            }
        }
        
        // 점유된 그리드 (빨간색 다이아몬드)
        if (gridOccupancy != null)
        {
            Gizmos.color = new Color(1, 0, 0, 0.3f);
            Vector3 cellSize = _grid.cellSize;
            
            foreach (var kvp in gridOccupancy)
            {
                Vector3 worldPos = GridToWorld(kvp.Key);
                worldPos.y -= 0.5f;  // 빨간색 다이아 오프셋
                
                // Isometric 다이아몬드로 그리기
                if (_grid.cellLayout == GridLayout.CellLayout.Isometric)
                {
                    Vector3[] vertices = new Vector3[4];
                    vertices[0] = worldPos + new Vector3(0, cellSize.y / 2, 0);
                    vertices[1] = worldPos + new Vector3(cellSize.x / 2, 0, 0);
                    vertices[2] = worldPos + new Vector3(0, -cellSize.y / 2, 0);
                    vertices[3] = worldPos + new Vector3(-cellSize.x / 2, 0, 0);
                    
                    Gizmos.DrawLine(vertices[0], vertices[1]);
                    Gizmos.DrawLine(vertices[1], vertices[2]);
                    Gizmos.DrawLine(vertices[2], vertices[3]);
                    Gizmos.DrawLine(vertices[3], vertices[0]);
                }
                else
                {
                    Gizmos.DrawWireCube(worldPos, new Vector3(cellSize.x, cellSize.y, 0));
                }
            }
        }
    }
}
