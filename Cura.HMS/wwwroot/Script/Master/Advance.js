$(document).ready(function () {
    $("#tblAdvance").DataTable({
        autoWidth: true,
        paging: true,
        retrieve: true,
        searching: { regex: true }
    });
});

function saveAdvance() {
    let regId = $('#txtPatientRegistrationId').val();
    let amount = $('#txtAmount').val();

    if (regId == '') {
        $('#lblError').show();
        return false;
    }
    else {
        $('#lblError').hide();
    }

    if (amount == '' || parseFloat(amount) == 0) {
        $('#lblErrorAmount').show();
        return false;
    }
    else {
        $('#lblErrorAmount').hide();
    }

    $.ajax({
        url: '/AdmitPatient/AddAdvance',
        data: {
            patientRegId: regId,
            amount: amount,
            PaymentMode: $('#ddlPaymentMode option:selected').val()
        },
        type: "POST",
        dataType: "json",
        success: function (result) {
            if (result && result.indexOf("successfully") !== -1) {
                alert("Data Saved Successfully");
                window.location.reload();
            } else {
                alert(result);
            }
        },
        error: function (xhr, status, error) {
            var errorMessage = xhr.status + ': ' + xhr.statusText;
            alert('Error - ' + errorMessage);
        }
    });

}