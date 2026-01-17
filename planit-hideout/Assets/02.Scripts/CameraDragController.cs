using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 빈 공간 드래그로 카메라 이동
/// 바닥 타일이나 빈 공간을 드래그하면 카메라가 이동
/// </summary>
public class CameraDragController : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Settings")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float dragSpeed = 0.02f;
    [SerializeField] private float smoothSpeed = 0.2f;  // 0 = 즉시 이동, 1 = 매우 부드러움
    
    private bool isDragging = false;
    private Vector2 lastPointerPosition;
    private Vector3 targetPosition;

    private void Awake()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
            
        targetPosition = mainCamera.transform.position;
    }
    
    private void LateUpdate()
    {
        // 부드러운 카메라 이동
        if (smoothSpeed > 0)
        {
            mainCamera.transform.position = Vector3.Lerp(
                mainCamera.transform.position, 
                targetPosition, 
                1f - smoothSpeed
            );
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // 터치/클릭 시작
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
        lastPointerPosition = eventData.position;
        targetPosition = mainCamera.transform.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging) return;

        // 현재 포인터 위치
        Vector2 currentPointerPosition = eventData.position;
        Vector2 delta = currentPointerPosition - lastPointerPosition;

        // 목표 위치 업데이트 (드래그 방향 반대로)
        Vector3 move = new Vector3(-delta.x, -delta.y, 0) * dragSpeed;
        targetPosition += move;

        // 스무딩이 0이면 즉시 이동
        if (smoothSpeed <= 0)
        {
            mainCamera.transform.position = targetPosition;
        }

        lastPointerPosition = currentPointerPosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;
    }
}
