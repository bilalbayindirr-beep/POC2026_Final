$(function () {
    $('#createCampaignForm').on('submit', function (e) {
        e.preventDefault();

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
        }).then(function () {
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
