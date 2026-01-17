# 🎯 그리드 기반 가구 배치 시스템 - 사용 가이드

## ✅ 구현 완료!

타일맵 기반 그리드 시스템으로 가구를 정확하게 배치할 수 있습니다.

---

## 📋 Unity 설정 (필수!)

### 1️⃣ **Scene에 Isometric Tilemap 추가**

```
Hierarchy → 우클릭
→ 2D Object → Tilemap → Isometric

생성결과:
Grid (Isometric)
└─ Tilemap
```

**중요: Grid의 Cell Layout이 "Isometric"인지 확인!**

**Tilemap 이름을 "Ground"로 변경** (또는 이름에 "Ground" 포함)

### 2️⃣ **Ground 타일 그리기**

Tile Palette를 사용해서 바닥 타일을 배치하세요.

### 3️⃣ **GridManager 추가**

```
Hierarchy → 우클릭 → Create Empty
이름: GridManager
Add Component → GridManager (script)
```

**Inspector:**
- Ground Tilemap: Scene의 Tilemap 드래그
- Grid: Grid 오브젝트 드래그

### 4️⃣ **가구 설정**

Bed GameObject 선택 → Inspector:

```
FurnitureController:
├─ Furniture Id: "Bed"
├─ Grid Size: (2, 1)      ← 가구 크기 설정!
└─ Sprite Renderer: 자동 할당됨
```

**중요:**
- Sprite Renderer 필수!
- Grid Size를 가구 크기에 맞게 설정

---

## 🎮 작동 방식

### 드래그 시작
- 원래 위치 저장
- 그리드 해제
- **알파 0.5**

### 드래그 중
- 마우스 → 그리드 좌표 변환
- 배치 가능 여부 확인:
  - Ground 타일 있는가?
  - 다른 가구와 겹치는가?
- **배치 가능**: 알파 0.5, 원래 색상
- **배치 불가**: 알파 0.5, **빨간색**
- 그리드 중심으로 **스냅**!

### 드래그 종료
- **배치 가능**:
  - 그리드 점유
  - Firebase 저장
  - 알파 1.0
- **배치 불가**:
  - 원래 위치로 복귀
  - 알파 1.0

---

## 🎨 시각적 피드백

| 상태 | 알파 | 색상 |
|------|------|------|
| 정상 | 1.0 | 원래 색 |
| 드래그 (가능) | 0.5 | 원래 색 |
| 드래그 (불가) | 0.5 | 빨간색 ❌ |

---

## 📦 가구 크기 예시

```csharp
Bed:    Grid Size (2, 1)  // 가로 2칸, 세로 1칸
Chair:  Grid Size (1, 1)  // 1x1
Table:  Grid Size (2, 2)  // 2x2
Desk:   Grid Size (3, 1)  // 3x1
```

---

## 💾 Firebase 데이터

### 저장 형식 (그리드 좌표)
```json
{
  "gridX": 3,
  "gridY": 5,
  "lastUpdated": "2026-01-15..."
}
```

### 장점
- ✅ 정확한 그리드 정렬
- ✅ 데이터 크기 작음
- ✅ 검증 간단

---

## 🐛 문제 해결

### "Ground 타일에 배치 안 됨"
→ Tilemap 이름이 "Ground"인지 확인
→ GridManager Inspector에서 Ground Tilemap 설정 확인

### "스냅 안 됨"
→ Grid 컴포넌트가 Scene에 있는지 확인
→ GridManager에 Grid 할당 확인

### "겹쳐도 빨간색 안 됨"
→ 두 가구 모두 FurnitureController 있는지 확인
→ Sprite Renderer 할당 확인

### "빌드 에러"
→ Unity Editor에서 먼저 테스트
→ GridManager가 Scene에 있는지 확인

---

## ✅ 테스트 체크리스트

**Unity Editor:**
- [ ] Tilemap "Ground" 있음
- [ ] GridManager Inspector 설정 완료
- [ ] Grid Size 설정 (Bed: 2x1, Chair: 1x1)
- [ ] Sprite Renderer 있음
- [ ] Play → 드래그 → 그리드 스냅 작동
- [ ] Ground 밖으로 못 옮김
- [ ] 겹치면 빨간색
- [ ] 배치 실패시 원래 위치로

**WebGL:**
- [ ] Unity WebGL 빌드
- [ ] 브라우저 테스트
- [ ] F12 Console: "그리드 저장 (x, y)"
- [ ] 새로고침 → 그리드 위치로 복원

---

## 🎯 다음 단계

구현 완료! 이제 테스트하세요:

1. Unity Editor에서 Play
2. Bed 드래그 → 그리드 스냅 확인
3. 겹침 테스트 → 빨간색 확인
4. WebGL 빌드 → Firebase 저장 확인

문제 있으면 알려주세요! 🚀
