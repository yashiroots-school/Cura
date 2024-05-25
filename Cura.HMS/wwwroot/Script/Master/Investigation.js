function SaveMulti() {
    
    var id = $('#Tests').val();
    var testName = $('#txtTestParam').val();
    var negativeValue = $('#txtNeg').val();
    var investigationCategory = $('#InvestigationCategory').val();
    var unit = $('#txtunit').val();
    var Normal = '';
    for (var i = 1; i <=cnt; i++) {
        Normal += i+"_"+$('#NormalVale_' + i).text() + "|" ;
    }
    $.ajax({
        url: "/Investigation/SaveMultiNormalValue",
        data: {
            InvestigationListId: id,
            InvestigationListItem: testName,
            NormalValue: Normal,
            NegativeValue: negativeValue,
            InvestigationCategoryId: investigationCategory,
            Unit: unit,
        },
        type: "POST",
        dataType: "json",
        success: function (result) {
            if (result.success) {
                alert(result.message)
            }
            window.location.reload();
        },
        error: function (errormessage) {
            alert("Something Went wrong.");
        }
    });
    cnt = 0;
}

var cnt = 0;
function add() {
    cnt++;
    
    html = '';
    html += '<tr>';
    html += '<td style="text-align:center;"><label id="TestName">' + $('#Tests option:selected').text() + '</label></td>';
    html += '<td style="display:none;"><label id="TestId">' + $('#Tests').val() + '</label></td>';
    html += '<td style="text-align:center;"><label id="TestParameter">' + $('#txtTestParam').val() + '</label></td>';
    html += '<td style="text-align:center;"><label id="NormalVale_'+cnt+'">' + $('#txtNormal').val() + '</label></td>';
    html += '</tr>';
    $('#tbAdd').append(html);
    $('#txtNormal').val('');
}


function LoadData() {
    $("#tblInvestigationList").DataTable({
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        searching: { regex: true },
        ajax: {
            url: "/Investigation/LoadTable",
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },
        columns: [
            { data: "investigationListId" },
            { data: "investigationListName" },
            {
                data: "investigationListId",
                render: function (data, type, dataToSet) {
                    if (isAdmin == "true") {
                        return `<span class="edit-icon" onclick="EditInvestigationList('${dataToSet.investigationListId}','${dataToSet.investigationListName}')"><img src="/Cura/img/edit.png" alt="Edit Image" height="15px;" width="15px"></span>                            
                            <span class="delete-icon" onclick="OnClickInvestigationListDelete('${dataToSet.investigationListId}')"><a href="#"><img src="/Cura/img/delete.png" alt="Delete Image" height="15px;"></a></span>`;
                    }
                    else {
                        return `<span class="edit-icon" onclick="EditInvestigationList('${dataToSet.investigationListId}','${dataToSet.investigationListName}')"><img src="/Cura/img/edit.png" alt="Edit Image" height="15px;" width="15px"></span>`;
                    }
                }
            }
        ]
    });
}


function LoadTblInvestigationListItem() {
    
    $("#tblInvestigationListItem").DataTable({
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        searching: { regex: true },
        ajax: {
            url: "/Investigation/LoadTblInvestigationListItem",
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            },
            error: function (data) {
                alert()
            },
        },
        columns: [
            { data: "tb_InvestigationData.investigationListId" },
            { data: "tb_InvestigationData.investigationListName" },
            { data: "investigationDataId" },
            { data: "investigationListItem" }, 
            {
                data: "normalValue",
                render: function (data, type, dataToSet) {
                    //debugger
                    var temp = '';
                    var tc = '';
                    temp = dataToSet.normalValue;
                    if (temp === null)
                        return '';
                    var abt = temp.split('|');
                    if (abt.length>1) {
                        for (var i = 0; i < abt.length; i++) {
                            tc += '' + abt[i].split('_')[1]+',';
                        }
                        return tc.substring(0,tc.length-1);
                    }
                    return temp;
                }
            },
            { data: "negativeValue" },
            { data: "unit" },
            { data: "tb_InvestigationCategory.investigationCategoryName" },
            {
                data: "tb_InvestigationData.InvestigationListId",
                render: function (data, type, dataToSet) {
                    if (isAdmin == "true") {
                        return `<span class="edit-icon"><a href="/Investigation/EditNormalValue?investigationListId=${dataToSet.tb_InvestigationData.investigationListId}&investigationListName=${dataToSet.tb_InvestigationData.investigationListName}&investigationDataId=${dataToSet.investigationDataId}&investigationListItem=${dataToSet.investigationListItem}"><img src="/Cura/img/edit.png" alt="Edit Image" height="15px;" width="15px"></a></span>
                                <span class="delete-icon" onclick="OnClickInvestigationDataListDelete('${dataToSet.investigationDataId}')"><img src="/Cura/img/delete.png" alt="Delete Image" height="15px;"></span>`;

                        //`<span class="edit-icon" onclick="EditInvestigationDataList('${dataToSet.tb_InvestigationData.investigationListId}','${dataToSet.tb_InvestigationData.investigationListName}','${dataToSet.investigationDataId}','${dataToSet.investigationListItem}','${dataToSet.normalValue}','${dataToSet.unit}','${dataToSet.tb_InvestigationCategory.investigationCategoryName}','${dataToSet.negativeValue}')"><img src="/Cura/img/edit.png" alt="Edit Image" height="15px;" width="15px"></span>                            
                        //    <span class="delete-icon" onclick="OnClickInvestigationDataListDelete('${dataToSet.investigationDataId}')"><img src="/Cura/img/delete.png" alt="Delete Image" height="15px;"></span>`;
                    }
                    else {
                        return `<span class="edit-icon" onclick="EditInvestigationDataList('${dataToSet.tb_InvestigationData.investigationListId}','${dataToSet.tb_InvestigationData.investigationListName}','${dataToSet.investigationDataId}','${dataToSet.investigationListItem}','${dataToSet.normalValue}','${dataToSet.unit}','${dataToSet.tb_InvestigationCategory.investigationCategoryName}','${dataToSet.negativeValue}')"><img src="/Cura/img/edit.png" alt="Edit Image" height="15px;" width="15px"></span>`;
                    }                    
                }
            }
        ]
    });
}

function EditInvestigationList(listId, listName) {
    var result = {};
    result['listId'] = listId;
    result['listName'] = listName;

    var bodyHtml = $("<div />").append($('#modelEditInvestigationList').tmpl(result)).html();
    showModelDialogBox("Edit Investigation List", bodyHtml, true, true, "Save", "Close", "SaveInvestigationList('" + listId + "')", "", "", "");

}

function SaveInvestigationList(listId) {
    $('#editCategoryName').parent().find('span').remove();

    var editListName = $("#editTestName").val();

    if (editListName.length == 0)
        $('#editCategoryName').parent().append('<span class="model-error">Please fill the mandatory fields.</span>');

    if (editListName.length != 0) {
        $.ajax({
            url: "/Investigation/SaveInvestigationList",
            data: { listId: listId, listName: editListName },
            type: "POST",
            dataType: "json",
            success: function (result) {
                if (result == true) {
                    closeModelDialogBox();
                    showModelDialogBox("Success", "Record saved successfully.", false, true, "", "Close", "", "", "", "");
                    ReloadInvestigationList();
                }
                else {
                    showModelDialogBox("Alert", "An error occurred while processing your request.", false, true, "", "Close", "", "", "", "");
                }
            },
            error: function (errormessage) {

            }
        });
    }
}

function OnClickInvestigationListDelete(id) {
    showModelDialogBox("Delete", "Are you Sure ?", true, true, "Delete", "Close", "DeleteInvestigationList('" + id + "')", "", "", "");
}

function DeleteInvestigationList(listId) {
    $.ajax({
        url: "/Investigation/DeleteInvestigationList",
        data: { listId: listId },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data) {
                showModelDialogBox("Success", "Record deleted successfully.", false, true, "", "Close", "", "", "", "");
                ReloadInvestigationList();
            }
            else {
                showModelDialogBox("Alert", "An error occurred while processing your request/Data referred in other places.", false, true, "", "Close", "", "", "", "");
            }
        },
        error: function (errormessage) {
        }
    });
}

function ReloadInvestigationList() {
    
    $('#tblInvestigationList').DataTable().destroy();
    LoadData();
}

//---Edit Normal value
function EditInvestigationDataList(investigationListId, investigationListName, investigationDataId, investigationListItem, normalValue, unit, categoryName, negativeValue) {
    var result = {};
    result['listId'] = investigationListId;
    result['investigationList'] = window.InvestigationList;
    result['investigationListName'] = investigationListName;
    result['investigationDataId'] = investigationDataId;
    result['investigationListItem'] = investigationListItem;
    result['normalValue'] = normalValue;
    result['negativeValue'] = negativeValue;
    result['unit'] = unit;
    result['categoryName'] = categoryName;
    result['investigationCategory'] = window.investigationCategory; 

    var bodyHtml = $("<div />").append($('#modelEditInvestigationDataList').tmpl(result)).html();
    showModelDialogBox("Edit Investigation Datalist", bodyHtml, true, true, "Save", "Close", "SaveInvestigationDataList('" + investigationDataId + "')", "", "", "");

}

function SaveInvestigationDataList(dataListId) {
    $('#editUnit').parent().find('span').remove();

    var editListId = $("#editTestName option:selected").val();
    var editDataListName = $("#editTest").val();
    var editNormalValue = $("#editNormalValue").val();
    var editNegativeValue = $("#editNegativeValue").val();
    var editUnit = $("#editUnit").val();
    var editcategoryId = $("#editCategoryName option:selected").val();

    if (editListId.length == 0 || editDataListName.length == 0 || editcategoryId.length == 0)//|| editNormalValue.length == 0 || editUnit.length == 0 || editNegativeValue.length == 0
        $('#editUnit').parent().append('<span class="model-error">Please fill the mandatory fields.</span>');

    if (editListId.length != 0 && editDataListName.length != 0 && editcategoryId.length != 0) {//&& editNormalValue.length != 0 && editUnit.length != 0&& editNegativeValue.length != 0
        $.ajax({
            url: "/Investigation/SaveInvestigationDataList",
            data: { dataListId: dataListId, listId: editListId, dataListName: editDataListName, normalValue: editNormalValue, unit: editUnit, categoryId: editcategoryId, negativeValue: editNegativeValue },
            type: "POST",
            dataType: "json",
            success: function (result) {
                if (result == true) {
                    closeModelDialogBox();
                    showModelDialogBox("Success", "Record saved successfully.", false, true, "", "Close", "", "", "", "");
                    ReloadInvestigationDataList();
                }
                else {
                    showModelDialogBox("Alert", "An error occurred while processing your request.", false, true, "", "Close", "", "", "", "");
                }
            },
            error: function (errormessage) {

            }
        });
    }
}

function OnClickInvestigationDataListDelete(id) {
    showModelDialogBox("Delete", "Are you Sure ?", true, true, "Delete", "Close", "DeleteInvestigationDataList('" + id + "')", "", "", "");
}

function DeleteInvestigationDataList(dataListId) {
    $.ajax({
        url: "/Investigation/DeleteInvestigationDataList",
        data: { dataListId: dataListId },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data) {
                showModelDialogBox("Success", "Record deleted successfully.", false, true, "", "Close", "", "", "", "");
                ReloadInvestigationDataList();
            }
            else {
                showModelDialogBox("Alert", "An error occurred while processing your request/Data referred in other places.", false, true, "", "Close", "", "", "", "");
            }
        },
        error: function (errormessage) {
        }
    });
}

function ReloadInvestigationDataList() {
    $('#tblInvestigationListItem').DataTable().destroy();
    LoadTblInvestigationListItem();
}

function SaveRemarkData() {
    $('#editCategoryName').parent().find('span').remove();

    var testId = $("#ddlTest").val();
    var remrk = $("#remark").val();
    var desc = $("#desc").val();
    if (testId == '' || remark == '') {
        alert("Please fill mandatory fields");
        return;
    }

   
        $.ajax({
            url: "/Investigation/AddRemark",
            data: { listId: testId, remark: remrk, desc: desc },
            type: "POST",
            dataType: "json",
            success: function (result) {
                if (result.status == true) {
                    
                    showModelDialogBox("Success", "Record saved successfully.", false, true, "", "Close", "", "", "/Investigation/AddRemark", "/Investigation/AddRemark");
                    location.reload();
                    
                }
                else {
                    showModelDialogBox("Alert", "An error occurred while processing your request.", false, true, "", "Close", "", "", "", "");
                }
            },
            error: function (errormessage) {

            }
        });
    
}

function SaveCharges() {
    
    var tbl = document.getElementById("tblCHarges");
    var tblRow = tbl.rows.length;
    var obj = {};
    var Chares1 = [];
    for (var i = 1; i <= tblRow; i++) {
        obj = {};
        obj.InvestigationListId = $('#InvId_' + i).val();
        obj.Charges = $('#txtCharges_' + i).val();
        Chares1.push(obj);
    }
    var Chares = { "TestCharges": Chares1 };
    $.ajax({
        url: "/Investigation/SaveCharges",
        data: Chares,
        type: "POST",
        dataType: "json",
        success: function (data) {
            alert(data);
        },
        error: function (errormessage) {

        },
    });
}