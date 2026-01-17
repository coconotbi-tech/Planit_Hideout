using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// 방 크기 및 타일 스킨 관리 시스템
/// 동적으로 방 크기를 변경하고 타일 스킨을 교체
/// </summary>
public class RoomManager : MonoBehaviour
{
    private static RoomManager _instance;
    public static RoomManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<RoomManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("RoomManager");
                    _instance = go.AddComponent<RoomManager>();
                }
            }
            return _instance;
        }
    }

    [Header("Tilemap References")]
    [SerializeField] private Tilemap groundTilemap;
    [SerializeField] private Grid grid;
    
    [Header("Tile Skins")]
    [SerializeField] private TileBase[] tileSkins;  // 타일 스킨 배열
    
    // 현재 방 설정
    private Vector2Int roomSize = new Vector2Int(10, 10);
    private int currentTileSkinIndex = 0;

    // Public properties
    public Vector2Int RoomSize => roomSize;
    public Vector2Int CurrentRoomSize => roomSize; // RoomDataManager에서 사용
    public int CurrentTileSkinIndex => currentTileSkinIndex;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;

        // Auto-find if not set
        if (grid == null)
            grid = FindObjectOfType<Grid>();
        
        if (groundTilemap == null)
        {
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
    /// 방 생성 (크기 + 스킨)
    /// </summary>
    public void GenerateRoom(int width, int height, int tileSkinIndex = 0)
    {
        if (groundTilemap == null)
        {
            Debug.LogError("❌ Ground Tilemap이 할당되지 않았습니다!");
            return;
        }

        if (tileSkins == null || tileSkins.Length == 0)
        {
            Debug.LogError("❌ Tile Skins이 할당되지 않았습니다!");
            return;
        }

        // 스킨 인덱스 검증
        if (tileSkinIndex < 0 || tileSkinIndex >= tileSkins.Length)
        {
            Debug.LogWarning($"⚠️ 유효하지 않은 tileSkinIndex: {tileSkinIndex}. 기본값(0) 사용");
            tileSkinIndex = 0;
        }

        roomSize = new Vector2Int(width, height);
        currentTileSkinIndex = tileSkinIndex;

        // 기존 타일 제거
        groundTilemap.ClearAllTiles();

        // 선택된 타일 스킨
        TileBase selectedTile = tileSkins[tileSkinIndex];

        // 타일 생성
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                groundTilemap.SetTile(pos, selectedTile);
            }
        }

        Debug.Log($"🏠 방 생성: {width}x{height}, 타일 스킨: {tileSkinIndex}");
    }

    /// <summary>
    /// 타일 스킨만 변경 (방 크기 유지)
    /// </summary>
    public void ChangeTileSkin(int tileSkinIndex)
    {
        GenerateRoom(roomSize.x, roomSize.y, tileSkinIndex);
    }

    /// <summary>
    /// 방 크기만 변경 (스킨 유지)
    /// </summary>
    public void ChangeRoomSize(int width, int height)
    {
        GenerateRoom(width, height, currentTileSkinIndex);
    }

    /// <summary>
    /// 특정 위치에 Ground 타일이 있는지 확인
    /// </summary>
    public bool HasGroundTile(Vector3Int gridPos)
    {
        return groundTilemap != null && groundTilemap.HasTile(gridPos);
    }

    /// <summary>
    /// 방 경계 내에 있는지 확인
    /// </summary>
    public bool IsInRoomBounds(Vector3Int gridPos)
    {
        return gridPos.x >= 0 && gridPos.x < roomSize.x &&
               gridPos.y >= 0 && gridPos.y < roomSize.y;
    }
}
