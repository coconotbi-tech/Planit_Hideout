mergeInto(LibraryManager.library, {
    CaptureAndSaveThumbnail: function(roomIdPtr, base64ImagePtr) {
        var roomId = UTF8ToString(roomIdPtr);
        var base64Image = UTF8ToString(base64ImagePtr);
        
        // 전역 함수 호출 (index.html에 정의됨)
        if (window.CaptureAndSaveThumbnail) {
            window.CaptureAndSaveThumbnail(roomId, base64Image);
        } else {
            console.error("CaptureAndSaveThumbnail 함수를 찾을 수 없습니다");
        }
    },

    UpdateRoomTimestamp: function(roomIdPtr) {
        var roomId = UTF8ToString(roomIdPtr);
        
        // 전역 함수 호출 (index.html에 정의됨)
        if (window.UpdateRoomTimestamp) {
            window.UpdateRoomTimestamp(roomId);
        } else {
            console.error("UpdateRoomTimestamp 함수를 찾을 수 없습니다");
        }
    }
});
