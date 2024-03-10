var cnt = 0; 
function AddPOTable() {
    
    cnt++;
    var htm = "";
    htm += '<tr id="ItemRow_' + cnt + '">';
    htm += '<td id="SerialNo_' + cnt + '">' + cnt + '</td>';

    htm += '<td style="display:none"  ><input type="text" id="PurchaseOrderItemId_' + cnt + '"  value=' + $('#PurchaseOrderItemId').val() + ' /></td>';
    htm += '<td style="display:none"  ><input type="text" id="ProductInformationId_' + cnt + '"  value=' + $('#ProductInformationId').val() + ' /></td>';
    htm += '<td   id="tdProductNameT_' + cnt + '"><input style="width:85%" type="text" id="ProductName_' + cnt + '"  value=' + $('#ProductName').val() + ' /></td>';
    htm += '<td  id="tdQuantityT_' + cnt + '"><input  style="width:85%" type="number" id="Quantity_' + cnt + '"  value=' + $('#Quantity').val() + ' /></td>';
    htm += '<td  id="Free' + cnt + '"><input style="width:85%" type="number" id="FreeQuantity_' + cnt + '"  value=' + $('#FreeQuantity').val() + ' /></td>';
    htm += '<td  id="tdUnitPriceT_' + cnt + '"><input style="width:85%" type="number" id="UnitPrice_' + cnt + '"  value=' + $('#UnitPrice').val() + '  onblur="CalculateQtyWithPrice(' + cnt + ');"  /></td>';
    htm += '<td  id="tdGSTT_' + cnt + '"><input style="width:85%" type="number" id="GST_' + cnt + '"  value=' + $('#GST').val() + '  onblur="CalculateQtyWithPrice(' + cnt + ');" /></td>';
    htm += '<td  id="tdSGSTT_' + cnt + '"><input style="width:85%" type="number" id="SGST_' + cnt + '"  value=' + $('#SGST').val() + '  onblur="CalculateQtyWithPrice(' + cnt + ');" /></td>';
    htm += '<td  id="tdCGSTT_' + cnt + '"><input style="width:85%" type="number" id="CGST_' + cnt + '"  value=' + $('#CGST').val() + '  onblur="CalculateQtyWithPrice(' + cnt + ');" /></td>';
    htm += '<td  id="tdDiscountAmountT_' + cnt + '"><input style="width:85%" type="number" id="DiscountAmount_' + cnt + '"  value=' + $('#DiscountAmount').val() + '  onblur="CalculateQtyWithPrice(' + cnt + ');"  /></td>';
    htm += '<td  id="tdDiscountAmountAmountT_' + cnt + '"><input style="width:85%" type="number" id="Amount_' + cnt + '"  value=' + $('#Amount').val() + ' /></td>';
    htm += '<td class="col-md-2">';

    //htm += '<span id="spnEdit_' + cnt + '" class="edit-icon"><a href="#"><img src="/Cura/img/edit.png" onclick="ItemTableEdit(' + cnt + ');" alt="Edit" height="15px;" width="15px"></a></span>';
    htm += '<span id="spnDelete_' + cnt + '" class="delete-icon"><a href="#"><img src="/Cura/img/delete.png" onclick="ItemTableDelete(' + cnt + ');" alt="Delete" height="15px;" width="15px"></a></span>';
    //htm += '<span id="spnUpdate_' + cnt + '" class="delete-icon" style="display:none;><a href="#"><img src="/Cura/img/tick.png" onclick="UpdateItemTable(' + cnt + ');" alt="Delete" height="15px;" width="15px"></a></span>';
    //htm += '<span id="spnCancel_' + cnt + '" class="delete-icon" style="display:none;><a href="#"><img src="/Cura/img/cancel.png" onclick="CancelItemTable(' + cnt + ');" alt="Delete" height="15px;" width="15px"></a></span>';

    htm += '</td>';
    htm += '</tr>';
    $('#tbodyPOItem').append(htm);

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
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        retrieve: true,
        searching: { regex: true },
        ajax: {
            url: url_POReceivedLoadTable,//"/POReceived/LoadTable",
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },
        columns: [

            { data: "purchaseOrderId" },
            { data: "supplierName" },
            { data: "poNo" },
            { data: "billNo" },
            { data: "poDate" },
            
            { data: "deliveryDate" },
            {
                data: "purchaseOrderId",
                render: function (data, type, row) {

                    if (isAdmin == "true") {
                        var html = '';
                        html += `<a href="/POReceived/Edit/${data}"><img src="/Cura/img/edit.png" alt="print" width="20px;"></a>`;
                        html += `<span onclick="DeletePODetsils(${data})"><img src="/Cura/img/delete.png" alt="print" width="20px;"></span>`;
                        //html += `<a href="/POReceived/Edit/${data}"><img src="/Cura/img/print.png" alt="print" width="20px;"></a>`;
                        html += `<span class="print-icon"><a href="/POReceived/PrintLabReport/${data}" target="_blank"><img src="/Cura/img/print.svg" alt="View Image" height="15px;"></a></span>`;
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

    if ($('#PONo').val() == "") {
        alert("please enter purchase order no");
        return;
    }
    else if ($('#SupplierName').val() == "") {
        alert("please select Supplier Name");
        return;
    }
    else if ($('#BillNo').val() == "") {
        alert("please enter bill no");
        return;
    }
   
    var obj = {};
    var purchaseOrderItem = [];
    for (var i = 1; i <= cnt; i++) {
        if ($('#ProductInformationId_' + i).val() != undefined) {
            obj = {};
            obj.PurchaseOrderItemId = $('#PurchaseOrderItemId_' + i).val();
            obj.ProductInformationId = $('#ProductInformationId_' + i).val();
            obj.ItemCode = $('#ProductCode_' + i).val();
            obj.ProductCode = $('#ProductCode_' + i).val();
            obj.Quantity = $('#Quantity_' + i).val();
            if ($('#Quantity_' + i).val() == "" || $('#Quantity_' + i).val() == undefined) {
                alert("Please enter qantity");
                return;
            }
            obj.FreeQuantity = $('#FreeQuantity_' + i).val();
            obj.UnitPrice = $('#UnitPrice_' + i).val();
            obj.GST = $('#GST_' + i).val();
            obj.SGST = $('#SGST_' + i).val();
            obj.CGST = $('#CGST_' + i).val();
            obj.DiscountAmount = $('#DiscountAmount_' + i).val();
            obj.Amount = $('#Amount_' + i).val();
            obj.MRP = $('#MRP_' + i).val();
            obj.BatchNo = $('#Batch_' + i).val();
            obj.ExpiryDate = $('#Exp_' + i).val();

            if (obj.Amount.length > 0 && obj.MRP.length > 0 && obj.BatchNo.length > 0 && obj.ExpiryDate.length > 0)
                purchaseOrderItem.push(obj);
            else if (obj.Amount == 0 && obj.MRP == 0 && obj.BatchNo.length == 0 && obj.ExpiryDate.length == 0)
            {
                
            }
            else {
                if ($('#Amount_' + i).val() == "" || $('#Amount_' + i).val() == undefined || $('#Amount_' + i).val() == 0) {
                    alert("Please enter price");
                    return;
                }
                if ($('#MRP_' + i).val() == "" || $('#MRP_' + i).val() == undefined || $('#MRP_' + i).val() == 0) {
                    alert("Please enter mrp");
                    return;
                }

                if ($('#Batch_' + i).val() == "" || $('#Batch_' + i).val() == undefined) {
                    alert("Please enter batch no");
                    return;
                }
                if ($('#Exp_' + i).val() == "" || $(' #Exp_' + i).val() == undefined) {
                    alert("Please select expiry date");
                    return;
                }


            }
        }
    }

    var model = {
        "PurchaseOrderId": $('#PurchaseOrderId').val(),
        //"PurchaseOrderItemId": $('#PurchaseOrderItemId').val(),
        "PONo": $('#PONo').val(),
        "PODate": $('#PODate').val(),
        "DeliveryDate": $('#DeliveryDate').val(),
        "SupplyInformationId": $('#SupplyInformationId').val(),
        "BillNo": $('#BillNo').val(),
        "SupplierName": $('#SupplierName').val(),
        "Description": $('#Description').val(),
        "TotalAmount": $('#TotalAmount').val(),
        "DiscountAmount": $('#DiscountAmount').val(),
        "GrandTotal": $('#GrandTotal').val(),
        "PurchaseOrderItem": purchaseOrderItem
    }

    $.ajax({
        url: "/POReceived/SaveData",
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
function GetPORecOrderItem() {
    
    $.ajax({
        url: "/POReceived/GetOrderItem",
        data: {
            id: $('#PurchaseOrderId').val(),
        },
        type: "POST",
        dataType: "json",
        success: function (data) {
            $('#tbodyPOItem').append("");
            $('#tbodyPOItem').html("");
            cnt = 0;

            for (var i = 0; i < data.length; i++) {
                $('#PurchaseOrderItemId').val(data[i].purchaseOrderItemId);
                $('#ProductInformationId').val(data[i].productInformationId);
                $('#ProductName').val(data[i].productName);
                $('#ProductCode').val(data[i].productCode);
                $('#FreeQuantity').val(data[i].freeQuantity);
                $('#Quantity').val(data[i].quantity);
                $('#UnitPrice').val(data[i].unitPrice);
                $('#Amount').val(data[i].amount);
                $('#DiscountAmount').val(data[i].discountAmount);
                $('#GST').val(data[i].gst);
                $('#SGST').val(data[i].sgst);
                $('#CGST').val(data[i].cgst);
                $('#MRP').val(data[i].mrp);
                $('#Exp').val(data[i].expiryDate);
                $('#Batch').val(data[i].batchNo);
                var aa= data[i].batchNo?? '';
                cnt++;
                var htm = "";
                htm += '<tr id="ItemRow_' + cnt + '">';
                htm += '<td id="SerialNo_' + cnt + '">' + cnt + '</td>';

                htm += '<td style="display:none"  ><input type="text" id="PurchaseOrderItemId_' + cnt + '"  value=' + data[i].purchaseOrderItemId + ' /></td>';
                htm += '<td style="display:none"  ><input type="text" id="ProductInformationId_' + cnt + '"  value=' + data[i].productInformationId + ' /></td>';

                htm += '<td  style="width:20%" id="tdProductNameT_' + cnt + '"><input  class="form-control"  type="text" id="ProductName_' + cnt + '"  value=' + data[i].productName + ' /></td>';

                htm += '<td   id="tdProducTypeT_' + cnt + '"><input class="form-control" type="text" id="Batch_' + cnt + '" value="' + aa + '" /></td>';
                htm += '<td   id="tdManuT_' + cnt + '"><input  class="form-control" type="date" id="Exp_' + cnt + '"  value=' + data[i].expiryDate + ' /></td>';
             

                htm += '<td  id="tdQuantityT_' + cnt + '"><input   class="form-control" type="number" id="Quantity_' + cnt + '"  value=' + data[i].quantity + ' /></td>';
                htm += '<td  id="Free' + cnt + '"><input  class="form-control" type="number" id="FreeQuantity_' + cnt + '"  value=' + data[i].freeQuantity + ' /></td>';
               

                htm += '<td   id="tdExpT_' + cnt + '"><input class="form-control" type="number" id="MRP_' + cnt + '"  value=' + data[i].mrp + ' /></td>';

                htm += '<td  id="tdUnitPriceT_' + cnt + '"><input class="form-control" type="number" id="UnitPrice_' + cnt + '"  value=' + data[i].unitPrice + '  onblur="CalculateQtyWithPrice(' + cnt + ');"  /></td>';
                htm += '<td  id="tdGSTT_' + cnt + '"><input  class="form-control" type="number" id="GST_' + cnt + '"  value=' + data[i].gst + '  onblur="CalculateQtyWithPrice(' + cnt + ');" /></td>';
                htm += '<td  id="tdSGSTT_' + cnt + '"><input  class="form-control" type="number" id="SGST_' + cnt + '"  value=' + data[i].sgst + '  onblur="CalculateQtyWithPrice(' + cnt + ');" /></td>';
                htm += '<td  id="tdCGSTT_' + cnt + '"><input  class="form-control" type="number" id="CGST_' + cnt + '"  value=' + data[i].cgst + '  onblur="CalculateQtyWithPrice(' + cnt + ');" /></td>';
                htm += '<td  id="tdDiscountAmountT_' + cnt + '"><input  class="form-control" type="number" id="DiscountAmount_' + cnt + '"  value=' + data[i].discountAmount + '  onblur="CalculateQtyWithPrice(' + cnt + ');"  /></td>';
                htm += '<td  id="tdDiscountAmountAmountT_' + cnt + '"><input  class="form-control" type="number" id="Amount_' + cnt + '"  value=' + data[i].amount + ' /></td>';
                htm += '<td class="col-md-1">';
                htm += '<span id="spnDelete_' + cnt + '" class="delete-icon"><a href="#"><img src="/Cura/img/delete.png" onclick="ItemTableDelete(' + cnt + ');" alt="Delete" height="15px;" width="15px"></a></span>';
                htm += '</td>';
                htm += '</tr>';
                $('#tbodyPOItem').append(htm);
                //AddPOTable();
            }

        },
        error: function (errormessage) {

        }
    });
}

function DeletePODetsils(id) {
    if (confirm("Are you sure want to delete!") == true) {

        $.ajax({
            url: "/POReceived/Delete",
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
                url: '/POReceived/AutoCompletePONo/',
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







function GetPOReportDetails() {
    //DateTime FromDate,DateTime ToDate, status - 1- Created and not purchased, 2 - Created and purchased, 3 - Cancelled
    var ReportData = '';
    $.ajax({
        url: url_GetPOReportDetails, //~/POReceived/GetPOReportDetails/
        data: {
            "FromDate": $('#FromDate').val(), "ToDate": $('#ToDate').val(), "status": $("#ddlStatus option:selected").text() },
        type: "POST",
        async: false,
        success: function (data) {
            ReportData = data;
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
    cnt = 0;
    var totalAmount = 0;
    var discountAmount = 0;
    var gstAmount = 0;
    var sgst = 0;
    var cgst = 0;
    var dueAmount = 0;
    var grandTotal = 0;
    var htm = "";
    $('#tbodyPhPOReport').html("");
    
    for (var i = 0; i < ReportData.length; i++) {

        totalAmount = totalAmount + ReportData[i].gross;
        discountAmount = discountAmount + ReportData[i].discountAmount;
        gstAmount = gstAmount + ReportData[i].gst;
        dueAmount = dueAmount + ReportData[i].dueAmount;
        grandTotal = grandTotal + ReportData[i].totalAmount;
        sgst = sgst + ReportData[i].sgst;
        cgst = cgst + ReportData[i].cgst;
        if (ReportType == "") {
            cnt++;
            htm = '<tr>';
            htm += '<td style="padding-left:10px;">' + cnt + '</td>';
            htm += '<td style="padding-left:10px;">' + ReportData[i].billNo + '</td>';
            htm += '<td style="padding-left:10px;">' + ReportData[i].partyName + '</td>';
            htm += '<td style="padding-left:10px;">' + ReportData[i].gross + '</td>';
            htm += '<td style="padding-left:10px;">' + ReportData[i].discountAmount + '</td>';
            htm += '<td style="padding-left:10px;">' + ReportData[i].gst + '</td>';
            htm += '<td style="padding-left:10px;">' + ReportData[i].cgst + '</td>';
            htm += '<td style="padding-left:10px;">' + ReportData[i].sgst + '</td>';
            htm += '<td style="padding-left:10px;">' + ReportData[i].totalAmount + '</td>';
            htm += '</tr>';
            $('#tbodyPhPOReport').append(htm);
        } else if (ReportData[i].reportType == "POC"){
            cnt++;
            htm = '<tr>';
            htm += '<td style="padding-left:10px;">' + cnt + '</td>';
            htm += '<td style="padding-left:10px;">' + ReportData[i].gross + '</td>';
            htm += '<td style="padding-left:10px;">' + ReportData[i].discountAmount + '</td>';
            htm += '<td style="padding-left:10px;">' + ReportData[i].gst + '</td>';
            htm += '<td style="padding-left:10px;">' + ReportData[i].cgst + '</td>';
            htm += '<td style="padding-left:10px;">' + ReportData[i].sgst + '</td>';
            htm += '<td style="padding-left:10px;">' + ReportData[i].totalAmount + '</td>';
            htm += '</tr > ';
            $('#tbodyPhPOReport').append(htm);
        }
    }
   
    if (ReportType == "") {
        htm = '<tr>';
        htm += '<td> </td>';
        htm += '<td></td>';
        htm += '<td>Total</td>';
        htm += '<td>' + totalAmount + '</td>';
        htm += '<td>' + discountAmount + '</td>';
        htm += '<td>' + gstAmount + '</td>';
        htm += '<td>' + cgst + '</td>';
        htm += '<td>' + sgst + '</td>';
        htm += '<td>' + grandTotal + '</td>';
        htm += '</tr > ';
        $('#tbodyPhPOReport').append(htm);
    } else if (ReportData[1].reportType == "POC") {
        htm = '<tr>';
        htm += '<td>Total</td>';
        htm += '<td>' + totalAmount + '</td>';
        htm += '<td>' + discountAmount + '</td>';
        htm += '<td>' + gstAmount + '</td>';
        //htm += '<td>' + sgst + '</td>';
        htm += '<td>' + cgst + '</td>';
        htm += '<td>' + sgst + '</td>';
        htm += '<td>' + grandTotal + '</td>';
        htm += '</tr > ';
        $('#tbodyPhPOReport').append(htm);
    }



}


function PharmacyPOPDF() {
    window.open(url_PharmacyPOPDF + "?FromDate=" + $('#FromDate').val() + "&ToDate=" + $('#ToDate').val(), '_blank');
}
function PharmacyPOExcel(ReportType) {
    if (ReportType = "POC") {
        window.open(url_PharmacyPOExcel + "?FromDate=" + $('#FromDate').val() + "&ToDate=" + $('#ToDate').val() + "&ReportType=POC", '_blank');
    } else {
        window.open(url_PharmacyPOExcel + "?FromDate=" + $('#FromDate').val() + "&ToDate=" + $('#ToDate').val() + "&ReportType=PO", '_blank');
    }
    
}
