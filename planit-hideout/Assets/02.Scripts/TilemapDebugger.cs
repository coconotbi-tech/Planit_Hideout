using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Tilemap 디버그 도구 - Ground 타일 정보 확인
/// </summary>
public class TilemapDebugger : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private Grid grid;

    private void OnDrawGizmos()
    {
        if (tilemap == null || grid == null) return;

        BoundsInt bounds = tilemap.cellBounds;
        
        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int gridPos = new Vector3Int(x, y, 0);
                
                if (tilemap.HasTile(gridPos))
                {
                    // 데이터 위치 (초록색 십자)
                    Vector3 dataPos = grid.GetCellCenterWorld(gridPos);
                    dataPos.y -= 0.25f;  // Isometric 그리드 정렬
                    Gizmos.color = Color.green;
                    Gizmos.DrawLine(dataPos + Vector3.left * 0.2f, dataPos + Vector3.right * 0.2f);
                    Gizmos.DrawLine(dataPos + Vector3.down * 0.2f, dataPos + Vector3.up * 0.2f);
                    
#if UNITY_EDITOR
                    // 그리드 좌표 표시
                    UnityEditor.Handles.Label(dataPos, $"({x},{y})", 
                        new GUIStyle() { normal = new GUIStyleState() { textColor = Color.green } });
#endif
                }
            }
        }
    }
}
