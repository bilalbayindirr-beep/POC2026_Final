$(function () {
    var redirectToPosAfterSave = false;

    $('#btnSaveAndTestCampaign').on('click', function () {
        redirectToPosAfterSave = true;
    });

    $('#btnSaveCampaign').on('click', function () {
        redirectToPosAfterSave = false;
    });

    $('#createCampaignForm').on('submit', function (e) {
        e.preventDefault();

        var submitter = e.originalEvent && e.originalEvent.submitter;
        var shouldRedirect = submitter
            ? submitter.id === 'btnSaveAndTestCampaign'
            : redirectToPosAfterSave;

        var payload = {
            name: $('#campName').val(),
            minimumFuelAmount: parseFloat($('#campMinFuel').val()) || 0,
            targetDryCategory: parseInt($('#campCategory').val(), 10),
            discountPercentage: parseFloat($('#campDiscount').val()) || 0,
            validFrom: $('#campValidFrom').val(),
            validUntil: $('#campValidUntil').val(),
            isActive: true
        };

        abp.ajax({
            url: abp.appPath + 'api/app/campaign',
            type: 'POST',
            data: JSON.stringify(payload)
        }).then(function (created) {
            if (shouldRedirect && created && created.id) {
                window.location.href = abp.appPath + 'BBAY?campaignId=' + encodeURIComponent(created.id);
                return;
            }

            abp.notify.success('Yeni kampanya kuralı oluşturuldu.');
            location.reload();
        });
    });

    $(document).on('click', '.toggle-campaign-btn', function () {
        var id = $(this).data('id');
        abp.ajax({
            url: abp.appPath + 'api/app/campaign/' + id + '/toggle-active',
            type: 'POST'
        }).then(function () {
            abp.notify.info('Kampanya durumu güncellendi.');
            location.reload();
        });
    });
});
