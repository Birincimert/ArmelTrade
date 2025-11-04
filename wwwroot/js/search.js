/* ===================================
   ARMELTRADE - ARAMA FONKSIYONLARI
   Product Search & Suggestions
   =================================== */

$(document).ready(function () {
    const searchInput = $('#searchInput');
    const suggestionsContainer = $('#searchSuggestions');
    const searchForm = $('#searchForm');
    let searchTimeout;

    // Localization deðerlerini al
    const loc = window.AppLocalization || {
        searchNoResults: 'No results found',
        searchError: 'An error occurred',
        searchViewAll: 'View all results'
    };

    // AJAX Arama önerileri
    searchInput.on('keyup', function () {
        const query = $(this).val().trim();

        // Önceki timeout'u temizle (debounce)
        clearTimeout(searchTimeout);

        if (query.length < 3) {
            suggestionsContainer.hide();
            return;
        }

        // 300ms gecikmeden sonra sorguyu gönder (kullanýcý yazarken)
        searchTimeout = setTimeout(function () {
            $.ajax({
                url: '/Home/SearchProducts',
                type: 'GET',
                data: { q: query },
                success: function (data) {
                    if (data.length > 0) {
                        displaySuggestions(data);
                    } else {
                        // Localized mesaj
                        suggestionsContainer.html(`<div class="p-3 text-center text-muted">${loc.searchNoResults}</div>`).show();
                    }
                },
                error: function () {
                    // Localized hata mesajý
                    suggestionsContainer.html(`<div class="p-3 text-center text-danger">${loc.searchError}</div>`).show();
                }
            });
        }, 300);
    });

    // Önerileri göster
    function displaySuggestions(products) {
        let html = '';

        products.forEach(function (product) {
            const categoryLabel = product.category ? `<small class="text-muted">${product.category}</small>` : '';
            const imageHtml = product.image ? `<img src="${product.image}" alt="${product.name}" class="rounded" style="width: 40px; height: 40px; object-fit: cover; margin-right: 10px;">` : '';

            html += `
                <a href="/Home/ProductDetail/${product.id}" 
                   class="dropdown-item p-2 d-flex align-items-center hover-light text-decoration-none"
                   style="border-bottom: 1px solid #e9ecef;">
                    ${imageHtml}
                    <div>
                        <div class="fw-500" style="color: #1a1a1a;">${highlightQuery(product.name)}</div>
                        ${categoryLabel}
                    </div>
                </a>
            `;
        });

        // "Tümünü Gör" linki - localized
        const query = searchInput.val().trim();
        html += `
            <div class="p-2 text-center border-top">
                <a href="/Home/SearchResults?q=${encodeURIComponent(query)}" 
                   class="btn btn-sm btn-outline-primary w-100">
                    <i class="bi bi-arrow-right me-1"></i> ${loc.searchViewAll} (${products.length})
                </a>
            </div>
        `;

        suggestionsContainer.html(html).show();
    }

    // Sorguyu ürün adýnda vurgula
    function highlightQuery(text) {
        const query = searchInput.val().trim();
        const regex = new RegExp(`(${query})`, 'gi');
        return text.replace(regex, '<strong style="color: var(--red-primary);">$1</strong>');
    }

    // Dýþýna týklandýðýnda önerileri kapat
    $(document).on('click', function (e) {
        if (!$(e.target).closest('.search-bar-container').length) {
            suggestionsContainer.hide();
        }
    });

    // Forma ENTER basýldýðýnda submit et
    searchForm.on('submit', function () {
        const query = searchInput.val().trim();
        if (query.length < 3) {
            event.preventDefault();
            searchInput.focus();
            return false;
        }
    });
});