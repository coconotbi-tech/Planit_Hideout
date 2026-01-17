# Unity EventSystem 설정 가이드 (모바일 터치)

## ✅ 변경 사항
- ❌ **제거**: `Input.GetMouseButton()` (구버전)
- ✅ **추가**: Unity UI Interface 사용 (`IPointerDownHandler`, `IDragHandler` 등)
- ✅ **장점**: 모바일 터치 최적화, Input System 패키지 충돌 없음

---

## 🚀 Unity 씬 설정 (필수!)

### 1️⃣ EventSystem 추가
```
Hierarchy 우클릭
→ UI → Event System

자동 생성:
├─ EventSystem (GameObject)
    ├─ EventSystem (Component)
    └─ Standalone Input Module (Component)
```

**이미 있다면 스킵!** (Canvas 만들면 자동 생성됨)

---

### 2️⃣ Bed GameObject 설정

```yaml
Bed:
  ├─ Transform: (0, 0, 0)
  ├─ Sprite Renderer
  ├─ Circle Collider 2D
  │   ├─ Radius: 적절한 크기
  │   └─ Is Trigger: ☑  ← 이제 체크해도 됨! (Interface 사용)
  ├─ FurnitureController (Script)
  │   ├─ Furniture Id: "Bed"
  │   ├─ Drag Smoothness: 0
  │   └─ Drag Bounds: (10, 10)  ← 선택사항
  └─ ** Physics Raycaster 2D 필요 없음 **
```

---

### 3️⃣ Main Camera 설정 확인

```yaml
Main Camera:
  ├─ Tag: MainCamera  ← 필수!
  ├─ Projection: Orthographic
  ├─ Size: 5
  └─ Physics 2D Raycaster: ✓ (Component 추가)
```

**Physics 2D Raycaster 추가 방법:**
```
Main Camera 선택
→ Add Component
→ "Physics 2D Raycaster" 검색
→ 추가
```

---

## 🎮 작동 방식

### Interface 기반 이벤트
```csharp
OnPointerDown    // 터치/클릭 시작
    ↓
OnBeginDrag      // 드래그 시작 (약간 움직이면)
    ↓
OnDrag           // 드래그 중 (매 프레임 호출)
    ↓
OnEndDrag        // 손가락 떼기
    ↓
SavePosition()   // Firebase 저장
```

### 장점
✅ 모바일 터치 네이티브 지원  
✅ 멀티터치 자동 처리  
✅ Input System 패키지 충돌 없음  
✅ 더 정확한 터치 감지  
✅ UI와 월드 오브젝트 동시 사용 가능

---

## ✅ 테스트 방법

### Unity Editor
```
1. EventSystem 있는지 확인 (Hierarchy)
2. Physics 2D Raycaster가 Main Camera에 있는지 확인
3. Play 버튼 클릭
4. Game View에서 Bed 드래그
5. Console 확인:
   "👆 Bed 터치 감지!"
   "🖱️ Bed 드래그 시작!"
   "✅ Bed 배치 완료: (x, y)"
```

### 모바일 빌드 테스트
```
1. Build Settings → Android/iOS
2. Player Settings → Other Settings
   - Input System Package: Active (또는 Both)
3. Build and Run
4. 손가락으로 드래그 테스트
```

---

## 🐛 문제 해결

### "EventSystem이 없습니다" 에러
```
Hierarchy 우클릭 → UI → Event System
```

### 터치/클릭이 감지 안 됨
```
✅ EventSystem이 Hierarchy에 있는지 확인
✅ Main Camera에 Physics 2D Raycaster 추가
✅ Bed에 Circle Collider 2D 있는지 확인
✅ EventSystem의 Raycast Mask 설정 확인
```

### "Input System" 에러가 또 뜸
```
Edit → Project Settings → Player
→ Active Input Handling
→ "Both" 또는 "Input System Package (New)" 선택
```

### 드래그가 너무 민감함
```
Inspector:
  Drag Smoothness: 0.3  ← 부드럽게
```

### 드래그 범위 제한하고 싶음
```
Inspector:
  Drag Bounds: (5, 5)  ← X: -5~5, Y: -5~5 범위로 제한
  Drag Bounds: (0, 0)  ← 제한 없음 (무한)
```

---

## 📊 완성된 씬 구조

```
Hierarchy:
├─ Main Camera
│   ├─ Camera (Component)
│   └─ Physics 2D Raycaster (Component)  ← 추가!
├─ EventSystem                            ← 추가!
│   ├─ EventSystem (Component)
│   └─ Standalone Input Module (Component)
└─ Bed
    ├─ Sprite Renderer
    ├─ Circle Collider 2D
    └─ FurnitureController (Script)
```

---

## 🎯 체크리스트

### 씬 설정
- [ ] EventSystem이 Hierarchy에 있음
- [ ] Main Camera에 Physics 2D Raycaster 추가
- [ ] Main Camera Tag = "MainCamera"

### GameObject 설정
- [ ] Bed에 Circle Collider 2D 추가
- [ ] Bed에 FurnitureController 추가
- [ ] Furniture Id = "Bed" (Inspector)

### 테스트
- [ ] Play 버튼 → Bed 드래그 성공
- [ ] Console에 "👆 Bed 터치 감지!" 출력
- [ ] Console에 "✅ Bed 배치 완료" 출력

---

이제 깔끔하게 작동할 겁니다! 🚀
