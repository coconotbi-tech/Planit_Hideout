# FurnitureController - 간단 사용법

## ✨ 기능
- ✅ 터치/드래그로 가구 자유롭게 이동
- ✅ 터치를 놓으면 그 위치에 고정
- ✅ Firebase에 좌표(x, y) 자동 저장
- ✅ 다음 로드 시 저장된 위치로 복원

---

## 🚀 Unity 설정 (5분)

### 1️⃣ GameObject 설정
```
Bed GameObject:
├─ Transform Position: (0, 0, 0)  ← 기본 시작 위치
├─ Sprite Renderer
├─ Circle Collider 2D
│   ├─ Radius: 스프라이트 크기 맞게
│   └─ Is Trigger: ☐ (반드시 체크 해제!)
└─ FurnitureController (Script)
```

### 2️⃣ Inspector 설정
```yaml
FurnitureController:
  Furniture Id: "Bed"        # ⚠️ GameObject 이름과 정확히 같게!
  Drag Smoothness: 0.1       # 0 = 즉시 따라감, 0.5 = 부드럽게
```

### 3️⃣ **중요: GameObject 이름**
```
GameObject 이름: Bed
Furniture Id: "Bed"
→ 둘이 같아야 JavaScript SendMessage()가 작동!
```

---

## 🎮 사용 방법

### PC에서
1. Play 버튼 클릭
2. Bed 스프라이트 클릭 후 드래그
3. 원하는 위치에서 마우스 놓기
4. Console 확인: "✅ Bed 배치 완료: (1.50, 2.30)"

### 모바일/태블릿에서
1. 손가락으로 Bed 터치
2. 터치한 채로 스와이프
3. 손가락 떼기
4. 그 자리에 Bed 고정

---

## 💾 Firebase 데이터 구조

```javascript
users/{userId}/furniture/
  └─ Bed/
      ├─ x: 1.5
      ├─ y: 2.3
      └─ lastUpdated: 2026-01-15T14:25:00Z
```

**저장 시점:**
- 드래그가 끝날 때마다 자동 저장

**로드 시점:**
- Unity 씬 Start() 시 자동 로드

---

## ✅ 테스트 체크리스트

- [ ] GameObject 이름 = "Bed"
- [ ] Furniture Id = "Bed" (Inspector)
- [ ] Circle Collider 2D 추가됨
- [ ] Is Trigger = ☐ (체크 해제!)
- [ ] Main Camera Tag = "MainCamera"
- [ ] Camera Projection = Orthographic (2D용)

### Unity Editor 테스트
```
1. Play 버튼 클릭
2. Game View에서 Bed 클릭 & 드래그
3. Console 확인:
   - "🖱️ Bed 드래그 시작!"
   - "✅ Bed 배치 완료: (x, y)"
   - "[테스트] Bed 저장: X=1.50, Y=2.30"
```

### WebGL 빌드 후 테스트
```
1. Unity: File → Build Settings → WebGL → Build
2. PowerShell: cd WebApp && python -m http.server 8000
3. Browser: http://localhost:8000
4. F12 Console 확인:
   - "✅ Bed 위치 저장: (1.50, 2.30)"
5. 새로고침 후:
   - "📥 Bed 위치 로드: (1.50, 2.30)"
```

---

## 🔧 가구 추가하기

### 의자 추가 예시
```
1. Chair GameObject 생성
2. GameObject 이름: "Chair"
3. Sprite Renderer + Circle Collider 2D 추가
4. FurnitureController 추가
5. Inspector:
   - Furniture Id: "Chair"
   - Drag Smoothness: 0.1
6. 끝! 자동으로 Firebase에 저장됨
```

### 여러 가구 관리
```
Scene:
├─ Bed (Furniture Id: "Bed")
├─ Chair (Furniture Id: "Chair")
├─ Desk (Furniture Id: "Desk")
└─ Lamp (Furniture Id: "Lamp")

Firebase:
users/{userId}/furniture/
├─ Bed → {x, y}
├─ Chair → {x, y}
├─ Desk → {x, y}
└─ Lamp → {x, y}
```

---

## 🐛 문제 해결

### 클릭이 안 됨
✅ Is Trigger = false 확인  
✅ Circle Collider 2D 크기 확인  
✅ Main Camera Tag = "MainCamera" 확인

### 드래그가 뚝뚝 끊김
✅ Drag Smoothness = 0 으로 설정 (즉시 따라감)

### Firebase 저장 안 됨
✅ index.html의 firebaseConfig 확인  
✅ Firestore Database 활성화 확인  
✅ GameObject 이름과 Furniture Id 일치 확인

### 로드 시 위치 안 바뀜
✅ Browser Console에 "📥 Bed 위치 로드" 메시지 확인  
✅ Firebase Console → Firestore → 데이터 확인  
✅ GameObject 이름이 정확한지 확인

---

## 📊 성능

- **메모리**: 가구 1개당 약 1KB (매우 가벼움)
- **네트워크**: 드래그 종료 시 1회만 전송
- **지원**: PC, 모바일, 태블릿 모두 동일하게 작동

---

## 🎯 완성된 흐름

```
1. Unity 씬 로드
   ↓
2. FurnitureController.Start() 실행
   ↓
3. JavaScript의 LoadFurniturePosition("Bed") 호출
   ↓
4. Firebase에서 좌표 조회
   ↓
5. Unity의 SetFurniturePosition() 호출
   ↓
6. Bed가 저장된 위치 (x, y)로 이동
   ↓
7. 사용자가 Bed 드래그
   ↓
8. 드래그 종료 시 SaveFurniturePosition() 호출
   ↓
9. Firebase에 새 좌표 저장
   ↓
10. 다음 로드 시 4번부터 반복
```

---

이제 Unity에서 테스트해보세요! 🚀
