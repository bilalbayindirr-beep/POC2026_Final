$(function () {
    var fuelLines = [];
    var dryLines = [];

    var fuelTypeNames = {
        1: 'Kurşunsuz 95',
        2: 'Motorin',
        3: 'LPG'
    };

    var dryCategoryNames = {
        1: 'Kahve',
        2: 'Su',
        3: 'Oto Bakım',
        4: 'Atıştırmalık'
    };

    function formatMoney(value) {
        return Number(value || 0).toFixed(2);
    }

    function escapeHtml(text) {
        return $('<div>').text(text || '').html();
    }

    function buildPayload() {
        var selectedRule = $('#campaignRuleSelect').val();
        return {
            selectedCampaignRuleId: selectedRule ? selectedRule : null,
            fuelLines: fuelLines,
            dryLines: dryLines
        };
    }

    function renderCart(preview) {
        var $body = $('#cartBody');
        $body.empty();

        var totalCount = fuelLines.length + dryLines.length;
        $('#cartItemBadge').text(totalCount + ' kalem');

        if (totalCount === 0) {
            $body.append(
                '<tr><td colspan="7" class="text-center text-muted py-3">' +
                'Sepet boş. Soldaki hızlı butonlarla yakıt ve market kalemi ekleyin.' +
                '</td></tr>'
            );
            $('#previewFuelTotal').text('0.00 TRY');
            $('#previewDryTotal').text('0.00 TRY');
            $('#previewCampaignName').text('-');
            $('#previewDiscountTotal').text('-0.00 TRY');
            $('#previewNetTotal').text('0.00 TRY');
            return;
        }

        fuelLines.forEach(function (line, index) {
            var gross = Number(line.liters) * Number(line.unitPrice);
            $body.append(
                '<tr>' +
                '<td><span class="badge bg-primary">Yakıt</span></td>' +
                '<td>' + escapeHtml(fuelTypeNames[line.fuelType] || 'Yakıt') + ' (Pompa #' + line.pumpNumber + ')</td>' +
                '<td class="text-end">' + Number(line.liters).toFixed(2) + ' L</td>' +
                '<td class="text-end">' + formatMoney(line.unitPrice) + '</td>' +
                '<td class="text-end">' + formatMoney(gross) + '</td>' +
                '<td class="text-end">-</td>' +
                '<td class="text-end"><button type="button" class="btn btn-sm btn-link text-danger p-0 remove-fuel" data-index="' + index + '"><i class="fas fa-times"></i></button></td>' +
                '</tr>'
            );
        });

        var previewDry = (preview && preview.dryLines) ? preview.dryLines : [];
        dryLines.forEach(function (line, index) {
            var gross = Number(line.quantity) * Number(line.unitPrice);
            var matched = previewDry[index];
            var discount = matched ? matched.discountAmount : 0;
            $body.append(
                '<tr>' +
                '<td><span class="badge bg-success">Market</span></td>' +
                '<td>' + escapeHtml(line.productName) + ' <small class="text-muted">(' + escapeHtml(dryCategoryNames[line.category] || '') + ')</small></td>' +
                '<td class="text-end">' + line.quantity + ' ad</td>' +
                '<td class="text-end">' + formatMoney(line.unitPrice) + '</td>' +
                '<td class="text-end">' + formatMoney(gross) + '</td>' +
                '<td class="text-end text-success">' + (discount > 0 ? '-' + formatMoney(discount) : '0.00') + '</td>' +
                '<td class="text-end"><button type="button" class="btn btn-sm btn-link text-danger p-0 remove-dry" data-index="' + index + '"><i class="fas fa-times"></i></button></td>' +
                '</tr>'
            );
        });

        if (preview) {
            $('#previewFuelTotal').text(formatMoney(preview.totalFuelAmount) + ' ' + preview.currency);
            $('#previewDryTotal').text(formatMoney(preview.totalDryGrossAmount) + ' ' + preview.currency);
            $('#previewCampaignName').text(preview.appliedCampaignName || 'Kampanya uygulanmadı');
            $('#previewDiscountTotal').text('-' + formatMoney(preview.totalDiscountAmount) + ' ' + preview.currency);
            $('#previewNetTotal').text(formatMoney(preview.netPayableAmount) + ' ' + preview.currency);
        }
    }

    function calculatePreview() {
        if (fuelLines.length === 0 && dryLines.length === 0) {
            renderCart(null);
            return;
        }

        abp.ajax({
            url: abp.appPath + 'api/app/sale/calculate-preview',
            type: 'POST',
            data: JSON.stringify(buildPayload())
        }).then(function (result) {
            renderCart(result);
        });
    }

    function refreshDashboard() {
        abp.ajax({
            url: abp.appPath + 'api/app/sale/today-shift-summary',
            type: 'GET'
        }).then(function (summary) {
            $('#kpiSaleCount').text(summary.completedSaleCount);
            $('#kpiFuelLiters').text(Number(summary.totalFuelLiters || 0).toFixed(2) + ' L');
            $('#kpiFuelGross').text(formatMoney(summary.totalFuelGrossAmount));
            $('#kpiDryGross').text(formatMoney(summary.totalDryGrossAmount) + ' ' + summary.currency);
            $('#kpiDiscount').text(formatMoney(summary.totalDiscountAmount));
            $('#kpiNetTotal').text(formatMoney(summary.totalNetAmount) + ' ' + summary.currency);
        });

        abp.ajax({
            url: abp.appPath + 'api/app/sale/recent-list?maxResultCount=10',
            type: 'GET'
        }).then(function (res) {
            var $tbody = $('#recentSalesBody');
            $tbody.empty();

            if (!res.items || res.items.length === 0) {
                $tbody.append('<tr><td colspan="7" class="text-center text-muted py-3">Henüz tamamlanmış karma satış fişi yok.</td></tr>');
                return;
            }

            res.items.forEach(function (sale) {
                var dateText = (sale.creationTime || '').replace('T', ' ').substring(0, 19);
                $tbody.append(
                    '<tr>' +
                    '<td><code>' + escapeHtml(sale.receiptNumber) + '</code></td>' +
                    '<td>' + escapeHtml(dateText) + '</td>' +
                    '<td>' + escapeHtml(sale.appliedCampaignName || '-') + '</td>' +
                    '<td class="text-end">' + formatMoney(sale.totalFuelAmount) + '</td>' +
                    '<td class="text-end">' + formatMoney(sale.totalDryGrossAmount) + '</td>' +
                    '<td class="text-end text-success fw-semibold">-' + formatMoney(sale.totalDiscountAmount) + '</td>' +
                    '<td class="text-end fw-bold">' + formatMoney(sale.netPayableAmount) + '</td>' +
                    '</tr>'
                );
            });
        });
    }

    $('#btnAddFuel').on('click', function () {
        fuelLines.push({
            fuelType: parseInt($('#fuelTypeSelect').val(), 10),
            pumpNumber: parseInt($('#fuelPumpInput').val(), 10) || 0,
            liters: parseFloat($('#fuelLitersInput').val()) || 0,
            unitPrice: parseFloat($('#fuelPriceInput').val()) || 0
        });
        renderCart(null);
        calculatePreview();
    });

    $('#btnAddDry').on('click', function () {
        dryLines.push({
            productCode: $('#dryCodeInput').val() || 'DRY-001',
            productName: $('#dryNameInput').val() || 'Market Ürünü',
            category: parseInt($('#dryCategorySelect').val(), 10),
            quantity: parseInt($('#dryQtyInput').val(), 10) || 0,
            unitPrice: parseFloat($('#dryPriceInput').val()) || 0
        });
        renderCart(null);
        calculatePreview();
    });

    $('#btnPresetFuel1200').on('click', function () {
        fuelLines.push({ fuelType: 1, pumpNumber: 2, liters: 30, unitPrice: 40 });
        renderCart(null);
        calculatePreview();
    });

    $('#btnPresetFuel600').on('click', function () {
        fuelLines.push({ fuelType: 2, pumpNumber: 4, liters: 15, unitPrice: 40 });
        renderCart(null);
        calculatePreview();
    });

    $('#btnPresetCoffee').on('click', function () {
        dryLines.push({ productCode: 'DRY-COF-01', productName: 'Filtre Kahve', category: 1, quantity: 2, unitPrice: 80 });
        renderCart(null);
        calculatePreview();
    });

    $('#btnPresetWiper').on('click', function () {
        dryLines.push({ productCode: 'DRY-CAR-05', productName: 'Cam Suyu 5L', category: 3, quantity: 1, unitPrice: 150 });
        renderCart(null);
        calculatePreview();
    });

    $('#btnPresetZeroLiters').on('click', function () {
        fuelLines.push({ fuelType: 1, pumpNumber: 1, liters: 0, unitPrice: 40 });
        renderCart(null);
        calculatePreview();
    });

    $('#btnClearCart').on('click', function () {
        fuelLines = [];
        dryLines = [];
        renderCart(null);
    });

    $(document).on('click', '.remove-fuel', function () {
        var idx = parseInt($(this).data('index'), 10);
        fuelLines.splice(idx, 1);
        renderCart(null);
        calculatePreview();
    });

    $(document).on('click', '.remove-dry', function () {
        var idx = parseInt($(this).data('index'), 10);
        dryLines.splice(idx, 1);
        renderCart(null);
        calculatePreview();
    });

    $('#campaignRuleSelect').on('change', function () {
        calculatePreview();
    });

    $('#btnPreviewSale').on('click', function () {
        calculatePreview();
    });

    $('#btnCompleteSale').on('click', function () {
        abp.ajax({
            url: abp.appPath + 'api/app/sale',
            type: 'POST',
            data: JSON.stringify(buildPayload())
        }).then(function (created) {
            abp.notify.success(
                'Fiş kesildi: ' + created.receiptNumber +
                ' | Net: ' + formatMoney(created.netPayableAmount) + ' ' + created.currency
            );
            fuelLines = [];
            dryLines = [];
            $('#campaignRuleSelect').val('');
            renderCart(null);
            refreshDashboard();
        });
    });
});
