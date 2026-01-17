using System.Collections;
using UnityEngine;
using System.Runtime.InteropServices;

public class RoomDataManager : MonoBehaviour
{
    public static RoomDataManager Instance { get; private set; }

    [DllImport("__Internal")]
    private static extern void CaptureAndSaveThumbnail(string roomId, string base64Image);

    [DllImport("__Internal")]
    private static extern void UpdateRoomTimestamp(string roomId);

    [Header("Thumbnail Camera")]
    [Tooltip("씬에 미리 배치된 썸네일 카메라 (방 정중앙 위치)")]
    public Camera thumbnailCamera;

    [Tooltip("썸네일 해상도 (정사각형) - Firestore Base64 저장용으로 작게")]
    public int thumbnailResolution = 256;

    private string currentRoomId = "";
    private bool isNewRoom = false;
    private bool isDirty = false; // 변경사항이 있는지 추적
    private Coroutine autoSaveCoroutine = null;

    [Header("Auto-Save Settings")]
    [Tooltip("가구 이동 후 몇 초 뒤에 자동 저장할지 (디바운싱)")]
    public float autoSaveDelay = 5f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnApplicationQuit()
    {
        // 앱 종료 시 저장
        if (!string.IsNullOrEmpty(currentRoomId) && isDirty)
        {
            Debug.Log("📱 앱 종료 - 마지막 저장 시작");
            SaveThumbnailImmediate();
        }
    }

    /// <summary>
    /// JavaScript에서 호출: 기존 방 로드
    /// </summary>
    public void LoadRoom(string roomId)
    {
        currentRoomId = roomId;
        isNewRoom = false;
        isDirty = false;
        Debug.Log($"✅ 방 로드: {roomId}");

        // 방에 들어올 때 시간 업데이트
#if UNITY_WEBGL && !UNITY_EDITOR
        UpdateRoomTimestamp(roomId);
#endif
    }

    /// <summary>
    /// TestSpawner에서 호출: 새 방 생성 시
    /// </summary>
    public void SetNewRoom(string roomId)
    {
        currentRoomId = roomId;
        isNewRoom = true;
        isDirty = true; // 새 방은 항상 저장 필요
        Debug.Log($"✅ 새 방 생성: {roomId}");
        
        // 새 방 생성 시 즉시 저장 (초기 상태 캡처)
        MarkDirtyAndScheduleSave();
    }

    /// <summary>
    /// 가구 이동/배치 시 FurnitureManager에서 호출
    /// </summary>
    public void MarkDirtyAndScheduleSave()
    {
        if (string.IsNullOrEmpty(currentRoomId))
        {
            Debug.LogWarning("⚠️ roomId가 없어서 자동 저장을 건너뜁니다");
            return;
        }

        isDirty = true;

        // 기존 저장 예약이 있으면 취소 (디바운싱)
        if (autoSaveCoroutine != null)
        {
            StopCoroutine(autoSaveCoroutine);
        }

        // 새로운 저장 예약
        autoSaveCoroutine = StartCoroutine(AutoSaveAfterDelay());
    }

    private IEnumerator AutoSaveAfterDelay()
    {
        Debug.Log($"⏱️ {autoSaveDelay}초 후 자동 저장 예약됨");
        yield return new WaitForSeconds(autoSaveDelay);

        Debug.Log("💾 자동 저장 시작");
        yield return StartCoroutine(CaptureAndSaveThumbnailCoroutine());
        
        isDirty = false;
        autoSaveCoroutine = null;
    }

    /// <summary>
    /// 썸네일 캡처 및 저장 (코루틴)
    /// </summary>
    private IEnumerator CaptureAndSaveThumbnailCoroutine()
    {
        Debug.Log("📸 스크린샷 준비 중...");

        // 썸네일 카메라 확인
        if (thumbnailCamera == null)
        {
            Debug.LogError("❌ 썸네일 카메라가 설정되지 않았습니다! Inspector에서 할당해주세요.");
            yield break;
        }

        // 썸네일 카메라 일시적으로 활성화
        bool wasEnabled = thumbnailCamera.gameObject.activeSelf;
        thumbnailCamera.gameObject.SetActive(true);
        
        // 프레임 대기 (카메라 활성화 반영)
        yield return null;

        // RenderTexture 생성
        RenderTexture renderTexture = new RenderTexture(thumbnailResolution, thumbnailResolution, 24);
        thumbnailCamera.targetTexture = renderTexture;

        // 카메라 렌더링
        thumbnailCamera.Render();

        // RenderTexture를 Texture2D로 변환
        RenderTexture.active = renderTexture;
        Texture2D screenshot = new Texture2D(thumbnailResolution, thumbnailResolution, TextureFormat.RGB24, false);
        screenshot.ReadPixels(new Rect(0, 0, thumbnailResolution, thumbnailResolution), 0, 0);
        screenshot.Apply();
        RenderTexture.active = null;

        // 정리
        thumbnailCamera.targetTexture = null;
        Destroy(renderTexture);
        
        // 썸네일 카메라 원래 상태로 복원 (비활성화)
        thumbnailCamera.gameObject.SetActive(wasEnabled);

        // PNG로 인코딩
        byte[] imageBytes = screenshot.EncodeToPNG();
        Destroy(screenshot);

        // Base64로 변환
        string base64Image = System.Convert.ToBase64String(imageBytes);

        Debug.Log($"📸 스크린샷 캡처 완료 ({imageBytes.Length} bytes) - 썸네일 카메라 사용");

        // JavaScript로 전달
#if UNITY_WEBGL && !UNITY_EDITOR
        try
        {
            CaptureAndSaveThumbnail(currentRoomId, base64Image);
            Debug.Log("✅ 썸네일 저장 요청 전송 완료");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"❌ 썸네일 저장 실패: {e.Message}");
        }
#else
        Debug.Log("📸 [Editor] 스크린샷 캡처 완료 (WebGL에서만 업로드됩니다)");
#endif

        yield return null;
    }

    /// <summary>
    /// 방 크기 변경 시 호출: 썸네일 카메라 위치 및 크기 조정
    /// </summary>
    public void UpdateThumbnailCamera(int roomWidth, int roomHeight)
    {
        if (thumbnailCamera == null)
        {
            Debug.LogWarning("⚠️ 썸네일 카메라가 설정되지 않았습니다");
            return;
        }

        // 방 중앙 계산
        Vector3 roomCenter = Vector3.zero;
        if (GridManager.Instance != null)
        {
            Vector3Int centerGridPos = new Vector3Int(roomWidth / 2, roomHeight / 2, 0);
            roomCenter = GridManager.Instance.GridToWorld(centerGridPos);
        }
        else
        {
            roomCenter = new Vector3(roomWidth * 0.5f, roomHeight * 0.5f, 0);
        }

        // 위치 설정 (Z는 -10 유지)
        roomCenter.z = -10f;
        thumbnailCamera.transform.position = roomCenter;

        // 방 크기에 맞춰 orthographicSize 조정
        // 5x5 -> size 3.5, 6x6 -> size 4, 7x7 -> size 4.5, 8x8 -> size 5
        float baseSize = 3.5f;
        float sizePerGrid = 0.5f;
        thumbnailCamera.orthographicSize = baseSize + (roomWidth - 5) * sizePerGrid;

        Debug.Log($"📷 썸네일 카메라 업데이트: 위치={roomCenter}, size={thumbnailCamera.orthographicSize}");
    }

    /// <summary>
    /// 즉시 저장 (동기 방식, OnApplicationQuit용)
    /// </summary>
    private void SaveThumbnailImmediate()
    {
        StartCoroutine(CaptureAndSaveThumbnailCoroutine());
    }

    public string GetCurrentRoomId()
    {
        return currentRoomId;
    }

    public bool IsNewRoom()
    {
        return isNewRoom;
    }

    public bool HasUnsavedChanges()
    {
        return isDirty;
    }
}
