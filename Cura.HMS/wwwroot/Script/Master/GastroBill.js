

function ClickGastroDataName() {
    $('#GastroDataName').attr("readonly", false);
}
function SaveGastroList() {
    debugger;
    var s = $('#GastroDataName').val();

    console.log(s);

    if ($('#GastroDataName').val() == "") {
        alert("Please enter the ListName");
        return;
    }
    $.ajax({
        url: "/GastroBillDataList/SaveGastroList",
        data: { GastroDataId: $('#GastroDataId').val(), GastroDataName: s },
        type: "POST",
        dataType: "json",
        success: function (result) {

            $('#MortuaryDataName').val("").attr("readonly", true);
            alert(result);

        },
        error: function (errormessage) {

        }
    });
}
function SaveGastroListItem() {
    if ($('#GastroDataId1').val() == "") {
        alert("Please enter the ListName");
        return;
    }

    $.ajax({
        url: "/GastroBillDataList/SaveGastroListItem",
        data: { GastroDataId: $('#GastroDataId1').val(), GastroListId: $('#GastroListId').val(), GastroListName: $('#GastroListName').val() },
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
function UpdateGastroData(id) {
    //
    $('#exampleModal').modal('show');
    var a = $('#EchoDataName_' + id).val();
    var b = $('#EchoListName_' + id).val();
    $('#EchoListId_').val(id);
    $('#datlstitem').val(a);
    $('#dataname').val(b);
}
function DeleteRecords(id) {

    var confirmation = confirm("Are you sure you want to delete this record?");


    if (confirmation) {
        $.ajax({
            url: url_GetProductDetails,
            data: { id: id },
            //type: "POST",
            dataType: "json",
            async: false,
            success: function (result) {
                alert(result);
                window.location.reload();
            },
            error: function (errormessage) {
                alert(errormessage);
            }
        });
    }
}
function ClickXrayDataName() {
    $('#GastroDataName').attr("readonly", false);
}
function CreateNewGastroBill() {
    window.location.href = url_CreateNew;
}

var cnt = 0;
var r = 0; var itemList = [];
function addEchoBillItems() {
    debugger;
    var id = $('#ddlEchoDataId').val();
    if (parseInt($('#txtQuantity').val()) <= 0) {
        alert("Please enter Qty");
        return;
    }
    $.ajax({
        url: urlbillecho,
        data: { id: id },
        type: "POST",
        dataType: "json",
        async: false,
        success: function (result) {
            if (result != null) {
                const qty = parseInt($('#txtQuantity').val());
                r++;
                itemList.push({ Quantity: qty });
                var htm = "";
                htm += '<tr id=Row_' + r + '>';
                htm += '<td style="display:none;"><input type="textbox" readonly  id="removeid" value="' + r + '"/></td >';
                htm += '<td style="width:50px;text-align:center;">' + r + '</td >';
                htm += '<td style="width:200px;text-align:center;">' + result[0].name + '</td >';
                htm += '<td style="width:200px;text-align:center;">' + result[0].value + '</td >';
                htm += '<td style="width:200px;text-align:center;">' + qty + '</td >';
                htm += '<td  style="width:100px;text-align:center;" ><input type="textbox" class="form-control" readonly  id="Discount_' + r + '"  value=0  /></td >';
                htm += '<td style="width:200px;text-align:center;"> ' + (qty * result[0].value) + '</td >';
                htm += '<td   style="width:200px;text-align:center;"> <input class="form-control" type="textbox" readonly id="TotalRecived_' + r + '" value=0 /></td >';
                htm += '<td style="width:100px;text-align:center;"><input type="textbox" class="form-control" readonly  id="Due_' + r + '"  value=' + qty * result[0].value + '  /></td >';

                htm += '<td style="width:200px;text-align:center;"> <span id="del" class="delete-icon" style=""><a href="#"><img src="/Cura/img/delete.png" onclick="DeleteechRecords(' + r + ');" alt="Delete" style="height:15px;width:15px" /></a></span></td >';
                htm += '<td  style="display:none"> <input type="textbox" readonly  id="Name_' + r + '"  value=' + result[0].name + '  /></td >';
                htm += '<td  style="display:none"> <input type="textbox" readonly  id="Value_' + r + '"  value=' + result[0].value + '  /></td >';
                htm += '<td  style="display:none"> <input type="textbox" readonly id="TotalValue_' + r + '" value=' + result[0].value + ' /></td >';
                htm += '<td  style="display:none"> <input type="textbox" readonly id="Id_' + r + '" value=' + result[0].id + ' /></td >';
                htm += '</tr>';

                $('#tblEchoBill').append(htm);

                var totalAmount = parseFloat($('#txtTAmount').val()) + (parseFloat(result[0].value) * qty);
                $('#txtTAmount').val(totalAmount);

                var grndTotal = parseFloat(totalAmount + parseFloat($('#txtDiscountAmount').val())) - parseFloat($('#txtAdvanceAmount1').val());
                $('#txtGrandTotal').val(grndTotal);

                $('#txtTotalDue').val($('#txtGrandTotal').val());
                calculateDiscountAndReceivedAmounts();
            }

        },
        error: function (errormessage) {
            console.log(errormessage);
        }
    });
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

    var totalAmount = sumTableColumn('#tblEchoBill tr', 6);

    // Initialize remaining discount for each iteration
    var remainingDiscount = totalDiscount;

    $('#tblEchoBill tr').each(function () {
        var $row = $(this);
        var itemAmount = parseNumericValue($row.find('td:eq(6)').text());
        var discountAmount = Math.min(remainingDiscount, itemAmount); // Apply discount to current item

        // Update discount input field
        $row.find('td:eq(5) input').val(discountAmount.toFixed(2));

        // Calculate the discounted amount for the current item
        var discountedAmount = itemAmount - discountAmount;

        // Calculate due amount for the current item
        var calculatedDueAmount = Math.max(0, discountedAmount);

        // Settle received amount against the due amount
        var settledAmount = Math.min(remainingReceivedAmount, calculatedDueAmount);
        $row.find('td:eq(7) input').val(settledAmount.toFixed(2));
        $row.find('td:eq(8) input').val((calculatedDueAmount - settledAmount).toFixed(2));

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
function SaveBilling() {

    let patientRegistrationId = $('#txtPatientRegistrationId').val();
    var istrue = $('#NonHospiatalPatient').is(':checked');
    if (!istrue) {
        if (typeof patientRegistrationId == undefined || patientRegistrationId == '' || patientRegistrationId == '0') {
            alert("Please select a patient!");
            return false;
        }
    }

    var inPatient = $('#txtPatientType').val();

    if (inPatient == 0 && !istrue) {
        alert("Please select patient type!");
        return;
    }
    var obj = {};
    var EchoBillItems = [];
    for (var i = 1; i <= r; i++) {
        obj = {};
        if ($('#Id_' + i).val() != undefined) {

            obj.GastroDataId = $('#Id_' + i).val();
            obj.Amount = $('#Value_' + i).val();
            obj.DiscountAmount = parseFloat($('#Discount_' + i).val());
            obj.DueAmount = parseFloat($('#Due_' + i).val());
            obj.ReceivedAmount = parseFloat($('#TotalRecived_' + i).val());
            obj.Quantity = itemList[i - 1].Quantity;
            EchoBillItems.push(obj);
        }
    }
    AdvanceSummary = {
        "AdvanceAmount": $('#txtAdvanceAmount1').val(),
        "PharmacyAmount": $('#txtGrandTotal').val(),
    }


    var model = {
        "PatientRegistrationId": patientRegistrationId,
        "PatientName": $('#txtPatientName').val(),
        "CardNo": $('#CardNo').val(),
        "Age": $('#txtAge').val(),
        "Sex": $('#txtSex').val(),
        "Address": $('#txtAddress').val(),
        "Company": $('#txtCompany').val(),
        "Insurance": $('#txtInsuranceProvider').val(),
        "PolicyNumber": $('#txtPolicyNumber').val(),
        "TotalAmount": $('#txtTAmount').val(),
        "DiscountAmount": $('#txtDiscountAmount').val(),
        "GrandTotal": $('#txtGrandTotal').val(),
        "ReceivedAmount": $('#txtReceivedAmount').val(),
        "DueAmount": $('#txtTotalDue').val(),
        "GastroBillItems": EchoBillItems,
        "AdvanceSummary": AdvanceSummary,
        "InPatient": $('#txtPatientType').val() == "InPatient" ? true : false,
        "IsAdvancePayment": $('#chkAdvancePayment').is(':checked'),
        "NonHospiatalPatient": $('#NonHospiatalPatient').is(':checked'),
        PaymentMode: $('#ddlPaymentMode option:selected').val(),
        GastroBillId: $('#hdnXrayId').val()

    }

    if (istrue) {
        model = {
            "PatientRegistrationId": patientRegistrationId,
            "PatientName": $('#txtPatientName').val(),
            "CardNo": $('#CardNo').val(),
            "Age": $('#age').val(),
            "Sex": $('#Sex').val(),
            "Address": $('#txtAddress').val(),
            "Company": $('#txtCompany').val(),
            "Insurance": $('#txtInsuranceProvider').val(),
            "PolicyNumber": $('#txtPolicyNumber').val(),
            "TotalAmount": $('#txtTAmount').val(),
            "DiscountAmount": $('#txtDiscountAmount').val(),
            "GrandTotal": $('#txtGrandTotal').val(),
            "ReceivedAmount": $('#txtReceivedAmount').val(),
            "DueAmount": $('#txtTotalDue').val(),
            "GastroBillId ": $('#hdnXrayId').val(),
            "AdvanceSummary": AdvanceSummary,
            "InPatient": $('#txtPatientType').val() == "InPatient" ? true : false,
            "IsAdvancePayment": $('#chkAdvancePayment').is(':checked'),
            "NonHospiatalPatient": $('#NonHospiatalPatient').is(':checked'),
            PaymentMode: $('#ddlPaymentMode option:selected').val(),

            "Doctor": $('#ddlDoctor option:selected').text(),
            "DepartmentId": $('#ddlDepartment option:selected').val(),
            "PatientCategory": $('#NonPatientCalegory option:selected').val(),
            "PhoneNumber": $('#txtPhoneNumber').val(),

        }
    }

    $.ajax({
        url: "/GastroBillData/SaveData",
        data: model,
        type: "POST",
        dataType: "json",
        success: function (data) {
            console.log(data);
            alert(data.message);
            $("#txtecgBillId").val(data.gastroBillId);
        },
        error: function (errormessage) {
        }
    });


}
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

    var totalAmount = sumTableColumn('#tblEchoBill tr', 6);

    // Initialize remaining discount for each iteration
    var remainingDiscount = totalDiscount;

    $('#tblEchoBill tr').each(function () {
        var $row = $(this);
        var itemAmount = parseNumericValue($row.find('td:eq(6)').text());
        var discountAmount = Math.min(remainingDiscount, itemAmount); // Apply discount to current item

        // Update discount input field
        $row.find('td:eq(5) input').val(discountAmount.toFixed(2));

        // Calculate the discounted amount for the current item
        var discountedAmount = itemAmount - discountAmount;

        // Calculate due amount for the current item
        var calculatedDueAmount = Math.max(0, discountedAmount);

        // Settle received amount against the due amount
        var settledAmount = Math.min(remainingReceivedAmount, calculatedDueAmount);
        $row.find('td:eq(7) input').val(settledAmount.toFixed(2));
        $row.find('td:eq(8) input').val((calculatedDueAmount - settledAmount).toFixed(2));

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
    var r = 0;
    if ($('#txtReceivedAmount').val() == '' || $('#txtReceivedAmount').val() == undefined) {
        r = 0;
    } else {
        r = parseFloat($('#txtReceivedAmount').val());
    }
    $('#txtTotalDue').val(grndTotal - r);

}
function DueAmountCalculation() {

    var advAmt = parseFloat($('#txtAdvanceAmount1').val());
    var recAmt = parseFloat($('#txtReceivedAmount').val());

    var A = parseFloat($('#txtGrandTotal').val());
    var B = parseFloat($('#txtReceivedAmount').val());

    $('#txtTotalDue').val(parseFloat(A) - parseFloat(B));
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
            url: "/XrayBillData/SaveReturnData",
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
function PayReturn(id, amount) {
    $('#exampleModal1').modal('show');
    //var amt = $('#TotalAmt_' + id).val();
    $('#EchTotalAmt').val(amount);
    $('#EchoBillID_').val(id);
}
function GetPrint(id, createdBy) {
    if (id != 0) {
        window.open("/GastroBillData/PrintBillReport?id=" + id + "&createdBy=" + createdBy);
    }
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
            }
        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });
    $('#exampleModal').model('toggle');
}
function Showdata() {
    $('#exampleModal').modal('show');
    $.ajax({
        url: urlGetdata,
        data: { pageno: "1" },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != "") {

                var htm = "";
                $('#tbodyBilecho').html("");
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
                    $('#tbodyBilecho').append(htm);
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
function Searchbyword() {
    var re = $("#txtSearch").val();
    $.ajax({
        url: urlGetdata,
        data: { name: re },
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
function DeleteRecords(id) {

    var confirmation = confirm("Are you sure you want to delete this record?");


    if (confirmation) {
        $.ajax({
            url: url_GetProductDetails,
            data: { id: id },
            //type: "POST",
            dataType: "json",
            async: false,
            success: function (result) {
                alert(result);
                window.location.reload();
            },
            error: function (errormessage) {
                alert(errormessage);
            }
        });
    }
}

