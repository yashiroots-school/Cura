function SaveDataList() {
    if ($('#DataListName').val() == "") {
        alert("Please enter the data list name");
        return false;
    }
    $.ajax({
        url: "/AdmitPatient/SaveDataList",
        data: { DataListName: $('#DataListName').val() },
        type: "POST",
        dataType: "json",
        success: function (result) {
            $('#DataListName').val("");
            $('#DataListId1').append("<option value='" + result.inPatientDataListID + "'>" + result.dataListName + "</option>");
        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });
}

function SaveDataListItem() {
    let listItemId = $('#DataListId1').val();
    if (listItemId == "") {
        alert("Please enter the DataListName");
        return;
    }
    else {
        let listItemText = $('#DataListId1 option:selected').text();
        let listItemArr = [];
        $('.clsListName').each(function () {
            listItemArr.push($(this)[0].innerText);
        })

        if ($.inArray(listItemText, listItemArr) > -1) {
            alert("A value has already been defined for the selected Data List Item.");
            return false;
        }
    }

    $.ajax({
        url: "/AdmitPatient/SaveDataListItem",
        data: {
            DataListId: listItemId, DataListItem: $('#DataListItem').val(), isDayBased: $('#chkDayBased').prop('checked') },
        type: "POST",
        dataType: "json",
        success: function (result) {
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
    window.location.reload();
}

function EditDataListItem(dataListItemId) {
    $('#txtListValue_' + dataListItemId).show();
    $('#lblListItemValue_' + dataListItemId).hide();
    $('#lblDayBased_' + dataListItemId).hide();
    $('#chkDayBased_' + dataListItemId).show();

    $('#spnEdit_' + dataListItemId).hide();
    $('#spnDelete_' + dataListItemId).hide();
    $('#spnUpdate_' + dataListItemId).show();
    $('#spnCancel_' + dataListItemId).show();
}

function CancelEditDataList(dataListItemId) {
    $('#txtListValue_' + dataListItemId).hide();
    $('#lblListItemValue_' + dataListItemId).show();
    $('#lblDayBased_' + dataListItemId).show();
    $('#chkDayBased_' + dataListItemId).hide();

    $('#spnEdit_' + dataListItemId).show();
    $('#spnDelete_' + dataListItemId).show();
    $('#spnUpdate_' + dataListItemId).hide();
    $('#spnCancel_' + dataListItemId).hide();
}

function UpdateDataListItem(dataListItemId) {
    let itemValue = $('#txtListValue_' + dataListItemId).val();
    let isDayBased = $('#chkDayBased_' + dataListItemId).prop('checked');
    $.ajax({
        url: "/AdmitPatient/UpdateDataListItem",
        data: {
            DataListItemId: dataListItemId, ItemValue: itemValue, isDayBased: isDayBased
        },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data == "") {
                $('#lblListItemValue_' + dataListItemId).text(itemValue);
                $('#lblDayBased_' + dataListItemId).text(isDayBased == true ? "Yes" : "No");
                CancelEditDataList(dataListItemId);
            }
            else {
                alert(data);
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}

function DeleteDataListItem(id) {
    if (window.confirm("Are you sure you want to delete this record?")) {
        $.ajax({
            url: '/AdmitPatient/DeleteDataListItem',
            data: {
                id: id
            },
            type: "POST",
            dataType: "json",
            success: function (result) {
                if (result != null && result != 'true' && result != true) {
                    alert("Unable to delete data as an error occurred");
                }
                else {
                    $('#row_' + id).hide();
                    alert("Data deleted successfully");
                }
            },
            error: function (errormessage) {
                alert("Unable to delete data as an error occurred. The error is: " + errormessage);
            }
        });
    }
}