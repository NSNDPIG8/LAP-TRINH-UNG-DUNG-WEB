// Modal Confirmation System
const Modal = {
    // Hiển thị modal xác nhận
    confirm: function(options) {
        const defaults = {
            title: 'Xác nhận',
            message: 'Bạn có chắc chắn muốn thực hiện thao tác này?',
            type: 'default', // default, warning, success
            confirmText: 'Xác nhận',
            cancelText: 'Hủy',
            onConfirm: null,
            onCancel: null,
            showDetail: false,
            detail: {}
        };

        const config = { ...defaults, ...options };

        // Tạo modal HTML - Đơn giản, không icon
        const modalHTML = `
            <div class="modal-overlay" id="confirmModal">
                <div class="modal-box">
                    <div class="modal-header ${config.type}">
                        <h3 class="modal-header-title">${config.title}</h3>
                    </div>
                    <div class="modal-body">
                        <p class="modal-message">${config.message}</p>
                        ${config.showDetail ? this.renderDetail(config.detail) : ''}
                    </div>
                    <div class="modal-footer">
                        <button class="modal-btn modal-btn-cancel" id="modalCancel">
                            ${config.cancelText}
                        </button>
                        <button class="modal-btn modal-btn-confirm ${config.type === 'warning' ? 'danger' : ''}" id="modalConfirm">
                            ${config.confirmText}
                        </button>
                    </div>
                </div>
            </div>
        `;

        // Xóa modal cũ nếu có
        const oldModal = document.getElementById('confirmModal');
        if (oldModal) {
            oldModal.remove();
        }

        // Thêm modal vào body
        document.body.insertAdjacentHTML('beforeend', modalHTML);

        // Lấy elements
        const modal = document.getElementById('confirmModal');
        const btnConfirm = document.getElementById('modalConfirm');
        const btnCancel = document.getElementById('modalCancel');

        // Hiển thị modal
        setTimeout(() => {
            modal.classList.add('active');
        }, 10);

        // Xử lý sự kiện
        btnConfirm.onclick = () => {
            this.close();
            if (config.onConfirm) {
                config.onConfirm();
            }
        };

        btnCancel.onclick = () => {
            this.close();
            if (config.onCancel) {
                config.onCancel();
            }
        };

        // Click overlay để đóng
        modal.onclick = (e) => {
            if (e.target === modal) {
                this.close();
                if (config.onCancel) {
                    config.onCancel();
                }
            }
        };

        // ESC để đóng
        document.addEventListener('keydown', function escHandler(e) {
            if (e.key === 'Escape') {
                Modal.close();
                if (config.onCancel) {
                    config.onCancel();
                }
                document.removeEventListener('keydown', escHandler);
            }
        });
    },

    // Render chi tiết
    renderDetail: function(detail) {
        if (!detail || Object.keys(detail).length === 0) return '';

        let html = '<div class="modal-detail">';
        for (const [key, value] of Object.entries(detail)) {
            html += `
                <div class="modal-detail-item">
                    <span class="modal-detail-label">${key}:</span>
                    <span class="modal-detail-value">${value}</span>
                </div>
            `;
        }
        html += '</div>';
        return html;
    },

    // Đóng modal
    close: function() {
        const modal = document.getElementById('confirmModal');
        if (modal) {
            modal.classList.remove('active');
            setTimeout(() => {
                modal.remove();
            }, 300);
        }
    },

    // Modal xóa sản phẩm
    confirmDelete: function(productName, onConfirm) {
        this.confirm({
            title: 'Xóa sản phẩm',
            message: `Bạn có chắc chắn muốn xóa "${productName}" khỏi giỏ hàng?`,
            type: 'warning',
            confirmText: 'Xóa',
            cancelText: 'Hủy',
            onConfirm: onConfirm
        });
    },

    // Modal thanh toán
    confirmCheckout: function(totalAmount, itemCount, onConfirm) {
        this.confirm({
            title: 'Xác nhận thanh toán',
            message: 'Bạn có chắc chắn muốn tiến hành thanh toán?',
            type: 'success',
            confirmText: 'Thanh toán',
            cancelText: 'Kiểm tra lại',
            showDetail: true,
            detail: {
                'Số lượng sản phẩm': itemCount + ' sản phẩm',
                'Tổng tiền': totalAmount
            },
            onConfirm: onConfirm
        });
    },

    // Modal xóa toàn bộ giỏ hàng
    confirmClearCart: function(onConfirm) {
        this.confirm({
            title: 'Xóa toàn bộ giỏ hàng',
            message: 'Bạn có chắc chắn muốn xóa tất cả sản phẩm trong giỏ hàng?',
            type: 'warning',
            confirmText: 'Xóa tất cả',
            cancelText: 'Hủy',
            onConfirm: onConfirm
        });
    }
};

// Export để sử dụng
window.Modal = Modal;
