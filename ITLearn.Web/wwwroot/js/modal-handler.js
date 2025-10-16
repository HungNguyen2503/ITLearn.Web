$(function () {
    var placeholderElement = $('#modal-placeholder');

    // Mở modal (Giữ nguyên)
    $('body').on('click', '.js-render-modal', function (event) {
        var url = $(this).data('url');
        $.get(url).done(function (data) {
            placeholderElement.html(data);
            placeholderElement.find('.modal').modal('show');
        });
    });

    // Submit form trong modal (NÂNG CẤP)
    placeholderElement.on('click', '[data-save="modal"]', function (event) {
        event.preventDefault();

        var form = $(this).parents('.modal').find('form');
        var actionUrl = form.attr('action');
        var dataToSend = form.serialize();

        $.post(actionUrl, dataToSend).done(function (response) {
            // Nếu server trả về { success: true }
            if (response.success) {
                placeholderElement.find('.modal').modal('hide');
                location.reload();
            } else {
                // --- NÂNG CẤP XỬ LÝ LỖI ---
                // Nếu server trả về danh sách lỗi
                if (response.errors) {
                    // Tìm vùng hiển thị lỗi trong modal
                    var errorSummary = placeholderElement.find('.js-error-summary');
                    errorSummary.empty(); // Xóa các lỗi cũ

                    // Tạo danh sách lỗi mới và hiển thị
                    var errorList = $('<ul></ul>');
                    response.errors.forEach(function (error) {
                        errorList.append($('<li></li>').text(error));
                    });
                    errorSummary.html(errorList).show();
                }
            }
        }).fail(function () {
            alert("Đã xảy ra lỗi kết nối. Vui lòng thử lại.");
        });
    });

    // Dọn dẹp (Giữ nguyên)
    placeholderElement.on('hidden.bs.modal', function () {
        placeholderElement.empty();
    });
});