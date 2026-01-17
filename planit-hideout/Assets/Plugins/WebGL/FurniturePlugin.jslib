// Unity WebGL Plugin - Firebase 연동
// 경로: Assets/Plugins/WebGL/FurniturePlugin.jslib

mergeInto(LibraryManager.library, {
    
    // 그리드 좌표 저장 - FurnitureManager에 전달
    SendGridPositionToJS: function(furnitureIdPtr, gridX, gridY, gridZ) {
        var furnitureId = UTF8ToString(furnitureIdPtr);
        
        // index.html의 JavaScript 함수 호출
        if (typeof SaveFurnitureGridPosition === 'function') {
            SaveFurnitureGridPosition(furnitureId, gridX, gridY, gridZ);
        } else {
            console.warn("⚠️ SaveFurnitureGridPosition 함수가 정의되지 않았습니다.");
        }
    },
    
    // 레거시: 월드 좌표 저장 (사용 안 함)
    SendPositionToJS: function(furnitureIdPtr, posX, posY) {
        var furnitureId = UTF8ToString(furnitureIdPtr);
        
        if (typeof SaveFurniturePosition === 'function') {
            SaveFurniturePosition(furnitureId, posX, posY);
        } else {
            console.warn("⚠️ SaveFurniturePosition 함수가 정의되지 않았습니다.");
        }
    }
    
});
