// Toast helper — dùng chung toàn app
function showToast(msg) {
    var toast = document.getElementById('sbToast');
    document.getElementById('sbToastMsg').textContent = msg;
    toast.hidden = false;
    clearTimeout(window.__sbToastTimer);
    window.__sbToastTimer = setTimeout(hideToast, 4000);
}
function hideToast() { document.getElementById('sbToast').hidden = true; }

// Notification popover
function toggleNotice() {
    var p = document.getElementById('noticePopover');
    p.hidden = !p.hidden;
}
document.addEventListener('click', function (e) {
    var wrap = document.querySelector('.sb-notification-wrap');
    var pop = document.getElementById('noticePopover');
    if (pop && !pop.hidden && wrap && !wrap.contains(e.target)) pop.hidden = true;
});

// Help modal
function showHelpModal() { document.getElementById('helpModal').hidden = false; }
function hideHelpModal() { document.getElementById('helpModal').hidden = true; }

// Confirm modal helper (dùng cho approve/reject/delete)
function openConfirmModal(htmlContent, onConfirm) {
    var overlay = document.createElement('div');
    overlay.className = 'sb-modal-overlay';
    overlay.innerHTML = '<div class="sb-modal">' + htmlContent + '</div>';
    overlay.addEventListener('click', function (e) {
        if (e.target === overlay) overlay.remove();
    });
    document.body.appendChild(overlay);
    overlay.querySelectorAll('[data-confirm]').forEach(function (btn) {
        btn.addEventListener('click', function () { onConfirm(); overlay.remove(); });
    });
    overlay.querySelectorAll('[data-cancel]').forEach(function (btn) {
        btn.addEventListener('click', function () { overlay.remove(); });
    });
}

// Đọc TempData/Toast từ server (nếu có)
document.addEventListener('DOMContentLoaded', function () {
    var flash = document.body.dataset.flash;
    if (flash) showToast(flash);
});