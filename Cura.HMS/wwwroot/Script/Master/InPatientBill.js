function ClickInPatientDataName() {
    $('#PatientBillDataName').attr("readonly", false);
}
function SaveInPatientList() {
    if ($('#PatientBillDataName').val() == "") {
        alert("Please enter the ListName");
        return;
    }
    $.ajax({
        url: "/InPatientBillDataList/SaveInPatientList",
        data: { InPatientBillDataId: $('#InPatientBillDataId').val(), PatientBillDataName: $('#PatientBillDataName').val() },
        type: "POST",
        dataType: "json",
        success: function (result) {
            //clearCouncil();
            //var iscode = $.cookie("iscode");
            //if (iscode == "200") {
            $('#PatientBillDataName').val("").attr("readonly", true);
            alert(result);
            //    $("#mymessage").css("color", "green");
            //    $('#myalertbox').modal({
            //        backdrop: 'static'
            //    });
            //    $("#myalertbox").modal("show");
            //    $.cookie('iscode', null, { path: '/' })
            //}

        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}

function SaveInPatientListItem() {
    if ($('#InPatientBillListName').val() == "") {
        alert("Please enter the ListName");
        return;
    }

    $.ajax({
        url: "/InPatientBillDataList/SaveInPatientListItem",
        data: { InPatientBillDataId: $('#InPatientBillDataId1').val(), InPatientBillListId: $('#InPatientBillListId').val(), InPatientBillListName: $('#InPatientBillListName').val() },
        type: "POST",
        dataType: "json",
        success: function (result) {
            alert(result);
            ClearDataListItem();

        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}
function ClearDataListItem() {
    $('#InPatientBillDataId1,#InPatientBillListId,#InPatientBillListName').val('');
    $('#ItemSaveBtnId').text("Save");
    //window.Location = "../DataListItem/DataListItem";
    window.location.reload();

}
function GetInPatientListName(InPatientBillListId) {
    $.ajax({
        url: "/InPatientBillDataList/GetInPatientListName",
        data: { InPatientBillListId: InPatientBillListId },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != "") {
                $('#InPatientBillDataId1').val(data.InPatientBillDataId);
                $('#InPatientBillListId').val(data.InPatientBillListId);
                $('#InPatientBillListName').val(data.InPatientBillListName);
                $('#ItemSaveBtnId').text("Update");
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}