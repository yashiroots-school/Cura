

function LoadData() {
  
    var fromDate = $('#fromDate').val();
    var todate = $('#toDate').val();
    $("#tblLabConsutancy").DataTable({
        autoWidth: true,
        processing: false,
        serverSide: true,
        paging: true,
        retrieve: true,
        searching: { regex: true },
        ajax: {
            url: url_CreateNew,
           // data: { fromdate: fromDate, todate: todate },
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },

        columns: [
            { data: "id" },
            { data: "patientName" },
            { data: "doctorName" },
            { data: "department" },
            { data: "billDate" },
            { data: "totalReceived" },
            { data: "totalBill" },
            { data: "userName" },
            { data: "due" },
        ]
        
    });
}
var availableAttributes = [
    "account_address",
    "account_address_city",
    "account_address_country",
    "account_address_state",
    "account_address_street1",
    "account_address_street2",
    "account_address_zip",
    "account_email",
    "account_login",
    "account_name",
    "account_number",
    "account_telephone"
];

var consultancyCnt = 0;

//$("#ConsultancyType1_1").on("change", function () {
//    var id = $("#ConsultancyType1_1 option:selected").val();
//    if (id > 0) {
//        GetPersionById(id);
//    } else {
//        //$("#sirName").val("");
//        $("#memberId").val("");
//    }
//});
//AddConsultancy();
function AddConsultancy() {
    //

    consultancyCnt++;
    var htm = "";
    htm += '<div id="RemoveDiv_' + consultancyCnt + '">';
    htm += '<div class="row">';
    htm += '<div class="col-md-1">';
    htm += '<div class="sexbox">';
    htm += '<input type="checkbox" id="CheckBox_' + consultancyCnt + '" onclick="SelectCheckBox(' + consultancyCnt + ');" class="form-control chkConsultancy" name="defaultExampleRadios" style=" margin-left: 17px;">';

    htm += '</div>';
    htm += '</div>';
    htm += '<div class="col-md-5">';
    htm += '<div class="form-group">';
    //<input type="text" id="ConsultancyType_0" class="form-control2 ui-autocomplete-input" autocomplete="off">
    htm += '<select id="ConsultancyType_' + consultancyCnt + '" name="ConsultancyType_' + consultancyCnt + '" onchange="loadConsultancyCharges(' + consultancyCnt + ')" class="form-control select2">';
    htm += '<option value=' + 0 + '>--Select--</option>';
    $.each(consultancyType, function (index, elem) {
        htm += '<option value=' + elem.investigationListId + '>' + elem.investigationListName + '</option>';
    });
    htm += '</select>'
    // htm += '<input type="text" id="ConsultancyType_' + consultancyCnt + '">';
    htm += '</div>';
    htm += '</div>';
    htm += '<div class="col-md-3">';
    htm += '<div class="form-group">';
    htm += '<input type="text" id="ConsultancyType1_' + consultancyCnt + '" name="ConsultancyType1_' + consultancyCnt + '" class="form-control">';
    htm += '</div>';
    htm += '</div>';
    htm += '<div class="col-md-3">';
    htm += '<button class="btn btn-save" onclick = "addDataListItem()" type = "button" id = "btnAdd"> Add</button>';
    htm += '</div >';

    htm += '</div>';
    htm += '</div>';
    //SetConsultancy(consultancyCnt);
    $('#ConsultancyDiv').append(htm);
    // $(htm).appendTo('#ConsultancyDiv');
    // SetConsultancy(consultancyCnt);
    $('select').select2();
}
var SelectedCheckBox = [];
function SelectCheckBox(i) {
    if ($('#CheckBox_' + i).is(":checked") == true)
        SelectedCheckBox.push(i);
    else {
        SelectedCheckBox = jQuery.grep(SelectedCheckBox, function (value) {
            return value != i;
        });
    }
    //  alert($('#CheckBox_' + i).is(":checked"));
}
function loadConsultancyCharges(id) {
    var chargeId = $("#ConsultancyType_" + id + " option:selected").val();

    $.ajax({
        url: "/Billing/GetConsultancyCharge",
        data: { id: chargeId },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != null) {
                $("#ConsultancyType1_" + id).val(data);
                var totalBill = 0;
                for (var i = 1; i <= id; i++) {
                    totalBill += parseInt($("#ConsultancyType1_" + i).val());
                }
                $("#txtTotalBill").val(totalBill);
                $("#txtRecievedAmt").val(totalBill);

                TotalBill = totalBill;
                CalculateTotalPayable();
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}

function RemoveConsultancy() {
    for (var i = 0; i < SelectedCheckBox.length; i++) {
        $('#RemoveDiv_' + SelectedCheckBox[i]).remove();
    }

}
function ClearFields() {
    $("#Datecurrent").val('');
    $("#patientRegistrationId").val('');
    $("#hospitalVisitId").val('');
    $("#txtRecievedAmt").val('');
    $("#txtTotalDue").val('');
    $("#Department").val("0").change();
    $("#sltDoctor").val("0").change();
    $('#tbLabBill').html('');
}
function saveBilling() {
    debugger
    let patientRegistrationId = $('#txtPatientRegistrationId').val();
    var istrue = $('#NonHospiatalPatient').is(':checked');
    if (!istrue) {
        if (typeof patientRegistrationId == undefined || patientRegistrationId == '' || patientRegistrationId == '0') {
            alert("Please select a patient!");
            return false;
        }
    }
   /* else {*/
        var inPatient = $('#txtPatientType').val();
        var dept = $('#ddlDeptId').val();
        if (dept == 0) {
            alert("Please select department!!");
            return;
        }
        var rc = parseFloat($('#EdittxtTAmount').val());
        var ad = parseFloat($('#EdittxtAdvanceAmount1').val());
        if (rc < ad) {
            alert("Total Amount should not be less to Advance Amount.");
        }
    if (inPatient == 0 && !istrue) {
        alert("Please select patient type!");
        return;
    }
        var obj = {};
        var BillItem = [];
        for (var i = 1; i <= r; i++) {
            if ($('#Row_' + i).val() != undefined) {
                obj = {};
                obj.TestId = $('#Id_' + i).val();
                obj.TestAmount = ($('#Value_' + i).val() * $("#txtQuantity").val());
                obj.DiscountAmount = parseFloat($('#Discount_' + i).val());
                obj.DueAmount = parseFloat($('#Due_' + i).val());
                obj.ReceivedAmount = parseFloat($('#TotalRecived_' + i).val());
                obj.Quantity = $("#txtQuantity").val();
                BillItem.push(obj);
            }
        }
        var Lab = {
            "BillDate": $("#Datecurrent").val(),
            "PatientRegistrationId": patientRegistrationId,
            "CardNo": $('#CardNo').val(),
            //"HospitalVisitId": $("#hospitalVisitId").val(),
            "IsAdvancePayment": $('#chkAdvancePayment').is(':checked'),
            "TotalAmount": $("#txtTAmount").val(),
            "ReceivedAmount": $("#txtReceivedAmount").val(),
            "DueAmount": $("#txtTotalDue").val(),
            "DiscountAmount": $("#txtDiscountAmount").val(),
            "DepartmentId": $("#ddlDeptId").val(),
            "DoctorId": $("#txtDoctor").val(),
            "LabBillItems": BillItem,
            "GrandTotal": $("#txtGrandTotal").val(),
            PaymentMode: $('#ddlPaymentMode option:selected').val()
        }
    if (istrue)
    {
        Lab = {
            "PatientRegistrationId": patientRegistrationId,
            "PatientName": $('#txtPatientName').val(),
            "CardNo": $('#CardNo').val(),
            "Age": $('#age').val(),
            "Sex": $('#Sex').val(),
            "Address": $('#Address').val(),
            "Company": $('#Company').val(),
            "IsAdvancePayment": $('#chkAdvancePayment').is(':checked'),
            "TotalAmount": $("#txtTAmount").val(),
            "ReceivedAmount": $("#txtReceivedAmount").val(),
            "DueAmount": $("#txtTotalDue").val(),
            "DiscountAmount": $("#txtDiscountAmount").val(),
            "DepartmentId": $("#ddlDeptId").val(),
            "Doctor": $("#txtDoctor").val(),
            "LabBillItems": BillItem,
            "GrandTotal": $("#txtGrandTotal").val(),
            PaymentMode: $('#ddlPaymentMode option:selected').val(),
            "NonHospiatalPatient": $('#NonHospiatalPatient').is(':checked'),
            "PaymentMode": $('#ddlPaymentMode option:selected').val(),
           // "Doctor": $('#ddlDoctor option:selected').text(),
            "DepartmentId": $('#ddlDepartment option:selected').val(),
            "PatientCategory": $('#NonPatientCalegory option:selected').val(),
            "PhoneNumber": $('#txtPhoneNumber').val(),

        }
        
    }
        //var data = JSON.stringify(Lab);

        $.ajax({
            url: '/DashboardReception/AddLabBill',
            type: 'POST',
            data: Lab,
            success: function (data) {
                alert(data.message);
                /*window.location.href = "/DashboardReception/PrintBillReportPDF?BillNo=" + data.id;*/
                window.open("/DashboardReception/PrintBillReportPDF?BillNo=" + data.id, "_blank");
            }
        });
    }
/*}*/

function sumTableColumn(selector, index) {
    var sum = 0;
    $(selector).each(function () {
        var value = parseFloat($(this).find('td').eq(index).text());
        sum += isNaN(value) ? 0 : value;
    });
    return sum;
}
function calculateDiscountAndReceivedAmounts() {
  
    var receivedAmount = parseFloat($("#txtReceivedAmount").val());
    var totalDue = parseFloat($("#txtTotalDue").val());

    if (receivedAmount > totalDue) {
        alert("Received amount should not be greater than due amount.");
        $("#txtReceivedAmount").val(0);
        return;
    }
    var totalDiscount = parseNumericValue($('#txtDiscountAmount').val());
    var totalSettledAmount = 0;

    var receivedTotalAmount = parseNumericValue($('#txtReceivedAmount').val());
    var remainingReceivedAmount = receivedTotalAmount;

    var totalAmount = sumTableColumn('#tblEchoBill tr', 4);

    // Initialize remaining discount for each iteration
    var remainingDiscount = totalDiscount;

    $('#tblEchoBill tr').each(function () {
        var $row = $(this);
        var itemAmount = parseNumericValue($row.find('td:eq(4)').text());
        var discountAmount = Math.min(remainingDiscount, itemAmount); // Apply discount to current item

        // Update discount input field
        $row.find('td:eq(5) input').val(discountAmount.toFixed(2));

        // Calculate the discounted amount for the current item
        var discountedAmount = itemAmount - discountAmount;

        // Calculate due amount for the current item
        var calculatedDueAmount = Math.max(0, discountedAmount);

        // Settle received amount against the due amount
        var settledAmount = Math.min(remainingReceivedAmount, calculatedDueAmount);
        $row.find('td:eq(6) input').val(settledAmount.toFixed(2));
        $row.find('td:eq(7) input').val((calculatedDueAmount - settledAmount).toFixed(2));

        // Update remaining received amount and total settled amount
        remainingReceivedAmount -= settledAmount;
        totalSettledAmount += settledAmount;

        // Update remaining discount for next iteration
        remainingDiscount -= discountAmount;
    });

    // Update UI fields
    $('#txtTAmount').val(totalAmount.toFixed(2));
    $('#txtTotalReceivedAmount').val(totalSettledAmount.toFixed(2));

    var grandTotal = totalAmount - (totalDiscount + totalSettledAmount + parseNumericValue($('#txtAdvanceAmount1').val()));
    $('#txtGrandTotal').val(Math.max(0, grandTotal).toFixed(2));
    $('#txtTotalDue').val(Math.max(0, grandTotal).toFixed(2));
}
function parseNumericValue(text) {
    if (text.trim() !== '') {
        return parseFloat(text.trim()) || 0;
    } else {
        return 0;
    }
}

function SaveReturnAmount() {
    var totalamt = parseFloat($('#EchTotalAmt').val());
    var Returnamt = parseFloat($('#EchReturnAmt').val());
    var id = $('#EchoBillID_').val();
    if (id == 0 && totalamt == 0 && Returnamt == 0) {
        alert('Something went wrong...');
        return;
    }
    if (Returnamt == 0) {
        alert('Please Enter Return Amount...');
        return;
    }
    if (Returnamt > totalamt) {
        alert('Return amount is greater than total bill...');
        return;
    }
    if (Returnamt != 0 && Returnamt <= totalamt) {
        $.ajax({
            url: "/DashboardReception/SaveReturnData",
            data: { id: id, TotalAmount: totalamt, ReturnAount: Returnamt },
            type: "POST",
            dataType: "json",
            success: function (data) {
                alert(data);
                $('#exampleModal1').modal('toggle');
                window.location.reload();
            },
            error: function (errormessage) {
                alert(errormessage);
            }
        });
    }
}
function PayReturn(id) {
    $('#exampleModal1').modal('show');
    var amt = $('#TotalAmt_' + id).val();
    $('#EchTotalAmt').val(amt);
    $('#EchoBillID_').val(id);
}
function PrintBill(response) {
    window.open("/DashboardReception/PrintLabTestBill" + "?BillNo=" + response, '_blank');
}

$(document).on("click", ".test1", function (e) {

    $("#tblPatientReg").find(".nr");
    var textName = $("#txtName");
    textName.val(e.target.innerHTML);
    $("#modelName").modal('hide');
    //var $row = $(this).closest("tr");    // Find the row
    //var $tds = $row.find("td");
    //var data = $tds[4];
    ////var data1 = $tds[3].val();
    //var rtr = $tds[3];
    var $row = $(this).closest("tr"),        // Finds the closest row <tr> 
        pationRegistrationId1 = $row.find("td:nth-child(4)").text();
    pationRegistrationId = pationRegistrationId1;
    var tyty = $row.find(".nr").text();
});

$("#tblPatientReg").on("click", "tr.rows td", function (e) {
    alert(e.target.innerHTML);
});
$("#txtDiscount").keyup(function () {
    var discount = parseFloat($("#txtDiscount").val());
    if (isNaN(discount)) discount = 0;
    //var totalBill = parseFloat($("#txtTotalBill").val());
    var result = TotalBill - discount;
    $("#txtTotalBill").val(result);
    CalculateTotalPayable();
})
$("#txtRecievedAmt").keyup(function () {
    var totalAmount = parseFloat($("#txtTotalBill").val());
    var recievedAmount = parseFloat($("#txtRecievedAmt").val());
    var txtPreDue = parseFloat($("#txtPreDue").val());

    if (isNaN(totalAmount)) totalAmount = 0;
    if (isNaN(recievedAmount)) recievedAmount = 0;
    if (isNaN(txtPreDue)) txtPreDue = 0;


    var result = (totalAmount + txtPreDue) - recievedAmount;
    $("#txtTotalDue").val(result);
});

function returnAmount() {
    $("#returnAmountDiv").toggle();
    $("#divAmountReceived").toggle();
    $("#txtRecievedAmt").val(0);
    $("#returnAmount").val(0);
}

$("#returnAmount").keyup(function () {
    var returnAmount = parseFloat($("#returnAmount").val());
    if (isNaN(returnAmount)) returnAmount = 0;

    //var totalBill = parseFloat($("#txtTotalBill").val());
    //if (isNaN(totalBill)) totalBill = 0;

    if (TotalBill < returnAmount) {
        alert("Please check Return amount !");
        $("#returnAmount").val(0);
        $("#txtTotalBill").val(TotalBill);
        CalculateTotalPayable();
    }
    //else {
    //    var result = TotalBill - returnAmount;
    //    $("#txtTotalBill").val(result);txtTotalBill
    //}
})

//$('#txtTotalBill, #txtPreDue').on('input', function (e) {
//    CalculateTotalPayable();
//});


function btnTokenPrint() {
    if (window.location.href.includes("DashboardReception/LabBilling")) {
        var patientId = $("#txtPatientRegistrationId").val();
        window.open("/HospitalVisit/PrintHospitalVisit/" + patientId, "_blank");
    }
    else {
        window.open("PrintHospitalVisit", "_blank");
    }
    window.location = "/DashboardReception/LabBilling";
}

function GetLabList(LabBillId) {
    $.ajax({
        url: "/DashboardReception/GetLabListName",
        data: { LabBillId: LabBillId },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != "") {
                $('#LabBillList1').val(data.echoDataId);
                $('#LabBillId').val(data.LabBillId);
                $('#TotalAmount').val(data.TotalAmount);
                $('#ItemSaveBtnId').text("Update");
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}
function SaveLabListItem() {
    if ($('#TotalAmount').val() == "") {
        alert("Please enter the Amount");
        return;
    }
    if ($('#LabBillList1').val() == "") {
        alert("Please enter the List");
        return;
    }

    $.ajax({
        url: "/DashboardReception/SaveLabListItem",
        data: { TotalAmount: $('#TotalAmount').val(), LabBillList1: $('#LabBillList1').val(), LabBillId: $('#LabBillId').val() },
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
$("#ConsultancyType1_1").keyup(function () {
    var consultancyAmt = parseFloat($("#ConsultancyType1_1").val());
    $("#txtTotalBill").val(consultancyAmt);
    $("#txtRecievedAmt").val(consultancyAmt);

});
//function pages(id) {

//    $(".pagination").find("li.active").removeClass("active");
//    $("#" + id).addClass("active");

//    var frmdate = $('#txtFromDate').val();
//    var toDate = $('#txtToDate').val();
//    var IsIn = $('#txtIsLanIn').val();
//    var billno = $('#txtBillNumber').val();
//    var name = $('#txtName').val();
//    var Searchtext = $('#txtAllSearch').val();
//    var isIn = $('#txtIsLanIn').val();
//    var RowperPage = $('#RowPerPage').val();

//    $.ajax({
//        url: "/DashboardReception/PaginationsLabBills",
//        data: { pageno: id, frmdate: frmdate, toDate: toDate, Searchtext: Searchtext, RowperPage: RowperPage },
//        type: "POST",
//        dataType: "json",
//        success: function (result) {
//            debugger
//            console.log(result)
//            if (result != null) {
//                var p = 0;
//                $('#tbLabBill_').html('');
//                for (var i = 0; i <= result.length; i++) {
//                    var htm = "";
//                    p++;
//                    console.log(result[i])
//                    htm += '<tr>';
//                    htm += '<td style="padding-left:15px;width:50px;">' + result[i].id + '</td>';
//                    htm += '<td style="padding-left:15px;width:140px;">' + result[i].name + '</td>';
//                    htm += '<td style="padding-left:15px;">' + (result[i].surname || '') + '</td>';
//                    htm += '<td style="padding-left:15px;">' + result[i].cardNo + '</td>';
//                    htm += '<td style="padding-left:15px;width:140px;">' + result[i].billNumber + '</td>';
//                    htm += '<td style="padding-left:15px;width:140px;">' + result[i].billDate + '</td>';
//                    htm += '<td style="padding-left:15px;width:140px;">' + result[i].returnDatetime + '</td>';
//                    htm += '<td style="padding-left:15px;width:140px;">' + result[i].totalAmount + '</td>';
//                    htm += '<td style="padding-left:15px;width:140px;">' + result[i].returnAmount + '</td>';
//                    htm += '<td style="padding-left:15px;display:none;"><input type="text" id="TotalAmt_' + result[i].labBillId + '" value="' + result[i].totalAmount + '" /></td>';
//                    htm += '<td style="padding-left:15px;width:200px;">' + result[i].testNames + '</td>';
//                    htm += '<td style="padding-left:15px;width:300px;">';
//                    if (isIn == 'false') {
//                        htm += '<span><a href="/DashboardReception/EditLabBill?LabBillId=' + result[i].labBillId + '"><img src="/Cura/img/edit.png" alt="print" width="20px;" /></a></span>';
//                    } else {
//                        htm += '<span><a href="/DashboardReception/DetailLabView?billnumber=' + result[i].billNumber + '"><img src="/Cura/img/edit.png" alt="print" width="20px;" /></a></span>';
//                    }
//                    if (isIn == "false") {
//                        htm += '<span class="print-icon" onclick="GetPrintBill(\'' + result[i].billNumber + '\');"><img src="/Cura/img/print.svg" alt="View Image" height="15px;" /></span>';

//                    } else {
//                        htm += '<span class="print-icon" onclick="GetPrint(\'' + result[i].billNumber + '\');"><img src="/Cura/img/print.svg" alt="View Image" height="15px;" /></span>';
//                    }

//                    if (isIn == "false") {
//                        if (result[i].totalAmount != 0 && result[i].returnAmount == 0) {
//                            htm += '<span style="padding-left:10px;">';
//                            //htm += '<button class="btn btn btn-outline-primary" id="CreateBtn" onclick="PayReturn(@item.Tb_LabBills.LabBillId);" type="button">Pay Return</button>';
//                            htm += '<input type="button" value="Pay Return" onclick="PayReturn(' + result[i].labBillId + ');" id="CreateBtn" class="btn btn-new" />';
//                            htm += '</span>';
//                        }
//                    }
//                    else {
//                        var IsCompleted = result[i].reportStatus == null ? "" : result[i].reportStatus;
//                        if (IsCompleted == "Completed") {

//                            htm += '<span style="padding-left:10px;"><input type="button" id="btnIssued" value="Issued" class="btn btn-new"';
//                            htm += 'onclick = "IssueReport(\'' + result[i].billNumber + '\');"/></span >';
//                        }

//                    }

//                    htm += '</td > ';
//                    console.log(htm)
//                    $('#tbLabBill_').append(htm);
//                }
//            }
//        },
//        error: function (errormessage) {
//            alert(errormessage);
//        }
//    });
//    $("#lblLoading").hide()
//}
function pages(id) {
    $(".pagination").find("li.active").removeClass("active");
    $("#" + id).addClass("active");

    var frmdate = $('#txtFromDate').val();
    var toDate = $('#txtToDate').val();
    var Searchtext = $('#txtAllSearch').val();
    var RowperPage = $('#RowPerPage').val();
    var isIn = $('#txtIsLanIn').val();  // Ensure correct case sensitivity
    console.log(isIn)
    $.ajax({
        url: "/DashboardReception/PaginationsLabBills",
        data: { pageno: id, frmdate: frmdate, toDate: toDate, Searchtext: Searchtext, RowperPage: RowperPage },
        type: "POST",
        dataType: "json",
        success: function (result) {
            console.log("Received result:", result); // Debugging
            if (result && result.data) {
                $('#tbLabBill_').html(''); // Clear previous data
                var records = result.data;

                for (var i = 0; i < records.length; i++) {
                    var data = records[i];
                    var htm = "<tr>";
                    htm += '<td style="padding-left:15px;width:50px;">' + data.id + '</td>';
                    htm += '<td style="padding-left:15px;width:140px;">' + data.name + '</td>';
                    htm += '<td style="padding-left:15px;">' + (data.surname || '') + '</td>';
                    htm += '<td style="padding-left:15px;">' + data.cardNo + '</td>';
                    htm += '<td style="padding-left:15px;width:140px;">' + data.billNumber + '</td>';
                    htm += '<td style="padding-left:15px;width:140px;">' + data.billDate + '</td>';
                    htm += '<td style="padding-left:15px;width:140px;">' + (data.returnDatetime || '') + '</td>';
                    htm += '<td style="padding-left:15px;width:140px;">' + data.totalAmount + '</td>';
                    htm += '<td style="padding-left:15px;width:140px;">' + data.returnAmount + '</td>';
                    htm += '<td style="padding-left:15px;display:none;"><input type="text" id="TotalAmt_' + data.labBillId + '" value="' + data.totalAmount + '" /></td>';
                    htm += '<td style="padding-left:15px;width:200px;">' + (data.testNames || '') + '</td>';
                    htm += '<td style="padding-left:15px;width:300px;">';

                    if (isIn === 'False') {
                        htm += '<span><a href="/DashboardReception/EditLabBill?LabBillId=' + data.labBillId + '"><img src="/Cura/img/edit.png" alt="Edit" width="20px;" /></a></span>';
                    } else {
                        htm += '<span><a href="/DashboardReception/DetailLabView?billnumber=' + data.billNumber + '"><img src="/Cura/img/edit.png" alt="View" width="20px;" /></a></span>';
                    }

                    //htm += '<span class="print-icon" onclick="GetPrint(\'' + data.billNumber + '\');"><img src="/Cura/img/print.svg" alt="Print" height="15px;" /></span>';
                    //if (!isIn == 'false')
                    //{
                    //    htm += '<span><a href="/DashboardReception/EditLabBill?LabBillId=' + data.labBillId + '"><img src="/Cura/img/edit.png" alt="print" width="20px;" /></a></span>';
                    //}
                    //else {
                    //    htm += '<span><a href="/DashboardReception/DetailLabView?billnumber=' + data.billNumber + '"><img src="/Cura/img/edit.png" alt="print" width="20px;" /></a></span>';
                    //}
                    if (isIn == "false") {
                        htm += '<span class="print-icon" onclick="GetPrintBill(\'' + data.billNumber + '\');"><img src="/Cura/img/print.svg" alt="View Image" height="15px;" /></span>';

                    } else {
                        htm += '<span class="print-icon" onclick="GetPrint(\'' + data.billNumber + '\');"><img src="/Cura/img/print.svg" alt="View Image" height="15px;" /></span>';
                    }
                

                    if (isIn === "false" && data.totalAmount != 0 && data.returnAmount == 0) {

                        //htm += '<span style="padding-left:10px;"><input type="button" value="Pay Return" onclick="PayReturn(' + data.labBillId + ');" class="btn btn-new" /></span>';
                    }

                    if (isIn !== "false" && data.reportStatus === "Completed") {
                        htm += '<span style="padding-left:10px;"><input type="button" id="btnIssued" value="Issued" class="btn btn-new" onclick="IssueReport(\'' + data.billNumber + '\');"/></span>';
                    }

                    htm += '</td></tr>';
                    $('#tbLabBill_').append(htm);
                }
            } else {
                $('#tbLabBill_').html('<tr><td colspan="10" style="text-align:center;">No records found</td></tr>');
            }
        },
        error: function (errormessage) {
            alert("Error: " + errormessage.responseText);
        }
    });

    $("#lblLoading").hide();
}

function getdoctorName() {
    var deptid = $('#ddlDeptId').val();
    $.ajax({
        url: url_GetDoctorNameByDept,
        data: { "deptid": deptid },
        type: "GET",
        async: false,
        success: function (data) {
            $('#txtDoctor').val(data);
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}
SearchBillData();
function SearchBillData() {
    var frmdate = $('#txtFromDate').val();
    var toDate = $('#txtToDate').val();
    //var IsIn = $('#txtIsLanIn').val();
    var IsIn = $('#txtIsLanIn').val();
    var billno = $('#txtBillNumber').val();
    var Searchtext = $('#txtAllSearch').val();
    var count = $('#RowPerPage').val();
    //var count = 20;
    $.ajax({
        url: "/DashboardReception/SearchLabBills",
        data: { frmDate: frmdate, Todate: toDate, IsInvestigation: IsIn, Searchtext: Searchtext, Rows: count },
        type: "POST",
        dataType: "json",
        success: function (data1) {
            console.log(data1)
            debugger
           
            if (data1.length != 0) {
                var p = 0;
                $('#tbLabBill_').html('');
                var result = data1.data;
                for (var i = 0; i < result.length; i++) {
                    var htm = "";
                    p++;
                    htm += '<tr>';
                    htm += '<td style="padding-left:15px;"  >' + p + '</td>';
                    htm += '<td style="padding-left:15px;"  >' + (result[i].name || '') + '</td>';
                    htm += '<td style="padding-left:15px;"  >' + (result[i].surname || '') + '</td>';
                    htm += '<td style="padding-left:15px;"  >' + result[i].cardNo + '</td>';
                    htm += '<td style="padding-left:15px;"  >' + result[i].billNumber + '</td>';
                    htm += '<td style="padding-left:15px;"  >' + result[i].billDate + '</td>';
                    htm += '<td style="padding-left:15px;"  >' + result[i].returnDatetime + '</td>';
                    htm += '<td style="padding-left:15px;"  >' + result[i].totalAmount + '</td>';
                    htm += '<td style="padding-left:15px;"  >' + result[i].returnAmount + '</td>';
                    htm += '<td style="display:none;padding-left:15px;"><input type="text" id="TotalAmt_' + result[i].labBillId + '" value="' + result[i].totalAmount + '" /></td>';
                    htm += '<td>' + result[i].testNames + '</td>';
                    htm += '<td style="padding-left:15px;width:300px;">';
                    //if (!data1.isInve) {
                    //    htm += '<span><a href="/DashboardReception/EditLabBill?LabBillId=' + result[i].labBillId + '"><img src="/Cura/img/edit.png" alt="print" width="20px;" /></a></span>';
                    //} else {
                    //    htm += '<span><a href="/DashboardReception/DetailLabView?billnumber=' + result[i].billNumber + '"><img src="/Cura/img/edit.png" alt="print" width="20px;" /></a></span>';
                    //}
                    if (IsIn =='false') {
                        htm += '<span><a href="/DashboardReception/EditLabBill?LabBillId=' + result[i].labBillId + '"><img src="/Cura/img/edit.png" alt="print" width="20px;" /></a></span>';
                    } else {
                        htm += '<span><a href="/DashboardReception/DetailLabView?billnumber=' + result[i].billNumber + '"><img src="/Cura/img/edit.png" alt="print" width="20px;" /></a></span>';
                    }
                    var isNHP = result[i].cardNo.startsWith("NHP") ? "true" : "false";
                    if (IsIn == "false") {
                        htm += '<span class="print-icon" onclick="GetPrintBill(\'' + result[i].billNumber + '\',' + isNHP + ');"><img src="/Cura/img/print.svg" alt="View Image" height="15px;" /></span>';

                    } else {
                        htm += '<span class="print-icon" onclick="GetPrint(\'' + result[i].billNumber + '\');"><img src="/Cura/img/print.svg" alt="View Image" height="15px;" /></span>';
                    }


                    if (data1.isInve == "false") {
                        if (result[i].totalAmount != 0 && result[i].returnAmount == 0) {
                            htm += '<span style="padding-left:10px;">';
                            //htm += '<button class="btn btn btn-outline-primary" id="CreateBtn" onclick="PayReturn(@item.Tb_LabBills.LabBillId);" type="button">Pay Return</button>';

                            //htm += '<input type="button" value="Pay Return" onclick="PayReturn(' + result[i].labBillId + ');" id="CreateBtn" class="btn btn-new" />';
                            htm += '</span>';
                        }
                    }
                    else {
                        var IsCompleted = result[i].reportStatus == null ? "" : result[i].reportStatus;
                        if (IsCompleted == "Completed") {
                            htm += '<span style="padding-left:10px;"><input type="button" id="btnIssued" value="Issued" class="btn btn-new"';
                            htm += 'onclick = "IssueReport(\'' + result[i].billNumber + '\');"/></span >';
                        }

                    }
                    htm += '</td > ';
                    $('#tbLabBill_').append(htm);

                }
            }


        },
        error: function (errormessage) {

        }
    });
}
function GetPrint(b) {
    window.open('/DashboardReception/PrintLabReport?BillNo=' + b + '&Id=0', '_blank');
}
function GetPrintBill(b, isNHP) {
    window.open('/DashboardReception/PrintBillReportPDF?BillNo=' + b + "&NonHospiatalPatient=" + isNHP);
}
function SearchLabBills() {
    var p = 0;
    var frmdate = $('#fromdate').val();
    var todate = $('#todate').val();
    if ($('#fromdate').val() == '') {
        frmdate = '';
    }
    if ($('#todate').val() == '') {
        todate = '';
    }
    $.ajax({
        url: "/DashboardReception/SearchLabBills",
        data: { fromdate: frmdate, todate: todate, searchName: $('#searchName').val() },
        type: "POST",
        dataType: "json",
        success: function (result) {
            console.log(result)
            if (result != null) {

                $('#tbLabBill_').html('');


                for (var i = 0; i <= result.length; i++) {
                    var htm = "";
                    p++;
                    htm += '<tr>';
                    htm += '<td>' + p + '</td>';
                    htm += '<td style="color:blue;text-decoration: underline;cursor:pointer" onclick="callfun(' + result[i].billNumber + ')"><a onclick="callfun()" href="#" )"></a>' + result[i].billNumber + '</td>';

                    htm += '<td>' + result[i].billDate + '</td>';
                    htm += '<td>' + result[i].name + '</td>';
                    if (result[i].surname != undefined) {
                        htm += '<td>' + result[i].surname + '</td>';
                    } else {
                        htm += '<td></td>';
                    }

                    htm += '<td>' + result[i].cardNo + '</td>';
                    htm += '<td>' + result[i].doctor + '</td>';
                    htm += '<td>' + result[i].testNames + '</td>';
                    htm += '<td><span class="edit-icon"><a href="#"><img src="/Cura/img/edit.png" onclick="GetLabList(' + result[i].labBillId + '); " alt="Edit Image" height="15px; " width="15px"></a></span></td>';
                    htm += '</tr>';
                    $('#tbLabBill_').append(htm);

                }

            }
            //if (data1.rowCount == 0) {
            //    $('#PaginationRow').remove();
            //} else if (data1.rowCount > 0) {
            //    $('#PaginationRow').remove();
            //    var htm = '';
            //    htm += '<ul class="pagination d-flex justify-content-xl-center flex-wrap" id="PaginationRow">';
            //    var t = '';
            //    for (var i = 1; i <= data1.rowCount; i++) {
            //        if (i == 1) {
            //            t = 'active';
            //        } else { t = ''; }
            //        htm += '<li id="' + i + '" style="outline :1px solid;" class="page-item ' + t + ' "><a class="page-link" onclick="pages(' + i + ');" href="#" id="' + i + '">' + i + '</a></li>';
            //    }
            //    htm += '</ul>';
            //    $('#ColAppnedPage').prepend(htm);
            //}
        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });
}
function Showdata() {

    $('#exampleModal').modal('show');
    $.ajax({
        url: urlGetdata,
        data: { pageno: "1" },
        type: "POST",
        dataType: "json",
        success: function (data) {
            debugger;
            if (data != "") {
                var htm = "";
                $('#tblLab').html("");
                for (var i = 0; i < data.length; i++) {
                    cnt++;
                    if (cnt == 10000) {
                        return;
                    }
                    htm = '<tr id="Rid" data-dismiss="modal" onclick="SeletedRow(' + data[i].patientRegistrationId + ')">';
                    htm += '<td>' + cnt + '</td>';
                    htm += '<td>' + data[i].name + '</td>';
                    htm += '<td>' + data[i].surname + '</td>';
                    htm += '<td>' + data[i].title + '</td>';
                    htm += '<td>' + data[i].careOf + '</td>';
                    htm += '<td>' + data[i].cardNo + '</td>';
                    htm += '<td>' + data[i].address + '</td>';
                    htm += '<td>' + data[i].contactNumber + '</td>';
                    htm += '<td>' + data[i].sex + '</td>';
                    htm += '<td>' + data[i].age + '</td>';
                    htm += '</tr > ';
                    $('#tblLab').append(htm);
                }
            }
        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });
    $("#lblLoading").hide();
}
function page(id) {
    $("#lblLoading").show()
    $(".pagination").find("li.active").removeClass("active");
    $("#" + id).addClass("active");
    $.ajax({
        url: urlGetdata,
        data: { pageno: id },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != "") {
                var htm = "";
                $('#tbodyBilecho').html("");
                for (var i = 0; i < data.length; i++) {
                    htm = '<tr id="Rid" data-dismiss="modal" onclick="SeletedRow(' + data[i].patientRegistrationId + ')">';
                    htm += '<td>' + data[i].patientRegistrationId + '</td>';
                    htm += '<td>' + data[i].name + '</td>';
                    htm += '<td>' + data[i].surname + '</td>';
                    htm += '<td>' + data[i].title + '</td>';
                    htm += '<td>' + data[i].careOf + '</td>';
                    htm += '<td>' + data[i].cardNo + '</td>';
                    htm += '<td>' + data[i].address + '</td>';
                    htm += '<td>' + data[i].contactNumber + '</td>';
                    htm += '<td>' + data[i].sex + '</td>';
                    htm += '<td>' + data[i].age + '</td>';
                    htm += '</tr > ';
                    $('#tbodyBilecho').append(htm);
                }
            }
        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });
    $("#lblLoading").hide()
}
function SeletedRow(id) {

    $.ajax({
        url: urlGetdata,
        data: { id: id },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != "") {
                $('#txtPatientName').val(data[0].name);
                $('#CardNo').val(data[0].cardNo);
                $('#txtAge').val(data[0].age);
                $('#txtSex').val(data[0].sex);
                $('#txtAddress').val(data[0].address);
                $('#txtInsuranceProvider').val("");
                $('#txtPolicyNumber').text(data[0].policyNumber);

                $('#txtCompany').val(data[0].companyName);
                $('#txtAdvanceAmount').val(data[0].advanceAmountBalance);
                let today = new Date().toLocaleDateString();
                $('#txtDischargedOn').val(today);
                $('#txtPatientRegistrationId').val(data[0].patientRegistrationId);

                var temp = data[0].inPatient == 1 ? "InPatient" : "OutPatient";
                $('#txtPatientType').val(temp);
            }
        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });
    $('#exampleModal').model('toggle');
}
function RedirectToIndex() {
    window.location.href = url_LabBillingList;
}
function DueAmountCalculation() {
    var recAmt = parseFloat($('#txtReceivedAmount').val());

    $('#txtTotalDue').val(parseFloat($('#txtGrandTotal').val()) - recAmt);
}

function DeleteechRecords(id) {
    var value = $('#Value_' + id).val();
    $('#Row_' + id).closest("tr").remove();

    if (value == undefined || value == "" || value == null) {
        value = 0;
    }
    var totalAmount = parseFloat($('#txtTAmount').val()) - parseFloat(value);
    $('#txtTAmount').val(totalAmount);

    var grndTotal = parseFloat($('#txtGrandTotal').val()) - parseFloat(value);
    $('#txtGrandTotal').val(grndTotal);
}
var r = 0;
function addEchoBillItems() {

    debugger;
   // var r = 0;
    var id = $('#ddlEchoDataId').val();
    var quantity = parseInt($('#txtQuantity').val());
    if (parseInt($('#txtQuantity').val()) <= 0) {
        alert("Please enter Qty");
        return;
    }
    var amount = ($('#testvalue').val() * quantity);
    debugger
    //$.ajax({
    //    url: urlbillecho,
    //    data: { id: id },
    //    type: "POST",
    //    dataType: "json",
    //    async: false,
    //    success: function (result) {
    //        if (result != null) {
    if (isNaN(r) || r === undefined) {
        r = 0;
    }
    r++;
    console.log(r)
    var htm = "";
    htm += '<tr id=Row_' + r + '>';
    htm += '<td style="display:none"><input type="textbox" readonly  id="removeid" value="' + r + '"/></td >';
    htm += '<td style="width:50px;text-align:center;">' + r + '</td >';
    htm += '<td style="width:200px;text-align:center;">' + $('#ddlEchoDataId option:selected').text() + '</td >';
    htm += '<td style="width:200px;text-align:center;">' + amount + '</td >';
    htm += '<td style="width:200px;text-align:center;">' + amount + '</td >';
    htm += '<td  style="width:100px;text-align:center;" ><input type="textbox" class="form-control" readonly  id="Discount_' + r + '"  value=0  /></td >';
    htm += '<td   style="width:200px;text-align:center;"> <input class="form-control" type="textbox" readonly id="TotalRecived_' + r + '" value=0 /></td >';
    htm += '<td style="width:100px;text-align:center;"><input type="textbox" class="form-control" readonly  id="Due_' + r + '"  value=' + amount + '  /></td >';
    htm += '<td style="width:200px;text-align:center;"> <span id="del" class="delete-icon" style=""><a href="#"><img src="/Cura/img/delete.png" onclick="DeleteechRecords(' + r + ');" alt="Delete" style="height:15px;width:15px" /></a></span></td >';
    htm += '<td  style="display:none"> <input type="textbox" readonly  id="Name_' + r + '"  value=' + $('#ddlEchoDataId').text() + '  /></td >';
    htm += '<td  style="display:none"> <input type="textbox" readonly  id="Value_' + r + '"  value=' + $('#testvalue').val() + '  /></td >';
    htm += '<td  style="display:none"> <input type="textbox" readonly id="TotalValue_' + r + '" value=' + $('#testvalue').val() + ' /></td >';
    htm += '<td  style="display:none"> <input type="textbox" readonly id="Id_' + r + '" value=' + id + ' /></td >';
    htm += '</tr>';

    $('#tblEchoBill').append(htm);

    var totalAmount = (parseFloat($('#txtTAmount').val()) + parseFloat(amount));
    $('#txtTAmount').val(totalAmount);

    var grndTotal = (totalAmount + parseFloat($('#txtDiscountAmount').val()) + parseFloat($('#txtAdvanceAmount1').val()));
    $('#txtGrandTotal').val(grndTotal);

    $('#txtReceivedAmount').val(0);
    $('#txtTotalDue').val(grndTotal);
    $('#txtTotalDue').val($('#txtGrandTotal').val());
    originalTotalDue = parseFloat($("#txtTotalDue").val());
    calculateDiscountAndReceivedAmounts();
    $("#ddlEchoDataId").val("").trigger("change");
    $('#ddlEchoDataId').select2('focus');
    $('#ddlEchoDataId').select2('open');
    //  }

    //    },
    //    error: function (errormessage) {
    //        alert(errormessage);
    //    }
    //});
}
function AddAdvancePayment() {
    //if ($('#chkAdvancePayment').is(":checked") == true) {
    //    $('#txtAdvanceAmount1').val($('#txtAdvanceAmount').val());
    //    var grnd = parseFloat($('#txtGrandTotal').val()) + parseFloat($('#txtAdvanceAmount').val());
    //    $('#txtGrandTotal').val(grnd);
    //    $('#txtReceivedAmount,#txtTotalDue').val('0');
    //}
    //else {
    //    $('#txtAdvanceAmount1').val('0');
    //}
    var istrue = $('#chkAdvancePayment').is(':checked');
    if (istrue) {
        if ($('#txtAdvanceAmount').val() != "") {
            $('#txtAdvanceAmount1').val($('#txtAdvanceAmount').val());
            $('#txtReceivedAmount').val(0);
            $('#txtGrandTotal').val(parseFloat($('#txtTAmount').val()) - parseFloat($('#txtAdvanceAmount1').val()))
            $('#txtTotalDue').val(parseFloat($('#txtGrandTotal').val()));
        }
    } else {
        if ($('#txtAdvanceAmount').val() != "") {
            $('#txtAdvanceAmount1').val(0);
            $('#txtGrandTotal').val(parseFloat($('#txtTAmount').val()) + parseFloat($('#txtDiscountAmount').val()));
            $('#txtReceivedAmount').val(0);
            $('#txtTotalDue').val(parseFloat($('#txtGrandTotal').val()));
        }
    }
}
var cnt = 0;
function UpdateItemTable(id) {
    var value = $('#Value_' + id).val();
    $('#Row_' + id).closest("tr").remove();

    if (value == undefined || value == "" || value == null) {
        value = 0;
    }
    var totalbill = parseFloat($('#txtTotalBill').val()) - parseFloat(value);
    $('#txtTotalBill').val(totalbill);
}
var r = 0;
function setDueValue() {
    var totabill = parseFloat($('#txtTotalBill').val()) - parseFloat($('#txtTotalBill').val());
    $('#txtTotalDue').val(totabill)
}
function addDataListItem() {
    var testid = $('#ddlTest').val();
    var testname = $('#ddlTest option:selected').text();
    var testvalue = $('#txtTestValue').val();
    if (testid != 0 && testvalue != 0) {
        r++;
        var htm = '';
        htm += '<tr id=Row_' + r + '>';
        htm += '<td style="padding-left:10px;">' + testname + '</td>'
        htm += '<td style="padding-left:10px;">' + testvalue + '</td>'
        htm += '<td style="text-align:center;"><span><a href="#"><img src="/Cura/img/delete.png" onclick="UpdateItemTable(' + r + ');" alt="Delete" height="15px;" width="15px"></a></span></td>'
        htm += '<td style="display:none"><input type="textbox" readonly  id="Name_' + r + '"  value=' + testname + '  /></td>';
        htm += '<td style="display:none"><input type="textbox" readonly  id="Id_' + r + '"  value=' + testid + '  /></td>';
        htm += '<td style="display:none"><input type="textbox" readonly  id="Value_' + r + '"  value=' + testvalue + '  /></td>';
        htm += '</tr>'
        $("#tbLabBill").append(htm);

        var totalbill = parseFloat($('#txtTotalBill').val()) + parseFloat(testvalue);
        $('#txtTotalBill').val(totalbill);

        $('#ddlTest').val("0").change();
        $('#txtTestValue').val(0);

    } else {
        alert('Please select test or enter value greather than zero ...');
    }


    //  if ($('.clsEmptyTR').length > 0)
    //      $('.clsEmptyTR').remove();

    //  let selectedDataListVal = $('#ConsultancyType_1').val().split("__");
    //  let selectedDataListText = $('#ConsultancyType_1 option:selected').text();// $('#ConsultancyType_1').text().split("__");
    //  let dayBased = selectedDataListVal[2];
    //  let totalamount = $('#ConsultancyType1_1').val();
    //  if (selectedDataListVal[2] == "0") {
    //      noOfDays = 1;
    //  }

    ////  let amount = noOfDays * parseFloat(selectedDataListVal[1]);

    //  $('#tblDataListCharges tbody').append("<tr><td>" + selectedDataListText + "</td><td><input type='number' class='form-control clsChargeTxtBox' value='" + totalamount + "' /></td>" +
    //      "<td><span id='spnDelete_" + selectedDataListVal[0].replace(/\s/g, '') + "' class='delete-icon'><a href='#'><img src='/Cura/img/delete.png' onclick=\"DeleteDataListItem('spnDelete_" + selectedDataListVal[0].replace(/\s/g, '') + "');\" alt='Delete'" +
    //      "height='15px;' width='15px' ></a ></span>" + "</td></tr>");
    //  $("#ConsultancyType1_1").val('0').trigger('change');
    //  $("#ConsultancyType_1").val('0').trigger('change');

    //  CalculateTotalPayable();
}

function CalculateTotalPayable() {
    let amountDue = 0;
    $('.clsChargeTxtBox').each(function () {
        amountDue = amountDue + parseFloat($(this).val());
    });


    $("#txtTotalBill").val(amountDue);
    var totalAmount = parseFloat($("#txtTotalBill").val());
    var txtPreDue = parseFloat($("#txtPreDue").val());
    if (isNaN(totalAmount)) totalAmount = 0;
    if (isNaN(txtPreDue)) txtPreDue = 0;

    var result = totalAmount + txtPreDue;
    $("#txtTotalPayable").val(result);
}

function GetLabDetail(billnumber) {
    $.ajax({
        url: "/DashboardReception/DetailLabView",
        data: { billnumber: billnumber },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != "") {
                $('#LabBillList1').val(data.echoDataId);
                $('#LabBillId').val(data.LabBillId);
                $('#TotalAmount').val(data.TotalAmount);
                $('#ItemSaveBtnId').text("Update");
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}