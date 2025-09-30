var cnt = 0;
var gblEditID = 0;
function AddStockTable() {
    debugger
    cnt++;
    var htm = "";
    htm += '<tr id="ItemRow_' + cnt + '">';
    htm += '<td id="SerialNo_' + cnt + '" style="padding:2px;width:5%;">' + cnt + '</td>';

    htm += '<td style="display:none"  ><input type="text" id="PurchaseOrderItemId_' + cnt + '"  value=' + $('#PurchaseOrderItemId').val() + ' /></td>';
    htm += '<td style="display:none"  ><input type="text" id="ProductInformationId_' + cnt + '"  value=' + $('#ProductInformationId').val() + ' /></td>';
    htm += '<td style="padding:2px;width:20%;"><input  class="form-control" type="text" id="ProductName_' + cnt + '"  value=' + $('#ProductName').val() + ' /></td>';
    htm += '<td style="padding:2px;width:10%;" ><input  class="form-control" type="text" id="BatchDes_' + cnt + '"  value="' + $('#BachNo').val() + '" /></td>';
    //htm += '<td style="padding:2px;width:10%;" ><select id="Position_' + cnt + '" class="form-control"></select></td>';
    htm += '<td style="padding:2px;width:7%;" ><input  class="form-control" type="number" id="Quantity_' + cnt + '"  value=' + $('#Quantity').val() + ' onchange="CalculateUnitAmountByQuantity(' + cnt + ')" /></td>';
    htm += '<td style="padding:2px;width:7%;" ><input  class="form-control" type="date" id="ExpiryDate_' + cnt + '"   value=' + b + ' /></td>';
    htm += '<td style="padding:2px;width:7%;" ><input  class="form-control" type="number" id="MRP_' + cnt + '"  value=' + $('#MRP').val() + ' /></td>';
    htm += '<td><input class="form-control" type="number" id="Vendor_' + cnt + '"  value=' + $('#VendorPrice').val() + ' /></td>';
    htm += '<td style="padding:2px;width:7%;" ><input  class="form-control" type="number" id="GST_' + cnt + '"  value=' + $('#GST').val() + ' /></td>';
    htm += '<td style="padding:2px;width:7%;" ><input  class="form-control" type="number" id="SGST_' + cnt + '"  value=' + $('#SGST').val() + ' /></td>';
    htm += '<td style="padding:2px;width:7%;" ><input  class="form-control" type="number" id="CGST_' + cnt + '"  value=' + $('#CGST').val() + ' /></td>';
    htm += '<td style="padding:2px;width:7%;" ><input  class="form-control" type="number" id="SaleUnit_' + cnt + '"  value="' + ($('#MRP').val() / $('#Quantity').val()).toFixed(2) + '" /></td>';

    htm += '<td style="display:none"><input type="number" id="PurchasePrice_' + cnt + '"  value=' + $('#UnitPrice').val() + ' /></td>';
    htm += '<td style="display:none"><input type="number" id="PurchaseUnit_' + cnt + '"  value=' + $('#Quantity').val() + ' /></td>';
    htm += '<td style="display:none"><input type="number" id="DepartmentId_' + cnt + '"  value=' + $('#DepartmentId').val() + ' /></td>';
    htm += '<td style="padding:2px;width:7%;" ><input  class="form-control" readonlys type="text" id="DepartmentName_' + cnt + '"  value=' + $('#DepartmentName').val() + ' /></td>';
    htm += '<td style="padding:2px;width:10%;" ><select id="Store_' + cnt + '" class="form-control"></select></td>';
    //htm += '<span id="spnEdit_' + cnt + '" class="edit-icon"><a href="#"><img src="/Cura/img/edit.png" onclick="ItemTableEdit(' + cnt + ');" alt="Edit" height="15px;" width="15px"></a></span>';
    //htm += '<span id="spnDelete_' + cnt + '" class="delete-icon"><a href="#"><img src="/Cura/img/delete.png" onclick="ItemTableDelete(' + cnt + ');" alt="Delete" height="15px;" width="15px"></a></span>';
    //htm += '<span id="spnUpdate_' + cnt + '" class="delete-icon" style="display:none;><a href="#"><img src="/Cura/img/tick.png" onclick="UpdateItemTable(' + cnt + ');" alt="Delete" height="15px;" width="15px"></a></span>';
    //htm += '<span id="spnCancel_' + cnt + '" class="delete-icon" style="display:none;><a href="#"><img src="/Cura/img/cancel.png" onclick="CancelItemTable(' + cnt + ');" alt="Delete" height="15px;" width="15px"></a></span>';
    htm += '</td>';
    htm += '</tr>';
    $('#tbodyPOItem').append(htm);
    var b = $('#Expiry').val();
    if (b != undefined && b != "") {
        var day = b.split('T')[0]
        $('#ExpiryDate_' + cnt).val(day);
    }

    //$('.tablebody').append(htm);

}

function CalculateUnitAmountByQuantity(cnt) {
    $('#SaleUnit_' + cnt).val($('#MRP_' + cnt).val() / $('#Quantity_' + cnt).val());
}

function CalculateQtyWithPrice1(i) {
    var qty = $('#Quantity_' + i).val();
    var price = $('#UnitPrice_' + i).val();
    var amt = parseFloat(qty) * parseFloat(price)
    $('#Amount_' + i).val(amt);
    CaluclationTotlAmount()

}


function CalculateQtyWithPrice(i) {
    var qty = $('#Quantity_' + i).val();
    var price = $('#UnitPrice_' + i).val();
    var disAMt = $('#DiscountAmount_' + i).val();
    var gst = $('#GST_' + i).val();
    var sgst = $('#SGST_' + i).val();
    var amt = parseFloat(qty) * parseFloat(price);
    //gst calculation
    var tot_price = (amt * gst / 100) + amt;

    tot_price = tot_price - parseFloat(disAMt);

    $('#Amount_' + i).val(parseFloat(tot_price, 2));
    CaluclationTotlAmount()
}

function CaluclationTotlAmount() {
    var totolAmt = 0;
    for (var i = 1; i <= cnt; i++) {
        if ($('#Amount_' + i).val() != undefined) {
            totolAmt = totolAmt + parseFloat($('#Amount_' + i).val());
        }
    }

    $('#GrandTotal,#TotalAmount').val(totolAmt);
}

function CalculateDiscountAmount() {
    var totalAmount = parseFloat($('#TotalAmount').val());
    var discountAmount = parseFloat($('#DiscountAmount').val());
    $('#GrandTotal').val(totalAmount - discountAmount);
}

function ItemTableEdit(i) {
    $('#spnUpdate_' + i).show();
    //$('#spnCancel_' + i).hide();
    $('#spnEdit_' + i).hide();
    $('#spnDelete_' + i).hide();



    //$('#tdProductNameL_' + i).hide();
    $('#tdQuantityL_' + i).hide();
    $('#tdProductCodeL_' + i).show();
    //$('#tdProductNameT_' + i).show();
    $('#tdQuantityT_' + i).show();

}
function ItemTableDelete(i) {
    $('#ItemRow_' + i).remove();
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
                permissions.push(obj);
            }


        },
        error: function (errormessage) {
        }
    });
}

function LoadData() {


    var table = $("#tblPOReport").DataTable({
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        retrieve: true,
        searching: { regex: true },
        ajax: {
            //url: url_StockLoadTable,//"/DepartmentStock/LoadTable",
            url: "/DepartmentStock/LoadTable",
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },
        columns: [
            {
                data: "stockId",
                render: function (data, type, row, meta) {
                    // Return the HTML for the checkbox
                    return `<input id="Chk_"${data} type="checkbox" class="select-checkbox datagrid-chkbox" />`;
                }
            },
            { data: "stockId" },
            { data: "productName" },
            { data: "batchDes" },
            //{ data: "batchStock" },
            { data: "expiryDate" },
            { data: "currentStock" },
            //{ data: "stockPosition" },
           // { data: "mPM_PHARMACY_Store" },
            //{ data: "mPM_PHARMACY_Position" },
           // { data: "mPM_HOSPITAL_PHARMACY_Store" },
            //{ data: "mPM_HOSPITAL_PHARMACY_Position" },
            {
                data: "stockId",
                render: function (data, type, row) {
                    if (isAdmin == "true") {
                        var html = '';
                        html += `<span onclick="GetEditStock(${data})"><img src="/Cura/img/edit.png" alt="print" width="20px;"></span>&nbsp`;
                        html += `<span onclick="showDepartmentStore(${data})"><img src="/Cura/img/stock1.svg" alt="print" width="20px;"></span>`;
                        //html += `<span onclick="DeletePODetsils(${data})"><img src="/Cura/img/delete.png" alt="print" width="20px;"></span>&nbsp`;
                        return html;

                    }
                    else {

                        var IsPremssion = permissions.filter(x => x.SubModuleName == 'StockAndShare' && x.ModuleName == 'Pharmacy');
                        var IsEdit = IsPremssion == undefined ? false : (IsPremssion[0].Edit ? true : false);
                        var IsView = IsPremssion == undefined ? false : (IsPremssion[0].View ? true : false);
                        var IsDelete = IsPremssion == undefined ? false : (IsPremssion[0].Delete ? true : false);

                        var html = '';
                        if (IsEdit) {
                            html += `<span onclick="GetEditStock(${data})"><img src="/Cura/img/edit.png" alt="print" width="20px;"></span>&nbsp`;
                        }

                        if (IsView) {
                            html += `<span onclick="showDepartmentStore(${data})"><img src="/Cura/img/stock1.svg" alt="print" width="20px;"></span>`;
                        }
                        if (IsDelete) {
                            html += `<span onclick="DeletePODetsils(${data})"><img src="/Cura/img/delete.png" alt="print" width="20px;"></span>&nbsp`;
                        }
                        //html += `<span onclick="GetEdit(${data})"><img src="/Cura/img/edit.png" alt="print" width="20px;"></span>`;
                        return html;
                    }
                }
            }
        ],
        rowCallback: function (row, data) {
            var expiryDate = new Date(data.expiryDate);
            var currentDate = new Date();
            var threeMonthsLater = new Date(currentDate);
            threeMonthsLater.setMonth(currentDate.getMonth() + 3);

            if (expiryDate < threeMonthsLater) {
                $(row).find('td:eq(3)').css('background-color', 'red'); // Apply red background for expired dates
            } else {
                $(row).find('td:eq(3)').css('background-color', 'green').css('color', '#fff'); // Apply green background for non-expired dates
            }
        }
    });
    $('#TransferBulkStock').hide();
    $('#tblPOReport').on('change', '.select-checkbox', function () {

        var anyChecked = $('#tblPOReport .select-checkbox:checked').length > 0;


        if (anyChecked) {
            $('#TransferBulkStock').show();
        } else {
            $('#TransferBulkStock').hide();
        }
    });
}
function getSelectedStockIds() {
    var selectedIds = [];
    $('#tblPOReport .select-checkbox:checked').each(function () {
        var stockId = $(this).closest('tr').find('td:eq(1)').text(); // Assuming stockId is in the second column
        selectedIds.push(stockId);
    });
    return selectedIds.join(',');
}
$('#TransferBulkStock').on('click', function () {
    var selectedStockIds = getSelectedStockIds();
    showDepartmentStore(selectedStockIds);
});


function CreateNew() {
    window.location.href = url_CreateNew;
}

function SaveData() {

    var obj = {};
    var stockItem = [];
    for (var i = 1; i <= cnt; i++) {
        if ($('#ProductInformationId_' + i).val() != undefined) {

            obj = {};
            obj.StockId = $('#StockId_' + i).val();
            obj.PurchaseOrderItemId = $('#PurchaseOrderItemId_' + i).val();
            obj.ProductInformationId = $('#ProductInformationId_' + i).val();
            obj.ProductName = $('#ProductName_' + i).val();
            obj.BatchDes = $('#BatchDes_' + i).val();
            obj.IsMultiBatch = $('#IsMultiBatch_' + i).is(":checked");
            obj.BatchStock = $('#BatchStock_' + i).val();
            obj.ExpiryDate = $('#ExpiryDate_' + i).val();
            obj.SalesPrice = $('#SalesPrice_' + i).val();
            obj.MRP = $('#MRP_' + i).val();
            obj.GST = $('#GST_' + i).val();
            obj.SGST = $('#SGST_' + i).val();
            obj.CGST = $('#CGST_' + i).val();
            obj.SaleUnit = $('#SaleUnit_' + i).val();
            obj.PurchasePrice = $('#PurchasePrice_' + i).val();
            obj.PurchaseUnit = $('#PurchaseUnit_' + i).val();
            obj.StockPositionId = $('#Position_' + i).val();
            obj.DepartmentId=$('#DepartmentId_'+i).val();
            obj.StoreId=$('#Store_'+i).val();
            //if ($('#Position_' + i).val() == 0) {
            //    alert("Please select position.")
            //    return;
            //}
            stockItem.push(obj);
        }
    }

    var model = {
        "DepartmentStockModel": stockItem
    }
   
    $.ajax({
        url: "/DepartmentStock/SaveData",
        data: { model: stockItem },
        type: "POST",
        dataType: "json",
        success: function (result) {
            alert(result);
            window.location.reload();

        },
        error: function (errormessage) {

        }
    });
}

function UpdateData() {
    var StockId = $('#StockId_1').val();
    var batchStock = $('#BatchStock_1').val();
    var WastageQty = $('#WastageQty_1').val();
    var ReasonWastage = $('#ReasonWastage').val();
    var DepartmentStoreId = $('#DepartmentStore1').val();
    var poItemId = $('#PurchaseOrderItemId_1').val();
    batchStock = parseInt(batchStock);
    WastageQty = parseInt(WastageQty);
    if (batchStock < WastageQty) {
        alert("Batch stock is less than wastage quantity. Cannot proceed.");
        return;
    }
    if (ReasonWastage == undefined || ReasonWastage == '') {
        alert("Reason of wastage is required. Cannot proceed.");
        return;
    }

    var requestData = {
        StockId: StockId,
        batchStock: batchStock,
        WastageQty: WastageQty,
        ReasonWastage: ReasonWastage,
        DepartmentStoreId: DepartmentStoreId,
        poItemId: poItemId
    };
    $.ajax({
        url: "/DepartmentStock/UpdateData",
        data: requestData,
        type: "POST",
        dataType: "json",
        success: function (result) {
            alert(result);
            window.location.reload();

        },
        error: function (errormessage) {

        }
    });
}
function SaveDepartmentStoreData() {
    var obj = {};
    var storeItem = [];
    //var departmentId = $('#DepartmentStoreId').val()
    var departmentStoreId = $('#DepartmentStore').val()
    if (departmentStoreId == "" || departmentStoreId == undefined || departmentStoreId == '0') {
        alert("Please Select Store");
        return;
    }
    for (var i = 1; i <= cnt; i++) {
        if ($('#Stock_ProductInformationId_' + i).val() != undefined) {
            obj = {};
            obj.StockId = $('#Stock_StockId_' + i).val();
            obj.PurchaseOrderItemId = $('#Stock_PurchaseOrderItemId_' + i).val();
            obj.ProductInformationId = $('#Stock_ProductInformationId_' + i).val();
            obj.ProductName = $('#Stock_ProductName_' + i).val();
            obj.BatchDes = $('#Stock_BatchDes_' + i).val();
            obj.IsMultiBatch = $('#Stock_IsMultiBatch_' + i).is(":checked");
            obj.BatchStock = $('#Stock_BatchStock_' + i).val();
            obj.ExpiryDate = $('#Stock_ExpiryDate_' + i).val();
            obj.SalesPrice = $('#Stock_SalesPrice_' + i).val();
            obj.MRP = $('#Stock_MRP_' + i).val();
            obj.GST = $('#Stock_GST_' + i).val();
            obj.SGST = $('#Stock_SGST_' + i).val();
            obj.CGST = $('#Stock_CGST_' + i).val();
            obj.SaleUnit = $('#Stock_SaleUnit_' + i).val();
            obj.PurchasePrice = $('#Stock_PurchasePrice_' + i).val();
            obj.PurchaseUnit = $('#Stock_PurchaseUnit_' + i).val();
            obj.TransferQuantity = $('#Stock_TransferQuantity_' + i).val();
            //obj.DepartmentId = departmentId;
            obj.DepartmentStoreId = departmentStoreId;
            obj.StorePositionId = $('#StorePosition_' + i).val();
            storeItem.push(obj);
        }
    }

    var model = {
        "StoreModel": storeItem
    }

    $.ajax({
        url: "/DepartmentStock/SaveDataIntoStoreSaveDepartmentStoreData",
        data: { model: storeItem },
        type: "POST",
        dataType: "json",
        success: function (result) {
            alert(result);
            window.location.reload();

        },
        error: function (errormessage) {

        }
    });
}

function GetPORecOrderItem() {
    debugger
    $.ajax({
        url: "/DepartmentStock/GetOrderItem",
        //data: {            id: $('#PurchaseOrderId').val(),        },
        type: "POST",
        dataType: "json",
        success: function (data) {
            //$('#tablePOItem').DataTable().destroy();
            console.log(data)
            debugger
            $('#tbodyPOItem').append("");
            $('#tbodyPOItem').html("");
            cnt = 0;
            //  for (var j = 0; j < 20; j++) {


            for (var i = 0; i < data.departmentPcurchaseOrderItem.length; i++) {
               
                $('#PurchaseOrderItemId').val(data.departmentPcurchaseOrderItem[i].purchaseOrderItemId);
                $('#ProductInformationId').val(data.departmentPcurchaseOrderItem[i].productInformationId);
                $('#ProductName').val(data.departmentPcurchaseOrderItem[i].productName);
                $('#ProductCode').val(data.departmentPcurchaseOrderItem[i].productCode);
                $('#UnitPrice').val(data.departmentPcurchaseOrderItem[i].unitPrice);
                $('#Quantity').val(data.departmentPcurchaseOrderItem[i].quantity);
                $('#MRP').val(data.departmentPcurchaseOrderItem[i].amount);
                $('#GST').val(data.departmentPcurchaseOrderItem[i].gst);
                $('#SGST').val(data.departmentPcurchaseOrderItem[i].sgst);
                $('#CGST').val(data.departmentPcurchaseOrderItem[i].cgst);
                $('#Expiry').val(data.departmentPcurchaseOrderItem[i].expiryDate);
                $('#BachNo').val(data.departmentPcurchaseOrderItem[i].batchNo);
                $('#VendorPrice').val(data.departmentPcurchaseOrderItem[i].vendorPrice);
                $('#DepartmentName').val(data.departmentPcurchaseOrderItem[i].departmentName);
                $('#DepartmentId').val(data.departmentPcurchaseOrderItem[i].departmentId);

                debugger
                AddStockTable();
                var html = '<option value="0">Select</option>';
                for (var j = 0; j < data.departmentStore.length; j++) {
                    html += '<option value=' + data.departmentStore[j].departmentStoreId + '>' + data.departmentStore[j].departmentStoreName + '</option>'
                }
                $('#Store_' + (i + 1)).html(html);
                $('#Store_' + (i + 1)).se

                var html = '<option value="0">Select</option>';
                for (var j = 0; j < data.tb_ProductBillDataList.length; j++) {
                    html += '<option value=' + data.tb_ProductBillDataList[j].productListId + '>' + data.tb_ProductBillDataList[j].productListName + '</option>'
                }
                $('#Position_' + (i + 1)).html(html);
                $('#Position_' + (i + 1)).se
            }
            // }
            //alert("")
            //

            //$('#tbodyPOItem').DataTable({});
            //$('#tablePOItem').DataTable({});
        },
        error: function (errormessage) {

        }
    });
}

function showDepartmentStore(id) {
    clear();
    $('#departmentStoreModal').modal('show');

    $.ajax({
        url: "/DepartmentStock/GetOrderItemById",
        data: { id: id },
        type: "POST",
        dataType: "json",
        success: function (data) {

            $('#tblPOReportById').append("");
            $('#tblPOReportById').html("");
            cnt = 0;

            for (var i = 0; i < data.purchaseOrderItem.length; i++) {
                $('#PurchaseOrderItemId').val(data.purchaseOrderItem[i].purchaseOrderItemId);
                $('#ProductInformationId').val(data.purchaseOrderItem[i].productInformationId);
                $('#ProductName').val(data.purchaseOrderItem[i].productName);
                $('#ProductCode').val(data.purchaseOrderItem[i].productCode);
                $('#UnitPrice').val(data.purchaseOrderItem[i].unitPrice);
                $('#Quantity').val(data.purchaseOrderItem[i].quantity);
                $('#MRP').val(data.purchaseOrderItem[i].amount);
                $('#GST').val(data.purchaseOrderItem[i].gst);
                $('#SGST').val(data.purchaseOrderItem[i].sgst);
                $('#CGST').val(data.purchaseOrderItem[i].cgst);

                cnt++;
                var htm = "";
                htm += '<tr id="Stock_ItemRow_' + cnt + '">';
                htm += '<td  class="form-control" style="padding:2px;" id="Stock_SerialNo_' + cnt + '">' + cnt + '</td>';
                htm += '<td style="display:none"  ><input type="text" id="Stock_StockId_' + cnt + '"  value=' + data.purchaseOrderItem[i].stockId + ' /></td>';
                htm += '<td style="display:none"  ><input type="text" id="Stock_PurchaseOrderItemId_' + cnt + '"  value=' + $('#PurchaseOrderItemId').val() + ' /></td>';
                htm += '<td style="display:none"  ><input type="text" id="Stock_ProductInformationId_' + cnt + '"  value=' + $('#ProductInformationId').val() + ' /></td>';

                htm += '<td style="display:none"  ><input type="text" id="Stock_ActualQuantityId_' + cnt + '"  value=' + data.purchaseOrderItem[i].quantity + ' /></td>';

                htm += '<td style="padding:2px;"><input  class="form-control"   type="text" readonly id="Stock_ProductName_' + cnt + '"  value=' + $('#ProductName').val() + ' /></td>';
                htm += '<td style="padding:2px;"><input  class="form-control"  type="text" readonly id="Stock_BatchDes_' + cnt + '"/></td>';
                htm += '<td style="padding:2px;"><input  class="form-control"  type="number" min="0" readonly id="Stock_Quantity_' + cnt + '"  value=' + data.purchaseOrderItem[i].quantity + ' /></td>';
                htm += '<td style="padding:2px;"><input  class="form-control"  type="date" readonly id="Stock_ExpiryDate_' + cnt + '"  /></td>';
                htm += '<td style="padding:2px;"><input  class="form-control"  type="number" readonly id="Stock_UnitPrice_' + cnt + '"  value=' + data.purchaseOrderItem[i].unitPrice + ' /></td>';
                htm += '<td style="padding:2px;"><input  class="form-control"  type="number" readonly id="Stock_MRP_' + cnt + '"  value=' + data.purchaseOrderItem[i].mrp + ' /></td>';
                htm += '<td style="padding:2px;"><input  class="form-control"  type="number" readonly id="Stock_GST_' + cnt + '"  value=' + $('#GST').val() + ' /></td>';
                htm += '<td style="padding:2px;"><input  class="form-control"  type="number" readonly id="Stock_SGST_' + cnt + '"  value=' + $('#SGST').val() + ' /></td>';
                htm += '<td style="padding:2px;"><input  class="form-control"  type="number" readonly id="Stock_CGST_' + cnt + '"  value=' + $('#CGST').val() + ' /></td>';
                htm += '<td style="padding:2px;"><input  class="form-control"  type="number" readonly id="Stock_SaleUnit_' + cnt + '"  value=' + data.purchaseOrderItem[i].saleUnit + ' /></td>';
                htm += '<td ><input class="form-control" style="padding:2px;" type="number" min="0" max="' + data.purchaseOrderItem[i].quantity + '" id="Stock_TransferQuantity_' + cnt + '"  value="0" onchange="updateQuntity(' + cnt + ')" /></td>';

                htm += '<td  style="display:none" ><select class="form-control" style="padding:2px;" id="StorePosition_' + cnt + '"></select></td>';

                htm += '<td style="display:none"><input  style="width:85%" type="number" id="Stock_PurchasePrice_' + cnt + '"  value=' + data.purchaseOrderItem[i].unitPrice + ' /></td>';
                htm += '<td style="display:none"><input  style="width:85%" type="number" id="Stock_PurchaseUnit_' + cnt + '"  value=' + $('#Stock_Quantity').val() + ' /></td>';

                htm += '</td>';
                htm += '</tr>';
                $('#tblPOReportById').append(htm);

                $('#Stock_BatchDes_' + cnt).val(data.purchaseOrderItem[i].batchDes).change();

                var d = data.purchaseOrderItem[i].expiryDate;
                var datetemp = d.split('T')[0];
                $('#Stock_ExpiryDate_' + cnt).val(datetemp);

                var htm = ''

                for (var j = 0; j < data.tb_ProductBillDataList.length; j++) {

                    htm += '<option value=' + data.tb_ProductBillDataList[j].productListId + '>' + data.tb_ProductBillDataList[j].productListName + '</option>'
                }
                $('#StorePosition_' + cnt).append(htm);
            }
        },
        error: function (errormessage) {

        }
    });

}
function updateQuntity(cnt) {

    var qty = $('#Stock_Quantity_' + cnt).val();
    if (parseFloat($('#Stock_TransferQuantity_' + cnt).val()) > parseFloat($('#Stock_Quantity_' + cnt).val())) {
        alert("Transfer quantity should be less then or equal to Quantity.");
        $('#Stock_TransferQuantity_' + cnt).val('');
        $('#Stock_Quantity_' + cnt).val(qty);
        return;
    }
    if ($('#Stock_TransferQuantity_' + cnt).val() > 0) {
        $('#Stock_Quantity_' + cnt).val($('#Stock_ActualQuantityId_' + cnt).val() - $('#Stock_TransferQuantity_' + cnt).val());
    }
    if (($('#Stock_TransferQuantity_' + cnt).val() == 0) || ($('#Stock_TransferQuantity_' + cnt).val() == '') || ($('#Stock_TransferQuantity_' + cnt).val() == 'undefined')) {
        $('#Stock_Quantity_' + cnt).val($('#Stock_ActualQuantityId_' + cnt).val());
    }
}
$("#DepartmentStore1").on("select2:select", function (e) {
    GetEditStock(gblEditID);
});


function GetEditStock(id) {
    gblEditID = id;
    //$('#exampleModal').show();
    //$('#exampleModal').dialog('open');
    $('#exampleModal').modal('show');

    //$('#DepartmentStore1').val('0').trigger('change');
    var storeId = $('#DepartmentStore1').val();
    $.ajax({
        url: "/DepartmentStock/GetEditStock",
        data: { id: id, storeId: storeId },
        type: "POST",
        dataType: "json",
        success: function (data) {
            //$('#tablePOItem').DataTable().destroy();

            $('#tbodyPOItem').append("");
            $('#tbodyPOItem').html("");
            cnt = 0;


            for (var i = 0; i < data.length; i++) {
                $('#PurchaseOrderItemId').val(data[i].purchaseOrderItemId);
                $('#ProductInformationId').val(data[i].productInformationId);
                $('#ProductName').val(data[i].productName);
                $('#ProductCode').val(data[i].productCode);
                $('#UnitPrice').val(data[i].unitPrice);
                $('#Quantity').val(data[i].quantity);
                $('#GST').val(data[i].gst);
                $('#SGST').val(data[i].sgst);
                $('#CGST').val(data[i].cgst);

                cnt++;
                var htm = "";
                htm += '<tr id="ItemRow_' + cnt + '">';
                htm += '<td id="SerialNo_' + cnt + '">' + cnt + '</td>';
                htm += '<td style="display:none"  ><input type="text" id="StockId_' + cnt + '"  value=' + data[i].stockId + ' /></td>';
                htm += '<td style="display:none"  ><input type="text" id="PurchaseOrderItemId_' + cnt + '"  value=' + $('#PurchaseOrderItemId').val() + ' /></td>';
                htm += '<td style="display:none"  ><input type="text" id="ProductInformationId_' + cnt + '"  value=' + $('#ProductInformationId').val() + ' /></td>';
                htm += '<td ><input class="form-control" readonly disabled style="width:85%" type="text" id="ProductName_' + cnt + '"  value=' + $('#ProductName').val() + ' /></td>';
                htm += '<td ><input class="form-control" readonly disabled  style="width:85%" type="text" id="BatchDes_' + cnt + '"  value=' + data[i].batchDes + ' /></td>';
                //htm += '<td ><input  style="width:85%" type="checkbox" id="IsMultiBatch_' + cnt + '"  value="" /></td>';
                //htm += '<td ><input  style="width:85%" type="number" id="Quantity_' + cnt + '"  value=' + $('#Quantity').val() + ' /></td>';
                htm += '<td ><input class="form-control" readonly disabled  style="width:85%" type="number" id="BatchStock_' + cnt + '"  value=' + data[i].quantity + ' /></td>';
                htm += '<td ><input class="form-control" readonly disabled  style="width:85%" type="date" id="ExpiryDate_' + cnt + '" /></td>';
                //htm += '<td ><input  style="width:85%" type="number" id="SalesPrice_' + cnt + '"  value="" /></td>';
                htm += '<td ><input class="form-control" readonly disabled  style="width:85%" type="number" id="MRP_' + cnt + '"  value=' + data[i].mrp + ' /></td>';
                htm += '<td ><input class="form-control" readonly disabled  style="width:85%" onchange="updatevalue(' + cnt + ')" type="number" id="GST_' + cnt + '"  value=' + $('#GST').val() + ' /></td>';
                htm += '<td ><input class="form-control" readonly disabled  style="width:85%" onchange="updatevalue(' + cnt + ')" type="number" id="SGST_' + cnt + '"  value=' + $('#SGST').val() + ' /></td>';
                htm += '<td ><input class="form-control"  readonly disabled style="width:85%" onchange="updatevalue(' + cnt + ')" type="number" id="CGST_' + cnt + '"  value=' + $('#CGST').val() + ' /></td>';
                htm += '<td ><input class="form-control" readonly disabled  style="width:85%" type="number" id="SaleUnit_' + cnt + '"  value=' + data[i].saleUnit + ' /></td>';
                htm += '<td ><input class="form-control" style="width:85%" type="number" id="WastageQty_' + cnt + '"  value=' + data[i].wastageQty + ' /></td>';
                htm += '</tr>';
                $('#tbodyPOItem').append(htm);

                $('#ReasonWastage').val(data[i].reasonOfWastage);

                var b = data[i].expiryDate;
                if (b != undefined && b != "") {
                    var day = b.split('T')[0]
                    $('#ExpiryDate_' + cnt).val(day);
                }
            }

        },
        error: function (errormessage) {

        }
    });
}
function updatevalue(r) {

    var gst = $('#GST_' + r).val() != null ? $('#GST_' + r).val() : 0;
    var cgst = $('#CGST_' + r).val() != null ? $('#CGST_' + r).val() : 0;
    var sgst = $('#SGST_' + r).val() != null ? $('#SGST_' + r).val() : 0;

    var sp = $('#MRP_' + r).val();

    var g = parseFloat(sp) * gst / 100;
    var g1 = parseFloat(sp) * cgst / 100;
    var g2 = parseFloat(sp) * sgst / 100;

    var reslut = parseFloat(g) + parseFloat(g1) + parseFloat(g2);
    var abv = parseFloat(sp) - parseFloat(reslut);
    $('#SaleUnit_' + r).val(abv);
}

function DeletePODetsils(id) {
    if (confirm("Are you sure want to delete!") == true) {

        $.ajax({
            url: "/DepartmentStock/Delete",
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



$(function () {

    $("#PONo").autocomplete({
        source: function (request, response) {
            //
            $.ajax({
                url: '/DepartmentStock/AutoCompletePONo/',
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
            $("#PONo").val(i.item.label);
            $("#PurchaseOrderId").val(i.item.val);
            $("#SupplierCode").val(i.item.supplierCode);
            $("#SupplierName").val(i.item.supplierName);
            $("#PODate").val(i.item.poDate);
            $("#DeliveryDate").val(i.item.deliveryDate);
            //$("#DeliveryDate").val("2023-01-22");
            $("#Description").val(i.item.description);
            GetPORecOrderItem();
        },
        minLength: 1
    });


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


        },
        minLength: 1
    });
});

GetPORecOrderItem();



function newfunction() {
    $(".tablebody").append("<tr onclick='historyfunction()'><td>Sasi Kumar</td><td>Suresh       Kumar</td><td>21/06/2019 10:59:02</td></tr>");
    $(".tablebody").append("<tr onclick='historyfunction()'><td>omar omar</td><td>Suresh       Kumar</td><td>21/06/2019 10:59:02</td></tr>");
    $(".tablebody").append("<tr onclick='historyfunction()'><td>Sasi Kumar</td><td>Suresh       Kumar</td><td>21/06/2019 10:59:02</td></tr>");
    $(".tablebody").append("<tr onclick='historyfunction()'><td>omar omar</td><td>Suresh       Kumar</td><td>21/06/2019 10:59:02</td></tr>");
    $(".tablebody").append("<tr onclick='historyfunction()'><td>Sasi Kumar</td><td>Suresh       Kumar</td><td>21/06/2019 10:59:02</td></tr>");
    $(".tablebody").append("<tr onclick='historyfunction()'><td>omar omar</td><td>Suresh       Kumar</td><td>21/06/2019 10:59:02</td></tr>");
    //$(".tablebody").append("<tr onclick='historyfunction()'><td>Sasi Kumar</td><td>Suresh       Kumar</td><td>21/06/2019 10:59:02</td></tr>");
    //$(".tablebody").append("<tr onclick='historyfunction()'><td>omar omar</td><td>Suresh       Kumar</td><td>21/06/2019 10:59:02</td></tr>");
    //$(".tablebody").append("<tr onclick='historyfunction()'><td>Sasi Kumar</td><td>Suresh       Kumar</td><td>21/06/2019 10:59:02</td></tr>");
    //$(".tablebody").append("<tr onclick='historyfunction()'><td>omar omar</td><td>Suresh       Kumar</td><td>21/06/2019 10:59:02</td></tr>");
    //$(".tablebody").append("<tr onclick='historyfunction()'><td>Sasi Kumar</td><td>Suresh       Kumar</td><td>21/06/2019 10:59:02</td></tr>");
    //$(".tablebody").append("<tr onclick='historyfunction()'><td>omar omar</td><td>Suresh       Kumar</td><td>21/06/2019 10:59:02</td></tr>"); $(".tablebody").append("<tr onclick='historyfunction()'><td>Sasi Kumar</td><td>Suresh       Kumar</td><td>21/06/2019 10:59:02</td></tr>");
    //$(".tablebody").append("<tr onclick='historyfunction()'><td>omar omar</td><td>Suresh       Kumar</td><td>21/06/2019 10:59:02</td></tr>");
    //$(".tablebody").append("<tr onclick='historyfunction()'><td>Sasi Kumar</td><td>Suresh       Kumar</td><td>21/06/2019 10:59:02</td></tr>");
    //$(".tablebody").append("<tr onclick='historyfunction()'><td>omar omar</td><td>Suresh       Kumar</td><td>21/06/2019 10:59:02</td></tr>");
    //$(".tablebody").append("<tr onclick='historyfunction()'><td>Sasi Kumar</td><td>Suresh       Kumar</td><td>21/06/2019 10:59:02</td></tr>");
    //$(".tablebody").append("<tr onclick='historyfunction()'><td>omar omar</td><td>Suresh       Kumar</td><td>21/06/2019 10:59:02</td></tr>");
}

//$(document).ready(function () {

//    //GetPORecOrderItem();
//    //for (var i = 0; i < 20; i++) {
//    //    AddStockTable();

//    //}
//    //$('#tablePOItem').DataTable();
//    ////$('#tablePOItem').DataTable({
//    ////});

//    for (var f = 0; f < 3; f++) {
//        newfunction();

//    }
//    //
//    try {
//        $('#newexample1').DataTable();

//    } catch (e) {
//        
//    }
//});




var show = document.getElementById('show');
var showModal = document.getElementById('showModal');
var dialog = document.getElementById('dialog');
var message = document.getElementById('message');
var name = document.getElementById('name');
var yes = document.getElementById('ok');
var no = document.getElementById('cancel');

function clear() {

    $("#DepartmentStore").val(0).change();
    $("#DepartmentStoreId").val(0).change();
    loaddepartmentstore();
}
loaddepartmentstore();
function loaddepartmentstore() {
    var departmentid = $("#departmentstoreid option:selected").val();
    $.ajax({
        url: '/DepartmentStock/getdepartmentstore',
        data: {
            departmentstoreid: departmentid
        },
        type: "get",
        datatype: "json",
        success: function (data) {

            $("#DepartmentStore").html('');
            $("#DepartmentStore1").html('');
            var htm = '<option value="0">-- select -- </option>';
            $.each(data, function (index, elem) {
                htm += '<option value="' + elem.storeId + '">' + elem.storeDataName + '</option>';
                //$("#departmentstore").append($("<option></option>").val(elem.storeid).text(elem.storedataname));
            });
            $("#DepartmentStore").append(htm);
            $("#DepartmentStore1").append('<option value="0">Store</option>' + htm.replace('<option value="0">-- select -- </option>', ''));
            $("#DepartmentStore").select2();
            $("#DepartmentStore1").select2();
        },
        error: function (errormessage) {

        }
    });
};