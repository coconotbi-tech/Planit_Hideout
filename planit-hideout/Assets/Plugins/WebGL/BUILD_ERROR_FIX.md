# WebGL 빌드 에러 해결 가이드

## ❌ 발생한 에러

```
wasm-ld: error: undefined symbol: SaveRotationDirection
wasm-ld: error: undefined symbol: SaveFurniturePosition
```

---

## 🔍 원인

Unity WebGL 빌드는 C#에서 `DllImport`로 선언한 JavaScript 함수들을 찾을 수 없어서 발생합니다.

```csharp
// Unity C# (FurnitureController.cs)
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void SaveFurniturePosition(string furnitureId, float posX, float posY);
#endif
```

위 코드는 JavaScript 함수를 호출하려고 하지만, Unity는 **어디서** 이 함수를 찾아야 하는지 모릅니다.

---

## ✅ 해결 방법: `.jslib` 플러그인 생성

### 1️⃣ 폴더 생성
```
Unity Project:
└─ Assets/
    └─ Plugins/
        └─ WebGL/          ← 이 폴더 생성
            └─ FurniturePlugin.jslib  ← 이미 생성됨!
```

### 2️⃣ 파일 확인
[`FurniturePlugin.jslib`](file:///c:/Users/JJW/PlanitHideout/Assets/Plugins/WebGL/FurniturePlugin.jslib)가 생성되었습니다!

### 3️⃣ CircularMovement.cs 비활성화
`CircularMovement.cs` → `CircularMovement.cs.old`로 이름 변경됨 (사용 안 함)

---

## 🚀 다시 빌드하기

### Unity에서:
```
1. File → Build Settings
2. Platform: WebGL
3. Build 버튼 클릭
4. 폴더: WebApp/Build
```

이제 빌드가 성공할 겁니다! ✅

---

## 📋 `.jslib` 파일이란?

Unity WebGL 빌드 시 C#과 JavaScript를 연결하는 **브릿지 파일**입니다.

```
C# (Unity)                   JavaScript (Browser)
    ↓                               ↑
DllImport          ←→        .jslib Plugin
SaveFurniturePosition   →    SaveFurniturePosition()
```

### 파일 내용:
```javascript
mergeInto(LibraryManager.library, {
    SaveFurniturePosition: function(furnitureIdPtr, posX, posY) {
        var furnitureId = UTF8ToString(furnitureIdPtr);
        // index.html의 JavaScript 함수 호출
        SaveFurniturePosition(furnitureId, posX, posY);
    }
});
```

---

## 🔧 만약 다른 JavaScript 함수를 추가한다면?

### 1. C# 코드에 DllImport 추가
```csharp
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void MyNewFunction(string data);
#endif
```

### 2. .jslib에 함수 추가
```javascript
mergeInto(LibraryManager.library, {
    MyNewFunction: function(dataPtr) {
        var data = UTF8ToString(dataPtr);
        // JavaScript 처리
    }
});
```

---

## ✅ 체크리스트

- [x] `Assets/Plugins/WebGL/FurniturePlugin.jslib` 파일 생성
- [x] `CircularMovement.cs` 비활성화
- [ ] Unity에서 다시 빌드
- [ ] `WebApp/Build/` 폴더에 파일 생성됨 확인
- [ ] `python -m http.server 8000` 실행
- [ ] http://localhost:8000 테스트

---

## 🐛 여전히 에러가 난다면?

### 에러: "SaveFurniturePosition is not defined"
→ `index.html`에 함수가 정의되어 있는지 확인

### 에러: ".jslib 파일이 인식 안 됨"
→ 폴더 경로: `Assets/Plugins/WebGL/` (대소문자 정확히!)

### 에러: "UTF8ToString is not defined"
→ Unity 버전이 오래되었을 수 있음. `Pointer_stringify(furnitureIdPtr)` 사용

---

이제 빌드가 성공할 겁니다! 🎉
