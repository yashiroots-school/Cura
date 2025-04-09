$(document).ready(function () {
    $('#tblBedTransfers').DataTable();

    $('#btnDummy').on('click', function () {
        GetCurrentBed($('#txtPatientRegistrationId').val());
    });
});


function GetCurrentBed(patientRegistrationId) {    
    $.ajax({
        url: "/AdmitPatient/GetCurrentBedByPatientRegistrationId",
        data: { patientRegistrationId: patientRegistrationId },
        type: "POST",
        success: function (data) {
            if (data != null && data.isInvalidPatient == false) {
                $('#txtAdmittedOn').val(data.admittedOn);
                $('#txtBuilding').val(data.building);
                $('#txtRoom').val(data.room);
                $('#txtBed').val(data.bedNo);
                $('#hdnPatientTrackingId').val(data.patientTrackingId);
                $('#hdnAdmitPatientId').val(data.admitPatientBedId);
                ShowOrHideHiddenRows(1);
            }
            else {
                ShowOrHideHiddenRows(0);
                $('#txtPatientName').val('');
                $('#CardNo').val('');
                $('#txtAdmittedOn').val('');
                $('#txtBuilding').val('');
                $('#txtRoom').val('');
                $('#txtBed').val('');
                $('#hdnPatientTrackingId').val('0');
                $('#hdnAdmitPatientId').val('0');
                alert("Either this patient has been discharged or he is not yet admitted. Please use the Admit Patient screen for admitting new patients.")
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}

function ShowOrHideHiddenRows(show) {
    if (show == 1) {
        $('.hiddenRow').each(function () {
            $(this).show();
        })
    }
    else {
        $('.hiddenRow').each(function () {
            $(this).hide();
        });
    }
}

function saveTransfer() { 
    let insertNewBed = 0;
    let patientRegistrationId = $('#txtPatientRegistrationId').val();
    let patientTrackingId = $('#hdnPatientTrackingId').val();
    let admitPatientId = $('#hdnAdmitPatientId').val();
    let TransferDate = $('#txtTransferDate').val();
    let selectBed = $('#selectBed').val();
    let roomNo = $('#RoomNo').val();
    if (TransferDate == null || TransferDate == '') {
        alert("Transfer Date is required!");
        return;
    }
    let newBedId = $('#hdnBedId').val();
    if (admitPatientId != null && admitPatientId != '' && admitPatientId != '0') {
        insertNewBed = 1;
    }

    $.ajax({
        url: '/AdmitPatient/AddBedTransfer',
        data: {
            PatientRegId: patientRegistrationId, PatientTrackingId: patientTrackingId, AdmitPatientId: admitPatientId,
            TransferDate: TransferDate, InsertNewBed: insertNewBed, SelectBed: selectBed, RoomNo: roomNo
        },
        type: "POST",
        dataType: "json",
        success: function (result) {
            window.location.reload();
            alert("Data Saved Successfully");
        },
        error: function (errormessage) {

        }
    });
}