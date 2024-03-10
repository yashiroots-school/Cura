
//$(document).ready(function () {
//    //$("#DataListItemTable").dataTable();
//});
function ClickDataListName() {
    $('#DataListName').attr("readonly", false);
}
function SaveDataList() {
    if ($('#DataListName').val() == "") {
        alert("Please enter the DataListName");
        return;
    }
    $.ajax({
        url: "/DataListItem/SaveDataList",
        data: { DataListId: $('#DataListId').val(), DataListName: $('#DataListName').val() },
        type: "POST",
        dataType: "json",
        success: function (result) {
            //clearCouncil();
            //var iscode = $.cookie("iscode");
            //if (iscode == "200") {
            $('#DataListName').val("").attr("readonly", true);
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

function SaveDataListItem() {
    if ($('#DataListId1').val() == "") {
        alert("Please enter the DataListName");
        return;
    }
    $.ajax({
        url: "/DataListItem/SaveDataListItem",
        data: { DataListId: $('#DataListId1').val(), DataListItemId: $('#DataListItemId').val(), DataListItem: $('#DataListItem').val() },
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
    $('#DataListId1,#DataListItemId,#DataListItem').val('');
    $('#ItemSaveBtnId').text("Save");
    //window.Location = "../DataListItem/DataListItem";
    window.location.reload();

}
function GetDataListItem(dataListItemId) {
    $.ajax({
        url: "/DataListItem/GetDataListItem",
        data: { DataListItemId: dataListItemId },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != "") {
                $('#DataListId1').val(data.dataListId);
                $('#DataListItemId').val(data.dataListItemId);
                $('#DataListItem').val(data.dataListItem);
                $('#ItemSaveBtnId').text("Update");
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}