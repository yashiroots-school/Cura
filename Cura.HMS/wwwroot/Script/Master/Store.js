var cnt = 0;
function AddStockTable() {

    cnt++;
    var htm = "";
    htm += '<tr id="ItemRow_' + cnt + '">';
    htm += '<td id="SerialNo_' + cnt + '">' + cnt + '</td>';

    htm += '<td style="display:none"  ><input type="text" id="PurchaseOrderItemId_' + cnt + '"  value=' + $('#PurchaseOrderItemId').val() + ' /></td>';
    htm += '<td style="display:none"  ><input type="text" id="ProductInformationId_' + cnt + '"  value=' + $('#ProductInformationId').val() + ' /></td>';
    htm += '<td ><input style="width:85%" type="text" id="ProductName_' + cnt + '"  value=' + $('#ProductName').val() + ' /></td>';
    htm += '<td ><input  style="width:85%" type="text" id="BatchDes_' + cnt + '"  value="" /></td>';
    //htm += '<td ><input  style="width:85%" type="checkbox" id="IsMultiBatch_' + cnt + '"  value="" /></td>';
    htm += '<td ><input  style="width:85%" type="number" id="BatchStock_' + cnt + '"  value="" /></td>';
    htm += '<td ><input  style="width:85%" type="date" id="ExpiryDate_' + cnt + '"  value="" /></td>';
    //htm += '<td ><input  style="width:85%" type="number" id="SalesPrice_' + cnt + '"  value="" /></td>';
    htm += '<td ><input  style="width:85%" type="number" id="MRP_' + cnt + '"  value="" /></td>';
    htm += '<td ><input  style="width:85%" type="number" id="GST_' + cnt + '"  value=' + $('#GST').val() + ' /></td>';
    htm += '<td ><input  style="width:85%" type="number" id="SGST_' + cnt + '"  value=' + $('#SGST').val() + ' /></td>';
    htm += '<td ><input  style="width:85%" type="number" id="CGST_' + cnt + '"  value=' + $('#CGST').val() + ' /></td>';
    htm += '<td ><input  style="width:85%" type="number" id="SaleUnit_' + cnt + '"  value="" /></td>';
    htm += '<td style="display:none"><input  style="width:85%" type="number" id="PurchasePrice_' + cnt + '"  value=' + $('#UnitPrice').val() + ' /></td>';
    htm += '<td style="display:none"><input  style="width:85%" type="number" id="PurchaseUnit_' + cnt + '"  value=' + $('#Quantity').val() + ' /></td>';
    htm += '<td class="col-md-2">';


    //htm += '<span id="spnEdit_' + cnt + '" class="edit-icon"><a href="#"><img src="/Cura/img/edit.png" onclick="ItemTableEdit(' + cnt + ');" alt="Edit" height="15px;" width="15px"></a></span>';
    //htm += '<span id="spnDelete_' + cnt + '" class="delete-icon"><a href="#"><img src="/Cura/img/delete.png" onclick="ItemTableDelete(' + cnt + ');" alt="Delete" height="15px;" width="15px"></a></span>';
    //htm += '<span id="spnUpdate_' + cnt + '" class="delete-icon" style="display:none;><a href="#"><img src="/Cura/img/tick.png" onclick="UpdateItemTable(' + cnt + ');" alt="Delete" height="15px;" width="15px"></a></span>';
    //htm += '<span id="spnCancel_' + cnt + '" class="delete-icon" style="display:none;><a href="#"><img src="/Cura/img/cancel.png" onclick="CancelItemTable(' + cnt + ');" alt="Delete" height="15px;" width="15px"></a></span>';

    htm += '</td>';
    htm += '</tr>';
    $('#tbodyPOItem').append(htm);
    //$('.tablebody').append(htm);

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






function LoadData() {


    $("#tblPOReport").DataTable({
        //preDrawCallback: function () {
        //    let el = $('div.dataTables_filter label');
        //    if (!el.parent('form').length) {
        //        el.wrapAll('<form action="javascript:void(0);"></form>').parent()
        //            .attr('autocomplete', false)
        //            .attr('autofill', false);
        //    }
        //},
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        retrieve: true,
        searching: { regex: true },
        ajax: {
            url: url_StockLoadTable,//"/Stock/LoadTable",
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },
        columns: [

            { data: "stockId" },
            { data: "productName" },
            { data: "batchDes" },
            { data: "batchStock" },
            { data: "expiryDate" },
            { data: "mrp" },
            { data: "gst" },
            { data: "sgst" },
            { data: "cgst" },
            { data: "saleUnit" },
            //{ data: "purchasePrice" },
            //{ data: "purchaseUnit" },
            {
                data: "stockId",
                render: function (data, type, row) {

                    if (isAdmin == "true") {
                        var html = '';
                        html += `<a href="/Stock/Edit/${data}"><img src="/Cura/img/edit.png" alt="print" width="20px;"></a>`;
                        html += `<span onclick="DeletePODetsils(${data})"><img src="/Cura/img/delete.png" alt="print" width="20px;"></span>`;
                        //html += `<a href="/Stock/Edit/${data}"><img src="/Cura/img/print.png" alt="print" width="20px;"></a>`;
                        html += `<span class="print-icon"><a href="/Stock/PrintLabReport/${data}" target="_blank"><img src="/Cura/img/print.svg" alt="View Image" height="15px;"></a></span>`;
                        return html;
                    }
                    else {
                        var html = '';
                        html += `<span onclick="GetEdit(${data})"><img src="/Cura/img/edit.png" alt="print" width="20px;"></span>`;
                        //html += `<a href="/TaxDetails/View/${data}"><img src="/Cura/img/view.png" alt="print" width="20px;"></a>`;
                        //html += `<span onclick="DeleteStaffDetsils(${data})"><img src="/Cura/img/delete.png" alt="print" width="20px;"></span>`;
                        return html;
                    }
                }
            }
        ]
    });
}


function CreateNew() {
    window.location.href = url_CreateNew;
}

function SaveData() {

    var obj = {};
    var storeItem = [];
    for (var i = 1; i <= cnt; i++) {
        if ($('#ProductInformationId_' + i).val() != undefined) {
            obj = {};
            obj.StoreNo = $('#StoreNo').val();
            obj.StoreName = $('#StoreName').val();
            obj.StoreType = $('#StoreType').val();
            obj.PurchaseOrderItemId = $('#PurchaseOrderItemId_' + i).val();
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
            storeItem.push(obj);
        }
    }

    var model = {
        "StoreModel": storeItem
    }

    $.ajax({
        url: "/Store/SaveData",
        data: { model: storeItem },
        type: "POST",
        dataType: "json",
        success: function (result) {
            alert(result);
            window.location.href = url_ManageStore;

        },
        error: function (errormessage) {

        }
    });
}
function GetPORecOrderItem() {

    $.ajax({
        url: "/Stock/GetOrderItem",
        //data: {            id: $('#PurchaseOrderId').val(),        },
        type: "POST",
        dataType: "json",
        success: function (data) {
            //$('#tablePOItem').DataTable().destroy();

            $('#tbodyPOItem').append("");
            $('#tbodyPOItem').html("");
            cnt = 0;
            //  for (var j = 0; j < 20; j++) {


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

                AddStockTable();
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

function DeletePODetsils(id) {
    if (confirm("Are you sure want to delete!") == true) {

        $.ajax({
            url: "/Stock/Delete",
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
                url: '/Stock/AutoCompletePONo/',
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





$(function () {

    $("#ProductName").autocomplete({
        source: function (request, response) {
            //
            $.ajax({
                url: '/Store/GetStockItem/',
                 data: { prefix: request.term },
                dataType: "json",
                type: "POST",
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
        },
        minLength: 1
    });
    
});

GetPORecOrderItem();
