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

    var sampleDryProductsByCategory = {
        1: { productCode: 'DRY-COF-01', productName: 'Filtre Kahve', category: 1, quantity: 2, unitPrice: 80 },
        2: { productCode: 'DRY-WAT-01', productName: "Doğal Kaynak Suyu (6'lı)", category: 2, quantity: 2, unitPrice: 50 },
        3: { productCode: 'DRY-CAR-05', productName: 'Cam Suyu 5L', category: 3, quantity: 1, unitPrice: 150 },
        4: { productCode: 'DRY-SNK-01', productName: 'Karışık Kuruyemiş', category: 4, quantity: 2, unitPrice: 60 }
    };

    function createSampleDryLine(category) {
        var template = sampleDryProductsByCategory[category] || sampleDryProductsByCategory[1];
        return Object.assign({}, template);
    }

    function createFuelLineForThreshold(minFuelAmount, belowThreshold) {
        var minFuel = Math.max(0, Number(minFuelAmount) || 0);
        if (!belowThreshold) {
            var minFuelKurush = Math.round(minFuel * 100);
            var liters = minFuelKurush > 0 ? Math.ceil(minFuelKurush / 4000) : 10;
            return { fuelType: 1, pumpNumber: 1, liters: liters, unitPrice: 40 };
        }

        if (minFuel >= 80) {
            var belowLiters = Math.max(1, Math.floor((minFuel * 0.6) / 40));
            return { fuelType: 1, pumpNumber: 1, liters: belowLiters, unitPrice: 40 };
        }

        var belowPrice = Math.max(0.01, Number((minFuel * 0.5).toFixed(2)));
        return { fuelType: 1, pumpNumber: 1, liters: 1, unitPrice: belowPrice };
    }

    function fitSimulatorToViewport() {
        var $page = $('.bbay-simulator-page');
        if (!$page.length) {
            return;
        }
        if (window.innerWidth < 992 || window.innerHeight < 600) {
            $page.css('height', '');
            return;
        }
        var topOffset = $page[0].getBoundingClientRect().top + window.scrollY;
        var available = Math.floor(window.innerHeight - topOffset - 8);
        if (available >= 520) {
            $page.css('height', available + 'px');
        } else {
            $page.css('height', '');
        }
    }

    function highlightActiveCampaignRow(ruleId) {
        var normalized = (ruleId || '').toLowerCase();
        $('.campaign-quick-item').each(function () {
            var rowId = ($(this).attr('data-campaign-row-id') || '').toLowerCase();
            $(this).toggleClass('active-campaign-scenario', Boolean(normalized) && rowId === normalized);
        });
    }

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
                '<tr><td colspan="7" class="text-center text-muted py-2">' +
                'Sepet boş. Soldaki hızlı butonlarla yakıt ve market kalemi ekleyin.' +
                '</td></tr>'
            );
            $('#previewFuelTotal').text('0.00 TRY');
            $('#previewDryTotal').text('0.00 TRY');
            $('#previewCampaignName').text('-').attr('title', '');
            $('#previewDiscountTotal').text('-0.00 TRY');
            $('#previewNetTotal').text('0.00 TRY');
            return;
        }

        var fuelGrossTotal = 0;
        fuelLines.forEach(function (line, index) {
            var gross = Number(line.liters) * Number(line.unitPrice);
            fuelGrossTotal += gross;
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

        var dryGrossTotal = 0;
        var previewDry = (preview && preview.dryLines) ? preview.dryLines : [];
        dryLines.forEach(function (line, index) {
            var gross = Number(line.quantity) * Number(line.unitPrice);
            dryGrossTotal += gross;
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
            var appliedName = preview.appliedCampaignName || 'Kampanya uygulanmadı';
            $('#previewFuelTotal').text(formatMoney(preview.totalFuelAmount) + ' ' + preview.currency);
            $('#previewDryTotal').text(formatMoney(preview.totalDryGrossAmount) + ' ' + preview.currency);
            $('#previewCampaignName').text(appliedName).attr('title', appliedName);
            $('#previewDiscountTotal').text('-' + formatMoney(preview.totalDiscountAmount) + ' ' + preview.currency);
            $('#previewNetTotal').text(formatMoney(preview.netPayableAmount) + ' ' + preview.currency);
        } else {
            $('#previewFuelTotal').text(formatMoney(fuelGrossTotal) + ' TRY');
            $('#previewDryTotal').text(formatMoney(dryGrossTotal) + ' TRY');
            $('#previewCampaignName').text('-').attr('title', '');
            $('#previewDiscountTotal').text('-0.00 TRY');
            $('#previewNetTotal').text(formatMoney(fuelGrossTotal + dryGrossTotal) + ' TRY');
        }
    }

    function calculatePreview() {
        if (fuelLines.length === 0 && dryLines.length === 0) {
            highlightActiveCampaignRow($('#campaignRuleSelect').val());
            renderCart(null);
            return;
        }

        abp.ajax({
            url: abp.appPath + 'api/app/sale/calculate-preview',
            type: 'POST',
            data: JSON.stringify(buildPayload())
        }).then(function (result) {
            renderCart(result);
            highlightActiveCampaignRow(result.appliedCampaignRuleId || $('#campaignRuleSelect').val());
        }, function () {
            renderCart(null);
            $('#previewCampaignName').text('Kampanya uygulanamadı').attr('title', 'Kampanya uygulanamadı');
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
                $tbody.append('<tr><td colspan="7" class="text-center text-muted py-2">Henüz tamamlanmış karma satış fişi yok.</td></tr>');
                return;
            }

            res.items.forEach(function (sale) {
                var dateText = (sale.creationTime || '').replace('T', ' ').substring(0, 19);
                $tbody.append(
                    '<tr>' +
                    '<td><code>' + escapeHtml(sale.receiptNumber) + '</code></td>' +
                    '<td class="text-nowrap">' + escapeHtml(dateText) + '</td>' +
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

    function applyCampaignScenario($btn) {
        var ruleId = $btn.attr('data-rule-id') || '';
        var ruleName = $btn.attr('data-rule-name') || '';
        var minFuel = parseFloat($btn.attr('data-min-fuel')) || 0;
        var category = parseInt($btn.attr('data-category'), 10) || 1;
        var usable = $btn.attr('data-usable') === 'true';
        var mode = $btn.attr('data-mode') || 'eligible';
        var isBelowThreshold = mode === 'below-threshold';

        fuelLines = [createFuelLineForThreshold(minFuel, isBelowThreshold)];
        dryLines = [createSampleDryLine(category)];

        $('#campaignRuleSelect').val(ruleId);
        highlightActiveCampaignRow(ruleId);
        renderCart(null);
        calculatePreview();

        if (usable) {
            abp.notify.info(
                isBelowThreshold
                    ? ('"' + ruleName + '" için eşik altı test sepeti yüklendi.')
                    : ('"' + ruleName + '" için gereken ürünler sepete eklendi.')
            );
        }
    }

    $(document).on('click', '.btn-fill-campaign', function () {
        applyCampaignScenario($(this));
    });

    $('#btnTestAutoBestCampaign').on('click', function () {
        var $usableBtns = $('.btn-fill-campaign[data-usable="true"][data-mode="eligible"]');
        if ($usableBtns.length === 0) {
            $('#campaignRuleSelect').val('');
            highlightActiveCampaignRow(null);
            calculatePreview();
            return;
        }

        var maxMinFuel = 0;
        var seenCategories = {};
        var categories = [];

        $usableBtns.each(function () {
            var $btn = $(this);
            var minFuel = parseFloat($btn.attr('data-min-fuel')) || 0;
            var category = parseInt($btn.attr('data-category'), 10) || 1;

            if (minFuel > maxMinFuel) {
                maxMinFuel = minFuel;
            }
            if (!seenCategories[category]) {
                seenCategories[category] = true;
                categories.push(category);
            }
        });

        var addedAny = false;
        var currentFuelTotal = fuelLines.reduce(function (sum, line) {
            return sum + (Number(line.liters) || 0) * (Number(line.unitPrice) || 0);
        }, 0);

        if (fuelLines.length === 0) {
            fuelLines.push(createFuelLineForThreshold(maxMinFuel, false));
            addedAny = true;
        } else if (currentFuelTotal < maxMinFuel) {
            fuelLines.push(createFuelLineForThreshold(maxMinFuel - currentFuelTotal, false));
            addedAny = true;
        }

        var existingDryCategories = {};
        dryLines.forEach(function (line) {
            existingDryCategories[line.category] = true;
        });

        categories.forEach(function (cat) {
            if (!existingDryCategories[cat]) {
                dryLines.push(createSampleDryLine(cat));
                existingDryCategories[cat] = true;
                addedAny = true;
            }
        });

        $('#campaignRuleSelect').val('');
        highlightActiveCampaignRow(null);
        renderCart(null);
        calculatePreview();
        abp.notify.info(
            addedAny
                ? 'Mevcut sepet korundu; eksik aktif kampanya kalemleri eklendi ve en uygun kampanya hesaplandı.'
                : 'Mevcut sepet korunarak otomatik en uygun kampanya (CampaignManager) hesaplandı.'
        );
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
        dryLines.push(createSampleDryLine(1));
        renderCart(null);
        calculatePreview();
    });

    $('#btnPresetWater').on('click', function () {
        dryLines.push(createSampleDryLine(2));
        renderCart(null);
        calculatePreview();
    });

    $('#btnPresetWiper').on('click', function () {
        dryLines.push(createSampleDryLine(3));
        renderCart(null);
        calculatePreview();
    });

    $('#btnPresetSnack').on('click', function () {
        dryLines.push(createSampleDryLine(4));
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
        $('#campaignRuleSelect').val('');
        highlightActiveCampaignRow(null);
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
        highlightActiveCampaignRow($(this).val());
        calculatePreview();
    });

    $('#btnPreviewSale').on('click', function () {
        calculatePreview();
    });

    $('#btnCompleteSale').on('click', function () {
        var $btn = $(this);
        if ($btn.attr('data-can-create-sale') !== 'true') {
            abp.notify.warn('Satış fişi kesmek için BBAY.Sales.Create yetkisine sahip bir hesapla giriş yapın (ör. admin / Password1).');
            return;
        }

        if (fuelLines.length === 0 && dryLines.length === 0) {
            abp.notify.warn('Satışı tamamlamak için sepete en az bir yakıt veya market kalemi ekleyin.');
            return;
        }

        $btn.prop('disabled', true);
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
            highlightActiveCampaignRow(null);
            renderCart(null);
            refreshDashboard();
        }).always(function () {
            $btn.prop('disabled', false);
        });
    });

    fitSimulatorToViewport();
    $(window).on('resize', fitSimulatorToViewport);

    var queryCampaignId = new URLSearchParams(window.location.search).get('campaignId');
    if (queryCampaignId) {
        var normalizedTarget = queryCampaignId.toLowerCase();
        var $matchedBtn = $('.btn-fill-campaign[data-mode="eligible"]').filter(function () {
            return ($(this).attr('data-rule-id') || '').toLowerCase() === normalizedTarget;
        });

        if ($matchedBtn.length > 0) {
            applyCampaignScenario($matchedBtn.first());
        }

        if (window.history && typeof window.history.replaceState === 'function') {
            window.history.replaceState({}, document.title, window.location.pathname);
        }
    }
});
