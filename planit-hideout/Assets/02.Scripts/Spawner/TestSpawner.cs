using UnityEngine;
public class TestSpawner : MonoBehaviour
{
    public Vector2Int roomSize = new Vector2Int(8, 8); // 기본값
    public FurnitureData bedData;
    public FurnitureData chairData;
    
    private bool roomGenerated = false;

    void Start()
    {
        // JavaScript에서 roomSize를 설정하지 않으면 기본값으로 방 생성
        if (!roomGenerated)
        {
            GenerateRoomWithFurniture(roomSize.x);
        }
    }

    /// <summary>
    /// JavaScript에서 호출: 방 크기 설정 및 생성
    /// </summary>
    public void SetRoomSizeFromJS(string sizeStr)
    {
        if (int.TryParse(sizeStr, out int size))
        {
            if (size >= 5 && size <= 8)
            {
                Debug.Log($"📐 JavaScript에서 방 크기 전달받음: {size}x{size}");
                GenerateRoomWithFurniture(size);
            }
            else
            {
                Debug.LogWarning($"⚠️ 유효하지 않은 크기: {size}. 기본값 사용");
                GenerateRoomWithFurniture(roomSize.x);
            }
        }
        else
        {
            Debug.LogError($"❌ 크기 파싱 실패: {sizeStr}");
            GenerateRoomWithFurniture(roomSize.x);
        }
    }

    private void GenerateRoomWithFurniture(int size)
    {
        if (roomGenerated)
        {
            Debug.LogWarning("⚠️ 방이 이미 생성되었습니다.");
            return;
        }

        // 방 생성
        RoomManager.Instance.GenerateRoom(size, size, 0);
        roomGenerated = true;

        // 썸네일 카메라 업데이트 (방 크기 변경 시)
        if (RoomDataManager.Instance != null)
        {
            RoomDataManager.Instance.UpdateThumbnailCamera(size, size);
        }

        // 침대 생성 (중앙 부근)
        int centerX = size / 2;
        int centerY = size / 2;
        
        FurnitureSpawner.Instance.SpawnFurniture(
            bedData, 
            new Vector3Int(centerX, centerY), 
            skinIndex: 0
        );
        
        // 의자 생성 (침대 옆)
        FurnitureSpawner.Instance.SpawnFurniture(
            chairData, 
            new Vector3Int(centerX + 3, centerY), 
            skinIndex: 0
        );
    }
}