using UnityEngine;

/// <summary>
/// 가구 데이터 ScriptableObject
/// 가구 종류, 크기, 스킨 정보를 담고 있음
/// </summary>
[CreateAssetMenu(fileName = "FurnitureData", menuName = "Hideout/Furniture Data")]
public class FurnitureData : ScriptableObject
{
    [Header("Basic Info")]
    [Tooltip("고유 ID (예: Chair, Bed, Table)")]
    public string furnitureId;
    
    [Tooltip("표시 이름 (예: 의자, 침대, 탁자)")]
    public string furnitureName;
    
    [Header("Grid Settings")]
    [Tooltip("그리드 크기 (가로 x 세로)")]
    public Vector2Int gridSize = new Vector2Int(1, 1);
    
    [Header("Skins")]
    [Tooltip("스킨 스프라이트 배열 (인덱스 순서대로)")]
    public Sprite[] skins;
    
    [Tooltip("기본 스킨 인덱스")]
    public int defaultSkinIndex = 0;
    
    /// <summary>
    /// 유효한 스킨 인덱스인지 확인
    /// </summary>
    public bool IsValidSkinIndex(int index)
    {
        return index >= 0 && index < skins.Length;
    }
    
    /// <summary>
    /// 스킨 개수
    /// </summary>
    public int SkinCount => skins != null ? skins.Length : 0;
}
