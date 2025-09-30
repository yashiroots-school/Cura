var cnt = 0;
var isItemRowEdit = false;
var EditItemRowNo = 0;
var ddlDataProductQty
function AddTable() {
    debugger
    //var ddlDataProductQty = ProductQty();
    if (isItemRowEdit == false) {
        debugger
        $('#ProductNameError,#QuantityError').text('');
        if ($('#ProductName').val() == "") { $('#ProductNameError').text("Please enter the product name!"); return; }
        else if ($('#Quantity').val() == "" || $('#Quantity').val() == 0) { $('#QuantityError').text("Please enter the quantity!"); return; }
        if ($('#ddlManufacture').val() == 0) {
            var mftr = '';
        } else {
            var mftr = $('#ddlManufacture option:selected').text();
        }
        if ($('#ddlPQty').val() == "0") {
            var pqt = '';
        } else {
            var pqt = $('#ddlPQty option:selected').text();
        }

        cnt++;
        var htm = "";
        htm += '<tr id="ItemRow_' + cnt + '">';
        htm += '<td id="SerialNo_' + cnt + '">' + cnt + '</td>';

        htm += '<td style="display:none"  ><input type="text" id="ProductInformationId_' + cnt + '"  value=' + $('#ProductInformationId').val() + ' /></td>';
        htm += '<td style="display:none"  ><input type="text" id="ProductName' + cnt + '"  value=' + $('#ProductInformationId').val() + ' /></td>';
        htm += '<td style="display:none"  ><input type="text" id="ProductTypeId_' + cnt + '"  value=' + $('#ProductTypeId').val() + ' /></td>';
        htm += '<td style="display:none" id="tdProductNameT_' + cnt + '"><input type="text" id="ProductName_' + cnt + '"  value=' + $('#ProductName').val() + ' /></td>';
        htm += '<td id="tdProductNameL_' + cnt + '"><label   id="ProductName_' + cnt + '" >' + $('#ProductName').val() + '</label></td>';
        htm += '<td id="tdProductCodeL_' + cnt + '"><label   id="ProductCodeL_' + cnt + '" >' + $('#ProductType').val() + '</label></td>';


        htm += '<td style="display:none;padding:2px;"  id="tdManId_' + cnt + '"><select class="form-control" style=padding:2px;"  id="ManId_' + cnt + '"></select></td>';
        htm += '<td id="tdManName' + cnt + '"><label   id="ManName_' + cnt + '" >' + mftr + '</label></td>';
        htm += '<td style="display:none;padding:2px;" id="tdManName11' + cnt + '"><label   id="ManufactureId_' + cnt + '" >' + $('#ddlManufacture').val() + '</label></td>';

        htm += '<td style="display:none; width:10%;" id="tdQuantityT_' + cnt + '"><input class="form-control"  style=padding:2px;text-align:center;" type="number" id="Quantity_' + cnt + '" value="' + $('#Quantity').val() + '" /></td>';
        htm += '<td id="tdQuantityL_' + cnt + '"><label   id="QuantityL_' + cnt + '" >' + $('#Quantity').val() + '</label></td>';

        htm += '<td style="display:none; width:10%;" id="tdProcutQuantityT_' + cnt + '"><Select class="form-control" style=padding:2px;text-align:center;" id="PQuantity_' + cnt + '"></select></td>';
        htm += '<td id="tdPQuantityL_' + cnt + '"><label id="PQuantityL_' + cnt + '" >' + pqt + '</label></td>';
        htm += '<td  style="display:none; width:10%;" id="tdPQuantityL1_' + cnt + '"><label id="PQuantityLId_' + cnt + '" >' + $('#ddlPQty').val() + '</label></td>';
        //htm += '<td onclick="ItemTableEdit(' + cnt + ')"><input type="button" value="Edit" class="btn btn-info"/> </td>';
        //htm += '<td onclick="ItemTableDelete(' + cnt + ')"><button class="btn btn-danger">Delete</button></td>';

        htm += '<td class="col-md-2">';

        htm += '<span id="spnEdit_' + cnt + '" class="edit-icon"><a href="#"><img src="/Cura/img/edit.png" onclick="ItemTableEdit(' + cnt + ');" alt="Edit" height="15px;" width="15px"></a></span>';
        htm += '<span id="spnDelete_' + cnt + '" class="delete-icon"><a href="#"><img src="/Cura/img/delete.png" onclick="ItemTableDelete(' + cnt + ');" alt="Delete" height="15px;" width="15px"></a></span>';

        htm += '<span id="spnUpdate_' + cnt + '" class="delete-icon" style="display:none;><a href="#"><img src="/Cura/img/tick.png" onclick="UpdateItemTable(' + cnt + ');" alt="Delete" height="15px;" width="15px"></a></span>';
        //htm += '<span id="spnCancel_' + cnt + '" class="delete-icon" style="display:none;><a href="#"><img src="/Cura/img/cancel.png" onclick="CancelItemTable(' + cnt + ');" alt="Delete" height="15px;" width="15px"></a></span>';

        htm += '</td>';


        htm += '</tr>';
        
        $('#tbodyPOItem').append(htm);

        if ($('#ddlManufacture').val() != undefined && $('#ddlManufacture').val() != null) {
            var id = $('#ddlManufacture').val();
            $('#ManufactureId_' + cnt).text(id);
        }

        if ($('#ddlPQty').val() != undefined && $('#ddlPQty').val() != null) {
            var id = $('#ddlPQty').val();
            $('#PQuantityLId_' + cnt).text(id);
        }

        var rowcount = $('#tbodyPOItem tr').length;
        $('#lblCount').text('');
        $('#ddlManufacture').val(0).change();
        $('#ddlPQty').val(0).change();
    }
    else {
        $('#ProductName_' + EditItemRowNo).text($('#ProductName').val());
        $('#ProductTypeId_' + EditItemRowNo).text($('#ProductTypeName').val());
        $('#ManId_' + EditItemRowNo).text($('#ManId').val());
        $('#Quantity_' + EditItemRowNo).text($('#Quantity').val());
        EditItemRowNo = 0;
    }

    ClearText();
    //$('#ProductName,#ProductCode,#Quantity').val('');
    //isItemRowEdit = false;
}

function ClearText() {
    isItemRowEdit = false;
    $('#ProductName,#ProductCode,#Quantity,#ProductType').val('');
    //$('#ddlManufacture option[value="0"]').attr('selected', 'selected');
}
function UpdateItemTable(i) {

    $('#spnUpdate_' + i).hide();
    //$('#spnCancel_' + i).hide();
    $('#spnEdit_' + i).show();
    $('#spnDelete_' + i).show();

    $('#tdProductCodeL_' + i).show();
    //$('#tdProductNameL_' + i).show();
    $('#tdQuantityL_' + i).show();
    //$('#tdProductNameT_' + i).hide();
    $('#tdQuantityT_' + i).hide();
    $('#QuantityL_' + i).text($('#Quantity_' + i).val());

    $('#tdManId_' + i).hide();
    $('#tdProcutQuantityT_' + i).hide();
    $('#tdManName' + i).show();
    $('#tdPQuantityL_' + i).show();
    
    var tet = $('#PQuantity_' + i + ' option:selected').text();
    var id = $('#PQuantity_' + i).val();
    $('#PQuantityL_' + i).text(tet);
    $('#PQuantityLId_' + i).text(id);

    var id = $('#ManId_' + i).val();
    var tex = $('#ManId_' + i + ' option:selected').text();

    $('#ManName_' + i).text(tex);
    $('#ManufactureId_' + i).text(id);

}
function ItemTableEdit(i) {
    $('#spnUpdate_' + i).show();
    //$('#spnCancel_' + i).hide();
    $('#spnEdit_' + i).hide();
    $('#spnDelete_' + i).hide();

    //$('#tdProductNameL_' + i).hide();
    $('#tdQuantityL_' + i).hide();
    $('#tdPQuantityL_' + i).hide();
    $('#tdManName' + i).hide();

    $('#tdProductCodeL_' + i).show();
    //$('#tdProductNameT_' + i).show();
    $('#tdQuantityT_' + i).show();
    $('#tdManId_' + i).show()
    $('#tdProcutQuantityT_' + i).show()

    $.ajax({
        url: "/PurchaseOrder/GetPQty",
        type: "POST",
        success: function (result) {
            
            if (result != null) {
                var id = $('#PQuantityLId_' + i).text();
                if (id != undefined && id != '') {
                    $('#PQuantity_' + i).html('');
                    var html = '<option value="0">Select</option>';
                    for (var j = 0; j < result.qty.length; j++) {
                        if (result.qty[j].productQtyIs == id) {
                            html += '<option selected value="' + result.qty[j].productQtyIs + '">' + result.qty[j].productQty + '</option>';
                        }
                        else {
                            html += '<option value="' + result.qty[j].productQtyIs + '">' + result.qty[j].productQty + '</option>';
                        }

                    }
                    $('#PQuantity_' + i).append(html);
                }

                var idx = $('#ManufactureId_' + i).text();
                if (idx != undefined && idx != '') {
                    $('#ManId_' + i).html('');
                    var html = '<option value="0">Select</option>';
                    for (var j = 0; j < result.mftr.length; j++) {
                        if (result.mftr[j].manufactureId == idx) {
                            html += '<option selected value="' + result.mftr[j].manufactureId + '">' + result.mftr[j].mfrName + '</option>';
                        }
                        else {
                            html += '<option value="' + result.mftr[j].manufactureId + '">' + result.mftr[j].mfrName + '</option>';
                        }

                    }
                    $('#ManId_' + i).append(html);
                }
                
            }

        },
        error: function (errormessage) {
        }
    });


    //EditItemRowNo = i;
    //isItemRowEdit = true;
    //$('#ProductName').val($('#ProductName_' + i).text());
    //$('#Quantity').val($('#Quantity_' + i).text());
    //$('#ProductCode').val($('#ProductCode_' + i).text());
}
function ItemTableDelete(i) {
    $('#ItemRow_' + i).remove();
}


function CancelItemTable(i) {
    $('#spnUpdate' + i).hide();
    $('#spnCancel_' + i).hide();
    $('#spnEdit_' + i).show();
    $('#spnDelete_' + i).show();

    $('#tdProductNameL_' + i).hide();
    $('#tdQuantityL_' + i).hide();
    $('#tdProductNameT_' + i).show();
    $('#tdQuantityT_' + i).show();
}



function Add() {
    debugger
    cnt++;
    var htm = '';

    htm += '<div id="remove_' + cnt + '">';
    htm += '<input type="hidden" name="PurchaseOrderItem.Index" value="' + cnt + '">';
    htm += '<div style="width:20%;float:left;padding:5px;">';
    htm += '<input type="hidden" name="" id="PurchaseOrderItem_' + cnt + '__PurchaseOrderItemId"  name="PurchaseOrderItem[' + cnt + '].PurchaseOrderItemId" required="" class="form-control">';
    htm += '<input type="hidden" name="" id="PurchaseOrderItem_' + cnt + '__ProductInformationId" name="PurchaseOrderItem[' + cnt + '].ProductInformationId" required="" class="form-control">';
    htm += '<input type="text"   id="PurchaseOrderItem_' + cnt + '__ProductName"  name="PurchaseOrderItem[' + cnt + '].ProductName" required="" class="form-control">';
    htm += '</div>';
    htm += '<div style="width:20%;float:left;padding:5px;">';
    htm += '<input type="text"  id="PurchaseOrderItem_' + cnt + '__ProductCode"  name="PurchaseOrderItem[' + cnt + '].ProductCode" required="" class="form-control">';
    htm += '</div>';
    htm += '<div style="width:15%;float:left;padding:5px;">';
    htm += '<input type="text"  " id="PurchaseOrderItem_' + cnt + '__Quantity"  name="PurchaseOrderItem[' + cnt + '].Quantity" required="" class="form-control">';
    htm += '</div>';
    htm += '<div style="width:15%;float:left;padding:5px;">';
    htm += '<input type="text"  id="PurchaseOrderItem_' + cnt + '__UnitPrice"   name="PurchaseOrderItem[' + cnt + '].UnitPrice" required="" class="form-control">';
    htm += '</div>';
    htm += '<div style="width:15%;float:left;padding:5px;">';
    htm += '<input type="text"   id="PurchaseOrderItem_' + cnt + '__Amount"  name="PurchaseOrderItem[' + cnt + '].Amount" required="" class="form-control">';
    htm += '</div>';
    htm += '<div style="width:5%;float:left;padding:5px;">';
    //htm += '<input type="button" onclick="Add();" value="Add">';
    //htm += '<input type="button" onclick="Remove(' + cnt + ');" value="Remove" />';

    htm += '<button type="button" onclick="Add();" class="btn btn-info">Add</button>';
    //htm += '<button type="button"  onclick="Remove(' + cnt + ');" class="btn btn-danger" > Remove</button > ';

    //htm += '<button class="btn"><i  onclick="Add();" class="fa fa-plus"></i></button>';
    //htm += '<button class="btn" > <i onclick="Remove(' + cnt + ');" class="fa fa-close"></i></button > ';

    htm += '</div>';
    htm += '<div style="width:0%;float:left;padding:5px;">';
    htm += '<button type="button"  onclick="Remove(' + cnt + ');" class="btn btn-danger" > Remove</button > ';
    htm += '</div>';
    htm += '</div>';


    //htm += '<div id="remove_' + cnt + '">';
    //htm += '<input type="hidden" name="PurchaseOrderItem.Index" value="' + cnt + '" />';
    //htm += '<div style="width:20%;float:left;padding:5px;">';
    //htm += '<input htmlAttributes="{ class = form-control }" id="PurchaseOrderItem_' + cnt + '__ProductName" name="PurchaseOrderItem[' + cnt + '].ProductName" type="text" value="" />';
    //htm += '</div>';
    //htm += '<div style="width:20%;float:left;padding:5px;">';
    //htm += '<input htmlAttributes="{ class = form-control }" id="PurchaseOrderItem_' + cnt + '__ProductCode" name="PurchaseOrderItem[' + cnt + '].ProductCode" type="text" value="" />';
    //htm += '</div>';
    //htm += '<div style="width:15%;float:left;padding:5px;">';
    //htm += '<input data-val="true" data-val-number="The field Exprience must be a number." htmlAttributes="{ class = form-control }" id="PurchaseOrderItem_' + cnt + '__Quantity" name="PurchaseOrderItem[' + cnt + '].Quantity" type="text" value="" />';
    //htm += '</div>';
    //htm += '<div style="width:15%;float:left;padding:5px;">';
    //htm += '<input data-val="true" data-val-number="The field Exprience must be a number." htmlAttributes="{ class = form-control }" id="PurchaseOrderItem_' + cnt + '__UnitPrice" onblur = "AddAmount(' + cnt + ');" name="PurchaseOrderItem[' + cnt + '].UnitPrice" type="text" value="" />';
    //htm += '</div>';
    //htm += '<div style="width:15%;float:left;padding:5px;">';
    //htm += '<input data-val="true" data-val-number="The field Exprience must be a number." htmlAttributes="{ class = form-control }" id="PurchaseOrderItem_' + cnt + '__Amount" name="PurchaseOrderItem[' + cnt + '].Amount" type="text" value="" />';
    //htm += '</div>';

    //htm += '<div style="width:15%;float:left;padding:5px;">';
    //htm += '<input type="button" onclick="Add();" value="Add" />';
    //htm += '<input type="button" onclick="Remove(' + cnt + ');" value="Remove" />';
    //htm += '</div>';
    //htm += '</div>';

    $(htm).appendTo(addItem);
}
function Remove(i) {
    $('#remove_' + i + '').remove();
    //AddAmount(i);
}

//function CurrentDate()
//{
//    $('#PODate').val = @DateT
//}

function GetDataDateWise() {
    
    var fromDate = $("#fromDate").val();
    var toDate = $("#toDate").val();
    $('#tblPOReport').DataTable().destroy();
    // $('#tblBillingReport').DataTable().ajax.reload();
    LoadData(fromDate, toDate);
}



function LoadData(fromDate,toDate) {

    $("#tblPOReport").DataTable({
        preDrawCallback: function () {
            let el = $('div.dataTables_filter label');
            if (!el.parent('form').length) {
                el.wrapAll('<form action="javascript:void(0);"></form>').parent()
                    .attr('autocomplete', false)
                    .attr('autofill', false);
            }
        },
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        //retrieve: true,
        searching: { regex: true },
        ajax: {
            url: url_PurchaseOrderLoadTable + "?fromdate="+ fromDate + "&todate=" + toDate,// "/PurchaseOrder/LoadTable",
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },
        columns: [

            { data: "purchaseOrderId" },
            { data: "poNo" },
            { data: "poDate" },
            { data: "supplierName" },
            { data: "departmentName" },
            {
                data: "purchaseOrderId",
                render: function (data, type, row) {

                    if (isAdmin == "true") {
                        var html = '';
                        html += `<a href="/DepartmentPurchaseOrder/Edit/${data}"><img src="/Cura/img/edit.png" alt="print" width="20px;"></a>`;
                        html += `<span onclick="DeletePODetsils(${data})"><img src="/Cura/img/delete.png" alt="print" width="20px;"></span>`;
                        html += `<span class="print-icon"><a href="/DepartmentPurchaseOrder/POViewAsPDF/${data}" target="_blank"><img src="/Cura/img/print.svg" alt="View Image" height="15px;"></a></span>`;
                        html += `<span class="print-icon"><a href="/DepartmentPOReceived/Create/${data}"  >Received</a></span>`;
                        return html;
                    }
                    else {

                        var IsPremssion = permissions.filter(x => x.SubModuleName == 'PurchaseOrder' && x.ModuleName == 'Pharmacy');
                        var IsEdit = IsPremssion == undefined ? false : (IsPremssion[0].Edit ? true : false);
                        var IsDelete = IsPremssion == undefined ? false : (IsPremssion[0].Delete ? true : false);
                        var IsView = IsPremssion == undefined ? false : (IsPremssion[0].View ? true : false);

                        var html = '';
                        if (IsEdit) {
                            html += `<a href="/PurchaseOrder/Edit/${data}"><img src="/Cura/img/edit.png" alt="print" width="20px;"></a>`;
                        }
                        if (IsDelete) {
                            html += `<span onclick="DeletePODetsils(${data})"><img src="/Cura/img/delete.png" alt="print" width="20px;"></span>`;
                        }
                        if (IsView) {
                            html += `<span class="print-icon"><a href="/PurchaseOrder/POViewAsPDF/${data}" target="_blank"><img src="/Cura/img/print.svg" alt="View Image" height="15px;"></a></span>`;
                        }
                        html += `<span class="print-icon"><a href="/POReceived/Create/${data}">Received</a></span>`;
                        return html;
                    }
                }
            }
        ]
    });
}


var permissions = [];
var obj = {};
function getPemissions() {
    $.ajax({
        url: "/DashboardReception/GetPermissions",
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

function CreateNew() {
    window.location.href = url_CreateNew;
}

function SaveData() {
    
    if ($('#PONo').val() == "") {
        alert("please enter purchase order no");
        return;
    }
    else if ($('#SupplierName').val() == "") {
        alert("please select Supplier Name");
        return;
    }
    else if ($('#DepartmentId').val() == "") {
        alert("please select Supplier Name");
        return;
    }

    else if (cnt == 0) {
        alert("please enter the Purchase Details");
        return;
    }
    
    var obj = {};
    var DepartmentPurchaseOrderItem = [];
    for (var i = 1; i <= cnt; i++) {
        if ($('#ProductInformationId_' + i).val() != undefined) {
            obj = {};
            obj.ProductInformationId = $('#ProductInformationId_' + i).val();
            obj.ItemCode = $('#ProductCodeL_' + i).val();
            obj.ProductTypeId = $('#ProductTypeId_' + i).val();
            obj.Quantity = $('#QuantityL_' + i).text();
            obj.ManufactureId = $('#ManufactureId_' + i).text();
            //obj.ProductQtyId = $('#PQuantity_' + i).val() == undefined ? '' : $('#PQuantity_' + i).val();
            obj.ProductQtyId = $('#PQuantityLId_' + i).text();
            DepartmentPurchaseOrderItem.push(obj);
        }
    }

    var model = {
        "PurchaseOrderId": $('#PurchaseOrderId').val(),
        "PONo": $('#PONo').val(),
        "PODate": $('#PODate').val(),
        "DeliveryDate": $('#DeliveryDate').val(),
        "SupplyInformationId": $('#SupplyInformationId').val(),
        "SupplierName": $('#SupplierName').val(),
        "Description": $('#Description').val(),
        "DepartmentId": $("#DepartmentId").val(),
        "DepartmentPurchaseOrderItem": DepartmentPurchaseOrderItem
    }

    $.ajax({
        url: "/DepartmentPurchaseOrder/SaveData",
        data: model,
        type: "POST",
        dataType: "json",
        success: function (result) {
            alert(result);
            window.location.href = url_ManagePurchaseOrder;

        },
        error: function (errormessage) {

        }
    });
}
function GetOrderItem() {
    
    $.ajax({
        url: "/DepartmentPurchaseOrder/GetOrderItem",
        data: {
            id: $('#PurchaseOrderId').val(),
        },
        type: "POST",
        dataType: "json",
        success: function (data) {
            console.log(data)
            for (var i = 0; i < data.length; i++) {
                $('#PurchaseOrderItemId').val(data[i].purchaseOrderItemId);
                $('#ProductInformationId').val(data[i].productInformationId);
                $('#ProductName').val(data[i].productName);
                $('#ProductType').val(data[i].productTypeName);
                $('#ProductTypeId').val(data[i].productTypeId);
                $('#Quantity').val(data[i].quantity);
                $('#ddlManufacture').val(data[i].manufactureId).change();
                $('#ddlPQty').val(data[i].productQty).change();
                debugger

                AddTable();
            }

        },
        error: function (errormessage) {

        }
    });
}

function DeletePODetsils(id) {
    if (confirm("Are you sure want to delete!") == true) {

        $.ajax({
            url: "/PurchaseOrder/Delete",
            data: {
                id: id,
            },
            type: "POST",
            dataType: "json",
            success: function (data) {
                //LoadData();
                alert(data);
                window.location.href = url_ManagePurchaseOrder;
            },
            error: function (errormessage) {

            }
        });

    }
}


function setProductType() {
    
}

$(function () {
    
    $("#ProductName").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: '/PurchaseOrder/AutoCompleteProduct/',
                //data: "{'prefix': '" + request.term + "'}",
                data: { prefix: request.term },
                dataType: "json",
                type: "POST",
                //contentType: "application/json; charset=utf-8",
                success: function (data) {
                    response($.map(data, function (item) {
                        return item;
                    }))
                },
                error: function (response) {
                    alert(response.responseText);
                },
                failure: function (response) {
                    alert(response.responseText);
                }
            });
        },
        select: function (e, i) {
            $("#ProductName").val(i.item.label);
            $("#ProductCode").val(i.item.label1);
            $("#ProductInformationId").val(i.item.val);
            $("#ProductType").val(i.item.pro);
            $('#ProductTypeId').val(i.item.productType);
            $("#ManName").val(i.item.manufatureName);
            $('#ManId').val(i.item.manufatureid);
            GetQuantityCount(i.item.val);
        },
        minLength: 1
    });

    function GetQuantityCount(id) {
        $.ajax({
            url: '/PurchaseOrder/GetQuantityCount/',
            data: { id: id },
            dataType: "json",
            type: "POST",
            //contentType: "application/json; charset=utf-8",
            success: function (data) {
                $('#lblCount').text(data);
            },
            error: function (response) {
                alert(response);
            },
            failure: function (response) {
                alert(response);
            }
        });
    }

    $("#SupplierName").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: '/PurchaseOrder/AutoCompleteSupplyInfo/',
                //data: "{'prefix': '" + request.term + "'}",
                data: { prefix: request.term },
                dataType: "json",
                type: "POST",
                //contentType: "application/json; charset=utf-8",
                success: function (data) {
                    response($.map(data, function (item) {
                        return item;
                    }))
                },
                error: function (response) {
                    alert(response.responseText);
                },
                failure: function (response) {
                    alert(response.responseText);
                }
            });
        },
        select: function (e, i) {
            $("#SupplierName").val(i.item.label);
            $("#SupplyInformationId").val(i.item.val);
            $("#SupplierCode").val(i.item.label1);
        },
        minLength: 1
    });
});


