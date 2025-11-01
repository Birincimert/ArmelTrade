/* ===================================
   ARMEL TRADE ADMIN PANEL SCRIPTS
   Modern, Interactive & Responsive
   =================================== */

$(document).ready(function () {
    
    // === SIDEBAR TOGGLE ===
    $('#sidebarCollapse').on('click', function () {
        $('#sidebar').toggleClass('collapsed');
        $('#content').toggleClass('expanded');
    });

    // === ACTIVE MENU ITEM ===
    // Mevcut sayfaya göre menü itemini aktif yap
    var currentPath = window.location.pathname;
    $('.sidebar-nav .nav-link').each(function() {
        var linkPath = $(this).attr('href');
        if (currentPath.includes(linkPath) && linkPath !== '/Admin') {
            $(this).addClass('active');
        }
    });

    // === AUTO HIDE ALERTS ===
    // 5 saniye sonra alert'leri otomatik kapat
    setTimeout(function() {
        $('.alert').fadeOut('slow', function() {
            $(this).remove();
        });
    }, 5000);

    // === CONFIRM DELETE ===
    // Silme iþlemleri için onay
    $('form[action*="Delete"]').on('submit', function(e) {
        if (!confirm('Bu öðeyi silmek istediðinizden emin misiniz? Bu iþlem geri alýnamaz!')) {
            e.preventDefault();
            return false;
        }
    });

    // === TOOLTIP INITIALIZATION ===
    var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });

    // === TABLE ROW CLICK ===
    // Tablo satýrýna týklandýðýnda düzenleme sayfasýna git
    $('.table tbody tr[data-href]').on('click', function() {
        window.location = $(this).data('href');
    }).css('cursor', 'pointer');

    // === IMAGE PREVIEW ===
    // Dosya seçildiðinde önizleme göster
    $('input[type="file"]').on('change', function(e) {
        var file = e.target.files[0];
        if (file && file.type.startsWith('image/')) {
            var reader = new FileReader();
            reader.onload = function(e) {
                var preview = $(this).closest('.form-group').find('.image-preview');
                if (preview.length) {
                    preview.attr('src', e.target.result).show();
                } else {
                    $(this).after('<img src="' + e.target.result + '" class="image-preview mt-2" style="max-width: 200px; border-radius: 0.5rem;">');
                }
            }.bind(this);
            reader.readAsDataURL(file);
        }
    });

    // === SEARCH FUNCTIONALITY ===
    // Tablolarda canlý arama
    $('#tableSearch').on('keyup', function() {
        var value = $(this).val().toLowerCase();
        $('.table tbody tr').filter(function() {
            $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1);
        });
    });

    // === SELECT ALL CHECKBOXES ===
    $('#selectAll').on('change', function() {
        $('.item-checkbox').prop('checked', $(this).prop('checked'));
    });

    // === RESPONSIVE SIDEBAR FOR MOBILE ===
    if ($(window).width() < 768) {
        $('#sidebar').removeClass('active');
        $('#sidebarCollapse').on('click', function() {
            $('#sidebar').toggleClass('active');
            $('.overlay').toggleClass('active');
        });

        // Sidebar dýþýna týklandýðýnda kapat
        $(document).on('click', function(e) {
            if (!$(e.target).closest('#sidebar, #sidebarCollapse').length) {
                $('#sidebar').removeClass('active');
            }
        });
    }

    // === FORM VALIDATION ENHANCEMENT ===
    // Form submit edildiðinde butonlarý disable et
    $('form').on('submit', function() {
        $(this).find('button[type="submit"]').attr('disabled', true)
            .html('<span class="spinner-border spinner-border-sm me-2"></span>Ýþleniyor...');
    });

    // === DATA TABLES ENHANCEMENT ===
    // Sayfalandýrma ve sýralama için DataTables entegrasyonu (opsiyonel)
    if (typeof $.fn.DataTable !== 'undefined') {
        $('.data-table').DataTable({
            language: {
                url: '//cdn.datatables.net/plug-ins/1.13.6/i18n/tr.json'
            },
            pageLength: 25,
            order: [[0, 'desc']]
        });
    }
});

// === SLUG GENERATOR ===
// Türkçe karakterleri dönüþtürerek URL-dostu slug oluþtur
function generateSlug(sourceSelector, targetSelector) {
    $(sourceSelector).on('keyup', function() {
        var text = $(this).val();
        var slug = text
            .toLowerCase()
            .replace(/ð/g, 'g')
            .replace(/ü/g, 'u')
            .replace(/þ/g, 's')
            .replace(/ý/g, 'i')
            .replace(/ö/g, 'o')
            .replace(/ç/g, 'c')
            .replace(/[^a-z0-9]+/g, '-')
            .replace(/^-+|-+$/g, '');
        $(targetSelector).val(slug);
    });
}

// === AJAX HELPER ===
// AJAX istekleri için yardýmcý fonksiyon
function ajaxRequest(url, method, data, successCallback, errorCallback) {
    $.ajax({
        url: url,
        type: method,
        data: data,
        success: function(response) {
            if (successCallback) successCallback(response);
        },
        error: function(xhr, status, error) {
            if (errorCallback) {
                errorCallback(xhr, status, error);
            } else {
                alert('Bir hata oluþtu: ' + error);
            }
        }
    });
}

// === TOAST NOTIFICATION ===
// Bootstrap toast bildirimleri
function showToast(message, type = 'info') {
    var bgClass = 'bg-' + type;
    var toastHtml = `
        <div class="toast align-items-center text-white ${bgClass} border-0" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="d-flex">
