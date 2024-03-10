function LoadData() {

    $("#tblPOReport").DataTable({
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        retrieve: true,
        searching: { regex: true },
        ajax: {
            url: url_load,
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },
        columns: [

            { data: "srNo" },
            { data: "name" },
            { data: "receivedAmount" },
            { data: "totalAmount" },
            { data: "discountAmount" },
            { data: "dueAmount" },
            {
                //data: "paitentId",
                render: function (data, type, row) {
                    var id = row.paitentId;
                    var html = `<div class="container" style="width:150px;">`;
                    html += `<div class="row">`;
                    html += `<div style="display:none"><input type="text" id="txtId" /></div>`;
                    if (isAdmin) {
                        html += `<span onclick="Edititems(${id})"><img src="/Cura/img/edit.png" alt="print" width="20px;"></span>&nbsp`;
                        html += `<span class="print-icon" onclick="GetPrintCommonBill(${id})"><img src="/Cura/img/print.svg" alt="View Image" height="15px;"></a></span>&nbsp&nbsp`;
                    }
                    else {
                        var IsPremssion = permissions.filter(x => x.SubModuleName == 'CommonBilling' && x.ModuleName == 'Account');
                        var IsEdit = IsPremssion == undefined ? false : (IsPremssion[0].Edit ? true : false);
                        var IsView = IsPremssion == undefined ? false : (IsPremssion[0].View ? true : false);
                        if (IsEdit) {
                            html += `<span onclick="Edititems(${id})"><img src="/Cura/img/edit.png" alt="print" width="20px;"></span>&nbsp`;
                        }
                        if (IsView) {
                            html += `<span class="print-icon" onclick="GetPrintCommonBill(${id})"><img src="/Cura/img/print.svg" alt="View Image" height="15px;"></a></span>&nbsp&nbsp`;
                        }
                    }
                    return html;
                }
            }
        ]
    });
}

var permissions = [];
var obj = {};
function getPemissions() {
    $.ajax({
        url: "/CommonBilling/GetPermissions",
        type: "POST",
        success: function (result) {
            
            for (var i = 0; i < result.length; i++) {
                obj = {};
                obj.RoleId = result[i].roleId;
                obj.ModuleName = result[i].moduleName;
                obj.SubModuleName = result[i].subModuleName;
                obj.Create = result[i].create;
                obj.View = result[i].view;
                obj.Edit = result[i].edit;
                obj.Delete = result[i].edit;
                permissions.push(obj);
            }
        },
        error: function (errormessage) {
        }
    });
}
function Edititems(id) {
    
    $('#txtId').val(id);
    window.location.href = '/CommonBilling/Edititems/' + id;
}
function GetPrintCommonBill(id) {
    
    $('#txtId').val(id);
    window.open('/CommonBilling/PrintCommonBill/' + id);
}