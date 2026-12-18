// Toast helper — dùng chung toàn app
function showToast(msg) {
    var toast = document.getElementById('sbToast');
    var msgEl = document.getElementById('sbToastMsg');
    if (!toast || !msgEl) return;
    msgEl.textContent = msg;
    toast.hidden = false;
    clearTimeout(window.__sbToastTimer);
    window.__sbToastTimer = setTimeout(hideToast, 4000);
}

function hideToast() {
    var toast = document.getElementById('sbToast');
    if (toast) toast.hidden = true;
}

// Responsive Sidebar
function openSidebar() {
    var sidebar = document.getElementById('sbSidebar');
    var backdrop = document.getElementById('sidebarBackdrop');
    var btn = document.getElementById('btnHamburger');
    if (sidebar) sidebar.classList.add('open');
    if (backdrop) backdrop.classList.add('show');
    if (btn) btn.setAttribute('aria-expanded', 'true');
}

function closeSidebar() {
    var sidebar = document.getElementById('sbSidebar');
    var backdrop = document.getElementById('sidebarBackdrop');
    var btn = document.getElementById('btnHamburger');
    if (sidebar) sidebar.classList.remove('open');
    if (backdrop) backdrop.classList.remove('show');
    if (btn) btn.setAttribute('aria-expanded', 'false');
}

function toggleSidebar() {
    var sidebar = document.getElementById('sbSidebar');
    if (!sidebar) return;
    if (sidebar.classList.contains('open')) closeSidebar();
    else openSidebar();
}

// Notification popover (dữ liệu thật qua MVC Proxy)
function updateNoticeBadge(count) {
    var badge = document.getElementById('noticeBadge');
    var label = document.getElementById('noticeUnreadLabel');
    if (badge) {
        if (count > 0) {
            badge.textContent = count > 99 ? '99+' : String(count);
            badge.hidden = false;
        } else {
            badge.hidden = true;
        }
    }
    if (label) {
        label.textContent = count > 0 ? (count + ' chưa đọc') : 'Đã đọc hết';
    }
}

async function fetchUnreadCount() {
    var badge = document.getElementById('noticeBadge');
    if (!badge) return;
    try {
        var res = await fetch('/Notifications/UnreadCount', { headers: { 'Accept': 'application/json' } });
        if (!res.ok) return;
        var data = await res.json();
        updateNoticeBadge(data.unreadCount || 0);
    } catch (_) { }
}

function formatNoticeTime(iso) {
    if (!iso) return '';
    var d = new Date(iso);
    if (isNaN(d.getTime())) return '';
    return d.toLocaleString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit' });
}

function getNoticeTargetUrl(maLich) {
    var wrap = document.querySelector('.sb-notification-wrap');
    var role = wrap ? (wrap.dataset.role || '') : '';
    if (role === 'Admin' || role === 'Manager') {
        return maLich ? ('/Requests/Detail/' + maLich) : '/Requests/Index';
    }
    return maLich ? ('/MyBookings/Detail/' + maLich) : '/MyBookings/Index';
}

async function handleNoticeClick(maTB, daDoc, maLich) {
    if (!daDoc) {
        try {
            var res = await fetch('/Notifications/MarkRead/' + maTB, { method: 'POST' });
            if (res.ok) {
                var data = await res.json();
                if (typeof data.unreadCount === 'number') updateNoticeBadge(data.unreadCount);
            }
        } catch (_) { }
    }
    window.location.href = getNoticeTargetUrl(maLich);
}

async function loadNotifications() {
    var listEl = document.getElementById('noticeList');
    if (!listEl) return;
    listEl.innerHTML = '<small class="sb-muted">Đang tải thông báo...</small>';

    try {
        var res = await fetch('/Notifications/List?take=20', { headers: { 'Accept': 'application/json' } });
        if (!res.ok) {
            listEl.innerHTML = '<small style="color:#DC2626; font-size:13px;">Không thể tải thông báo.</small>';
            return;
        }
        var data = await res.json();
        updateNoticeBadge(data.unreadCount || 0);

        var items = data.items || [];
        if (items.length === 0) {
            listEl.innerHTML = '<small class="sb-muted">Bạn chưa có thông báo nào.</small>';
            return;
        }

        listEl.innerHTML = '';
        items.forEach(function (n) {
            var item = document.createElement('a');
            item.href = getNoticeTargetUrl(n.maLich);
            item.style.display = 'block';
            item.style.padding = '12px 14px';
            item.style.borderRadius = '8px';
            item.style.textDecoration = 'none';
            item.style.border = '1px solid ' + (n.daDoc ? '#E2E8F0' : '#BFDBFE');
            item.style.background = n.daDoc ? '#FFFFFF' : '#EFF6FF';
            item.onclick = function (e) {
                e.preventDefault();
                handleNoticeClick(n.maTB, n.daDoc, n.maLich);
            };

            var p = document.createElement('p');
            p.style.margin = '0 0 6px 0';
            p.style.fontSize = '13.5px';
            p.style.lineHeight = '1.5';
            p.style.color = '#0F172A';
            p.style.fontWeight = n.daDoc ? '400' : '600';
            p.textContent = n.noiDung;

            var small = document.createElement('small');
            small.style.color = '#64748B';
            small.style.fontSize = '12px';
            small.textContent = formatNoticeTime(n.ngayTao) + (n.daDoc ? '' : ' · Chưa đọc');

            item.appendChild(p);
            item.appendChild(small);
            listEl.appendChild(item);
        });
    } catch (_) {
        listEl.innerHTML = '<small style="color:#DC2626; font-size:13px;">Lỗi kết nối khi tải thông báo.</small>';
    }
}

function toggleNotice() {
    var p = document.getElementById('noticePopover');
    if (!p) return;
    p.hidden = !p.hidden;
    if (!p.hidden) {
        loadNotifications();
    }
}

document.addEventListener('click', function (e) {
    var wrap = document.querySelector('.sb-notification-wrap');
    var pop = document.getElementById('noticePopover');
    if (pop && !pop.hidden && wrap && !wrap.contains(e.target)) pop.hidden = true;
});

document.addEventListener('keydown', function (e) {
    if (e.key === 'Escape') {
        closeSidebar();
        var pop = document.getElementById('noticePopover');
        if (pop) pop.hidden = true;
        hideHelpModal();
    }
});

document.addEventListener('DOMContentLoaded', function () {
    fetchUnreadCount();

    // Tự động đóng sidebar khi chọn menu trên màn hình nhỏ
    document.querySelectorAll('#sbSidebar .sb-nav-item').forEach(function (link) {
        link.addEventListener('click', function () {
            if (window.innerWidth <= 1024) closeSidebar();
        });
    });

    var flash = document.body.dataset.flash;
    if (flash) showToast(flash);
});

// Help modal
function showHelpModal() {
    var modal = document.getElementById('helpModal');
    if (modal) modal.hidden = false;
}

function hideHelpModal() {
    var modal = document.getElementById('helpModal');
    if (modal) modal.hidden = true;
}
