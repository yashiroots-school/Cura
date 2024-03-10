function ClickOutPatientDataName() {
    $('#OutPatientDataName').attr("readonly", false);
}
function SaveOutPatientList() {
    if ($('#OutPatientDataName').val() == "") {
        alert("Please enter the ListName");
        return;
    }
    $.ajax({
        url: "/OutPatientBillDataList/SaveOutPatientList",
        data: { OutPatientDataId: $('#OutPatientDataId').val(), OutPatientDataName: $('#OutPatientDataName').val() },
        type: "POST",
        dataType: "json",
        success: function (result) {
           
            $('#OutPatientDataName').val("").attr("readonly", true);
            alert(result);
           
        },
        error: function (errormessage) {
           
        }
    });
}

function SaveOutPatientListItem() {
    if ($('#OutPatientListName').val() == "") {
        alert("Please enter the ListName");
        return;
    }

    $.ajax({
        url: "/OutPatientBillDataList/SaveOutPatientListItem",
        data: { OutPatientDataId: $('#OutPatientDataId1').val(), OutPatientListId: $('#OutPatientListId').val(), OutPatientListName: $('#OutPatientListName').val() },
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
    $('#OutPatientDataId1,#OutPatientListId,#OutPatientListName').val('');
    $('#ItemSaveBtnId').text("Save");
    //window.Location = "../DataListItem/DataListItem";
    window.location.reload();

}
function GetOutPatientItem(OutPatientListId) {
    $.ajax({
        url: "/OutPatientBillDataList/GetOutPatientItem",
        data: { OutPatientDataId: OutPatientDataId },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != "") {
                $('#OutPatientDataId1').val(data.OutPatientDataId);
                $('#OutPatientListId').val(data.OutPatientListId);
                $('#OutPatientListName').val(data.OutPatientListName);
                $('#ItemSaveBtnId').text("Update");
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}