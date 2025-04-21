function ClickPhysiotherapyDataName() {
    $('#PhysiotherapyDataName').attr("readonly", false);
}
function SavePhysiotherapyList() {
    if ($('#PhysiotherapyDataName').val() == "") {
        alert("Please enter the ListName");
        return;
    }
    $.ajax({
        url: "/PhysiotherapyBillDataList/SavePhysiotherapyList",
        data: { PhysiotherapyDataId: $('#PhysiotherapyDataId').val(), PhysiotherapyDataName: $('#PhysiotherapyDataName').val() },
        type: "POST",
        dataType: "json",
        success: function (result) {

            $('#PhysiotherapyDataName').val("").attr("readonly", true);
            alert(result);

        },
        error: function (errormessage) {

        }
    });
}
function UpdatePhysiotherapyBillData() {
    var listname = $("#datlstitem").val();
    var dataname = $("#dataname").val();
    var id = $('#EchoListId_').val();
    $.ajax({
        url: url_UpdateProductDetails,
        data: { EchoListId: id, EchoListName: listname, EchoDataName: dataname },
        type: "POST",
        dataType: "json",
        success: function (data) {
            alert(data);
            window.location.reload();
        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });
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
            obj.refundItem = $('#chk_' + i).is(':checked');
            obj.PhysiotherapyDataId = $('#Id_' + i).val();
            obj.Amount = $('#TotalValue_' + i).val();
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
        "PhysiotherapyBillId": $('#hdnEcgId').val(),
        "PatientName": $('#txtPatientName').val(),
        "CardNo": $('#CardNo').val(),
        "Age": $('#txtAge').val(),
        "Sex": $('#txtSex').val(),
        "Address": $('#txtAddress').val(),
        "Company": $('#txtCompany').val(),
        "Insurance": $('#txtInsuranceProvider').val(),
        "PolicyNumber": $('#txtPolicyNumber').val(),
        //"BillNo": $('#txtBillNo').val(),
        "TotalAmount": $('#txtTAmount').val(),
        "DiscountAmount": $('#txtDiscountAmount').val(),
        "GrandTotal": $('#txtGrandTotal').val(),
        "ReceivedAmount": $('#txtReceivedAmount').val(),
        "DueAmount": $('#txtTotalDue').val(),
        "PhysiotherapyBillItems": EchoBillItems,
        "AdvanceSummary": AdvanceSummary,
        "InPatient": $('#txtPatientType').val() == "InPatient" ? true : false,
        PaymentMode: $('#ddlPaymentMode option:selected').val(),
        "IsAdvancePayment": $('#chkAdvancePayment').is(':checked'),
       
    }

    if (istrue) {
        model = {

            "PatientRegistrationId": patientRegistrationId,
            "PatientName": $('#txtPatientName').val(),
            "PhysiotherapyBillId": $('#hdnEcgId').val(),
            "CardNo": $('#CardNo').val(),
            "Age": $('#age').val(),
            "Sex": $('#Sex').val(),
            "Address": $('#txtAddress').val(),
            "Company": $('#txtCompany').val(),
            "Insurance": $('#txtInsuranceProvider').val(),
            "PolicyNumber": $('#txtPolicyNumber').val(),
            //"BillNo": $('#txtBillNo').val(),
            "TotalAmount": $('#txtTAmount').val(),
            "DiscountAmount": $('#txtDiscountAmount').val(),
            "GrandTotal": $('#txtGrandTotal').val(),
            "ReceivedAmount": $('#txtReceivedAmount').val(),
            "DueAmount": $('#txtTotalDue').val(),
            "PhysiotherapyBillItems": EchoBillItems,
            "AdvanceSummary": AdvanceSummary,
            "InPatient": $('#txtPatientType').val() == "InPatient" ? true : false,
            //"DepartmentId": dept,
            "IsAdvancePayment": $('#chkAdvancePayment').is(':checked'),
           // PhysiotherapyBillId: $('#hdnPhysiotherapyId').val(),
            "Doctor": $('#ddlDoctor option:selected').text(),
            "DepartmentId": $('#ddlDepartment option:selected').val(),
            "PatientCategory": $('#NonPatientCalegory option:selected').val(),
            "PhoneNumber": $('#txtPhoneNumber').val(),
            PaymentMode: $('#ddlPaymentMode option:selected').val(),
            "NonHospiatalPatient": $('#NonHospiatalPatient').is(':checked'),
        }
    }
    console.log(model)
    $.ajax({
        url: "/PhysiotherapyBillData/SaveData",
        data: model,
        type: "POST",
        dataType: "json",
        success: function (data) {
            alert(data.message);
            $("#txtecgBillId").val(data.physiotherapyBillId);
            //window.location.href = "/PhysiotherapyBillData/PrintBillReport?id=" + data.physiotherapyBillId + "&createdBy=" + $("#useName").val();
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
   
}

function UpdateValues() {

    var istrue = $('#chkAdvancePayment').is(':checked');
    if (istrue) {
        if ($('#txtAdvanceAmount').val() != "") {
            $('#txtAdvanceAmount1').val($('#txtAdvanceAmount').val());
            // $('#txtGrandTotal').val(parseFloat($('#txtGrandTotal').val()) + parseFloat($('#txtAdvanceAmount1').val()))
            //if ($('#txtReceivedAmount').val() != "") {
            //    $('#txtReceivedAmount').val(parseFloat($('#txtReceivedAmount').val()) + parseFloat($('#txtAdvanceAmount1').val()))
            //}
            $('#txtReceivedAmount').val(0);
            //$('#txtTotalDue').val(parseFloat($('#txtGrandTotal').val()) + parseFloat($('#txtTotalDue').val()))
            $('#txtGrandTotal').val(parseFloat($('#txtTAmount').val()) - parseFloat($('#txtAdvanceAmount1').val()))
            $('#txtTotalDue').val(parseFloat($('#txtGrandTotal').val()));
        }
    } else {
        if ($('#txtAdvanceAmount').val() != "") {
            $('#txtAdvanceAmount1').val(0);
            $('#txtGrandTotal').val(parseFloat($('#txtTAmount').val()) + parseFloat($('#txtDiscountAmount').val()));
            //if ($('#txtReceivedAmount').val() != "") {
            //    $('#txtReceivedAmount').val(parseFloat($('#txtReceivedAmount').val()) - parseFloat($('#txtAdvanceAmount1').val()))
            //}
            //if ($('#txtReceivedAmount').val() == 0) {
            $('#txtReceivedAmount').val(0);
            //}
            $('#txtTotalDue').val(parseFloat($('#txtGrandTotal').val()));
            //$('#txtAdvanceAmount1').val(parseFloat($('#txtAdvanceAmount1').val()) - parseFloat($('#txtAdvanceAmount').val()))
            //$('#txtTAmount').val(parseFloat($('#txtTAmount').val()) - parseFloat($('#txtAdvanceAmount').val()))
        }
    }
}
var cnt = 0;
var r = 0;
var itemList = [];

function addEchoBillItems() {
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
                itemList.push({ Quantity: qty });
                r++;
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
                htm += '<td  style="display:none"> <input type="textbox" readonly id="TotalValue_' + r + '" value=' + qty * result[0].value + ' /></td >';
                htm += '<td  style="display:none"> <input type="textbox" readonly id="Id_' + r + '" value=' + result[0].id + ' /></td >';
                htm += '</tr>';

                $('#tblEchoBill').append(htm);

                var totalAmount = parseFloat($('#txtTAmount').val()) + (parseFloat(result[0].value) * qty);
                $('#txtTAmount').val(totalAmount);

                var grndTotal = parseFloat(totalAmount + parseFloat($('#txtDiscountAmount').val())) - parseFloat($('#txtAdvanceAmount1').val());
                $('#txtGrandTotal').val(grndTotal);

                $('#txtTotalDue').val($('#txtGrandTotal').val());
                calculateDiscountAndReceivedAmountsPhysiotherapy();
                $("#ddlEchoDataId").val("").trigger("change");
                $('#ddlEchoDataId').select2('focus');
                $('#ddlEchoDataId').select2('open');
            }

        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });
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

function sumTableColumn(selector, index) {
    var sum = 0;
    $(selector).each(function () {
        var value = parseFloat($(this).find('td').eq(index).text());
        sum += isNaN(value) ? 0 : value;
    });
    return sum;
}
function calculateDiscountAndReceivedAmountsPhysiotherapy() {
    debugger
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

function SaveReturnAmount() {
    var totalamt = $('#EchTotalAmt').val();
    var Returnamt = $('#EchReturnAmt').val();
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
            url: "/PhysiotherapyBillData/SaveReturnData",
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
    $('#EchTotalAmt').val(amount);
    $('#EchoBillID_').val(id);
}
//function GetPrint(id, createdBy) {
//    if (id != 0) {
//        //window.open("/EchoBillData/GenerateReportEchoBill" + "?id=" + id , '_blank');
//        window.open("/PhysiotherapyBillData/PrintBillReport?id=" + id + "&createdBy=" + createdBy);
//    }
//}
function GetPrint(id, createdBy, ishospital) {
    if (id != 0) {
        //window.open("/EchoBillData/GenerateReportEchoBill" + "?id=" + id , '_blank');
        window.open("/XrayBillData/PrintBillReport?id=" + id + "&NonHospiatalPatient=" + ishospital + "&createdBy=" + createdBy);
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



function GetEditPhysiotherapyBill(id) {
    $("#exampleModal").modal("show");
    $.ajax({
        url: url_EditEchoBill,
        data: { id: id },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != null) {
                if (data.patientRegistration != null || data.patientRegistration != undefined) {
                    $("#EchoPatientName").val(data.patientRegistration.name);
                    $("#EchoCardNo").val(data.patientRegistration.cardNo);
                    $("#EchotxtAge").val(data.patientRegistration.age);
                    $("#EchotxtSex").val(data.patientRegistration.sex);
                    $("#EchotxtAddress").val(data.patientRegistration.address);
                    $("#EchotxtInsuranceProvider").val(data.patientRegistration.institution);
                    $("#EchotxtPolicyNumber").val(data.patientRegistration.policyNumber);
                    $("#EchotxtCompany").val(data.patientRegistration.company);

                    $("#EchotxtPatientType").val(data.patientRegistration.inPatient);
                    //$("#EchotxtDischargedOn")val(data.patientRegistration[0].cardNo);
                }
                if (data.department != null || data.department != undefined) {
                    $("#EchoddlDeptId").val(data.department.deptName);
                    $("#EchotxtDoctor").val(data.department.doctorName);
                }
                if (data.AdvanceSummary != null || data.AdvanceSummary != undefined) {
                    $("#EchotxtAdvanceAmount").val(data.AdvanceSummary.advanceAmount);
                    $("#EchochkAdvancePayment").val(data.patientRegistration.inPatient);
                    var chk = document.getElementsByName("EchochkAdvancePayment");
                    if (parse.parseFloat(data.AdvanceSummary[0].advanceAmount) != 0) {
                        chk.checked = true;
                    }
                }
                if (data.echoBill != null || data.echoBill != undefined) {
                    //$("#_txtTotalDue").val(data.echoBill.dueAmount);
                    $("#_txtTAmount").val(data.echoBill.totalAmount);
                    $("#_txtDiscountAmount").val(data.echoBill.discountAmount);
                    $("#_txtAdvanceAmount1").val(data.advanceSummary.advanceAmount);
                    //$("#_txtReceivedAmount").val(data.echoBill.receivedAmount);
                    $("#_txtGrandTotal").val(data.echoBill.grandTotalAmount)
                }
                if (data.echoBIllItem != null || data.echoBIllItem != undefined) {
                    r = 0;
                    $('#tblEchoBill1').html("");
                    for (var i = 0; i < data.echoBIllItem.length; i++) {
                        var EchoBillItemId = data.echoBIllItem[i].echoBillItemId;
                        var EchoBillId = data.echoBIllItem[i].echoBillId
                        var EchoDataId = data.echoBIllItem[i].echoDataId;
                        var Amount = data.echoBIllItem[i].amount;

                        r++;
                        var htm = "";
                        htm += '<tr id="Billing_ItemRow_' + r + '">';
                        htm += '<td style="display:none;"><input type="number" readonly id="EchoBillItemId_' + r + '"  value=' + EchoBillItemId + ' /></td>';
                        htm += '<td style="display:none;"><input type="number" readonly id="EchoBillId_"  value=' + EchoBillId + ' /></td>';
                        htm += '<td style="padding-left:5px;"><input class="form-control" readonly type="text" readonly id="EchoBillItemId_' + r + '"  value=' + r + ' /></td>';
                        htm += '<td style="padding-left:5px;"><select id="ddlEcho_' + r + '" class="form-control" onclick="UpdateFeids(' + r + ');" ></select></td>';
                        htm += '<td style="padding-left:5px;"><input class="form-control" type="text" readonly id="Values_' + r + '"  value=' + Amount + ' /></td>';
                        htm += '<td style="padding-left:5px;"><input class="form-control" type="text" readonly id="TotalAmount_' + r + '"  value=' + Amount + ' /></td>';
                        htm += '</tr>';
                        $('#tblEchoBill1').append(htm);

                        $.each(data.ddlCEcho, function (key, value) {
                            $("#ddlEcho_" + r).append($("<option></option>").val(value.echoDataId).html(value.echoDataName));
                        });

                        $("#ddlEcho_" + r + " option[value='" + EchoDataId + "']").prop("selected", true);

                    }

                }
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}

function SavePhysiotherapyListItem() {
    if ($('#PhysiotherapyDataId1').val() == "") {
        alert("Please enter the ListName");
        return;
    }

    $.ajax({
        url: "/PhysiotherapyBillDataList/SavePhysiotherapyListItem",
        data: { PhysiotherapyDataId: $('#PhysiotherapyDataId1').val(), PhysiotherapyListId: $('#PhysiotherapyListId').val(), PhysiotherapyListName: $('#PhysiotherapyListName').val() },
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
    $('#PhysiotherapyDataId1,#PhysiotherapyListId,#PhysiotherapyListName').val('');
    $('#ItemSaveBtnId').text("Save");
    //window.Location = "../DataListItem/DataListItem";
    window.location.reload();

}
function UpdatePhysiotherapyData(id) {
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
function GetPhysiotherapyListName(PhysiotherapyListId) {
    $.ajax({
        url: "/PhysiotherapyBillListItem/GetPhysiotherapyListName",
        data: { PhysiotherapyListId: PhysiotherapyListId },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != "") {
                $('#PhysiotherapyDataId1').val(data.PhysiotherapyDataId);
                $('#PhysiotherapyListId').val(data.PhysiotherapyListId);
                $('#PhysiotherapyListName').val(data.PhysiotherapyListName);
                $('#ItemSaveBtnId').text("Update");
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}
function GetEditEchhoBill(id) {
    $("#exampleModal").modal("show");
    $.ajax({
        url: url_EditEchoBill,
        data: { id: id },
        type: "POST",
        dataType: "json",
        success: function (data) {

            if (data != null) {
                if (data.patientRegistration != null || data.patientRegistration != undefined) {
                    $("#EchoName").val(data.patientRegistration.name);
                    $("#EchoCardNo").val(data.patientRegistration.cardNo);
                    $("#EchotxtAge").val(data.patientRegistration.age);
                    $("#EchotxtSex").val(data.patientRegistration.sex);
                    $("#EchotxtAddress").val(data.patientRegistration.address);
                    $("#EchotxtInsuranceProvider").val(data.patientRegistration.insuranceProvider);
                    $("#EchotxtPolicyNumber").val(data.patientRegistration.policyNumber);
                    $("#EchotxtCompany").val(data.patientRegistration.company);
                    $("#EchotxCalegory").val(data.patientRegistration.patientCategory);
                    $("#EchotxtPatientType").val(data.patientRegistration.patientType);
                    $("#EchotxtADVAmount").val(data.patientRegistration.advanceAmount);
                }
                if (data.department != null || data.department != undefined) {
                    $("#EchotxDEPT").val(data.department.deptName);
                    $("#EchotxtDoctor").val(data.department.doctorName);
                }
                if (data.AdvanceSummary != null || data.AdvanceSummary != undefined) {
                    var a = data.advanceSummary == null || data.advanceSummary == undefined ? 0 : data.advanceSummary.advanceAmount
                    $("#xAdvanceAmount").val(data.patientRegistration.advanceAmount);
                    $("#xAdvancePayment").val(a);
                    //var chk = document.getElementsByName("xAdvancePayment");
                    //if (parse.parseFloat(data.advanceSummary[0].advanceAmount) != 0) {
                    //    chk.checked = true;
                    //}
                }
                if (data.PhysiotherapyBill != null || data.PhysiotherapyBill != undefined) {
                    //$("#_txtTotalDue").val(data.echoBill.dueAmount);
                    var a = data.advanceSummary == null || data.advanceSummary == undefined ? 0 : data.advanceSummary.advanceAmount
                    $("#_txtTAmount").val(data.PhysiotherapyBill.totalAmount);
                    $("#_txtDiscountAmount").val(data.PhysiotherapyBill.discountAmount);
                    $("#_txtAdvanceAmount1").val(a);
                    $("#_txtTotalDue").val(data.PhysiotherapyBill.dueAmount);
                    $("#_txtGrandTotal").val(data.PhysiotherapyBill.grandTotalAmount)
                    $('#_txtReceivedAmount').val(data.PhysiotherapyBill.receivedAmount);
                    var isAdv = data.PhysiotherapyBill.isAdvancePayment
                    if (isAdv) {
                        $("#chkAdvancePayment").prop("checked", true)
                        $('#_txtAdvanceAmount1').val(data.patientRegistration.advanceAmount);
                    }
                }
                if (data.PhysiotherapyBIllItem != null || data.PhysiotherapyBIllItem != undefined) {
                    r = 0;
                    $('#tblEchoBill1').html("");
                    for (var i = 0; i < data.PhysiotherapyBIllItem.length; i++) {
                        var PhysiotherapyBIllItemId = data.PhysiotherapyBIllItem[i].PhysiotherapyBillItemId;
                        var PhysiotherapyBillId = data.PhysiotherapyBIllItem[i].PhysiotherapyBillId
                        var EchoDataId = data.PhysiotherapyBIllItem[i].PhysiotherapyDataId;
                        var Amount = data.PhysiotherapyBIllItem[i].amount;

                        r++;
                        var htm = "";
                        htm += '<tr id="Billing_ItemRow_' + r + '">';
                        htm += '<td style="display:none;"><input type="number" readonly id="PhysiotherapyBillItemId_' + r + '"  value=' + PhysiotherapyBIllItemId + ' /></td>';
                        htm += '<td style="display:none;"><input type="number" readonly id="PhysiotherapyBillId_"  value=' + PhysiotherapyBillId + ' /></td>';
                        htm += '<td style="padding-left:5px;"><input class="form-control" readonly type="text" readonly id="PhysiotherapyBillItemId_' + r + '"  value=' + r + ' /></td>';
                        htm += '<td style="padding-left:5px;"><select id="ddlEcho_' + r + '" class="form-control" onclick="UpdateFeids(' + r + ');" ></select></td>';
                        htm += '<td style="padding-left:5px;"><input class="form-control" type="text" readonly id="Values_' + r + '"  value=' + Amount + ' /></td>';
                        htm += '<td style="padding-left:5px;"><input class="form-control" type="text" readonly id="TotalAmount_' + r + '"  value=' + Amount + ' /></td>';
                        htm += '</tr>';
                        $('#tblEchoBill1').append(htm);

                        $.each(data.ddlCEcho, function (key, value) {
                            $("#ddlEcho_" + r).append($("<option></option>").val(value.PhysiotherapyDataId).html(value.PhysiotherapyDataName));
                        });

                        $("#ddlEcho_" + r + " option[value='" + EchoDataId + "']").prop("selected", true);

                    }

                }
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}
function SaveEditPhysiotherapyBilling() {

    if ($('#_txtReceivedAmount').val() == "" || $('#_txtReceivedAmount').val() == 0 || $('#_txtReceivedAmount').val() == undefined) {
        $('#Error').css('display', 'block');

        return;
    }
    var obj = {};
    var PhysiotherapyBillItems = [];
    for (var i = 1; i <= r; i++) {
        obj = {};
        obj.PhysiotherapyBillItemId = $('#PhysiotherapyBillItemId_' + i).val();
        obj.PhysiotherapyBillId = $('#PhysiotherapyBillId_').val();
        obj.PhysiotherapyDataId = $('#ddlEcho_' + i).val();
        obj.Amount = $('#Values_' + i).val();
        PhysiotherapyBillItems.push(obj);
    }

    AdvanceSummary = {
        //"AdvanceAmount": $('#txtAdvanceAmount1').val(),
        "PharmacyAmount": $('#_txtGrandTotal').val(),
    }
    var model = {
        "PhysiotherapyBillId": $('#PhysiotherapyBillId_').val(),
        "DueAmount": $('#_txtTotalDue').val(),
        "TotalAmount": $('#_txtTAmount').val(),
        "DiscountAmount": $('#_txtDiscountAmount').val(),
        "GrandTotal": $('#_txtGrandTotal').val(),
        "ReceivedAmount": $('#_txtReceivedAmount').val(),
        "PhysiotherapyBillItems": PhysiotherapyBillItems,
        "AdvanceSummary": AdvanceSummary,
    }

    $.ajax({
        url: "/PhysiotherapyBillData/EditPhysiotherapyBilling/",
        data: model,
        type: "POST",
        dataType: "json",
        success: function (data) {
            alert(data);
            ClearFailds();
            $('#exampleModal').modal('hide');
            window.location.reload();
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}
function ClearFailds() {
    $('#_txtTotalDue').val('');
    $('#_txtTAmount').val('');
    $('#_txtDiscountAmount').val('');
    $('#_txtGrandTotal').val('');
    $('#_txtReceivedAmount').val('');
    $('#Error').css('display', 'none');
}
function UpdateFeids(r) {

    var PhysiotherapyDataIt = $("#ddlEcho_" + r).val()
    var PhysiotherapyBillId = $("#PhysiotherapyBillId_").val();
    $.ajax({
        url: url_getvaluesformName,
        data: { id: PhysiotherapyDataIt, Billid: PhysiotherapyBillId },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != null) {
                var temp = data.split(',');

                $("#Values_" + r).val(temp[1]);
                $("#TotalAmount_" + r).val(temp[1]);

                var total = 0;
                var dis = 0;
                var addAmount = 0;
                var receive = 0;
                var grndTotal = 0;

                for (var i = 1; i <= temp[0]; i++) {
                    total = total + parseFloat($("#Values_" + i).val())
                }

                var grand = parseFloat(total) - parseFloat($('#_txtAdvanceAmount1').val())
                $('#_txtTAmount').val(total);
                $('#_txtGrandTotal').val(grand);
                $('#_txtTotalDue').val(grand);
            } else {

            }
        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });
}
function DueAmountCalculation_() {

    var recAmt = parseFloat($('#_txtReceivedAmount').val());

    $('#_txtTotalDue').val(parseFloat($('#_txtGrandTotal').val()) - recAmt);
}
//function SaveEditEchoBilling() {
//    let ReceivedAmount = $('#_txtReceivedAmount').val();
//    if (typeof ReceivedAmount == undefined || ReceivedAmount == '' || ReceivedAmount == '0') {
//        alert("Please enter the received amount!");
//    }
//    else {
//        var count = 0;
//        var EchoDataIt = $("#ddlEcho_" + r).val()
//        var EchoBillId = $("#EchoBillId_").val();
//        $.ajax({
//            url: url_getvaluesformName,
//            data: { id: EchoDataIt, Billid: EchoBillId },
//            type: "POST",
//            dataType: "json",
//            success: function (data) {
//                if (data != null) {
//                    count = parseFloat(data);
//                }
//            },
//        });

//        var obj = {};
//        var EchoBillItems = [];
//        for (var i = 1; i <= r; i++) {
//            obj = {};
//            obj.EchoBillItemId = $('#EchoBillItemId_' + i).val();
//            obj.EchoBillId = $('#EchoBillId_').val();
//            obj.EchoDataId = $('#ddlEcho_' + i).val();
//            obj.Amount = $('#Values_' + i).val();
//            EchoBillItems.push(obj);
//        }

//        AdvanceSummary = {
//            //"AdvanceAmount": $('#txtAdvanceAmount1').val(),
//            "PharmacyAmount": $('#_txtGrandTotal').val(),
//        }
//        var model = {
//            "EchoBillId": $('#EchoBillId_').val(),
//            "DueAmount": $('#_txtTotalDue').val(),
//            "TotalAmount": $('#_txtTAmount').val(),
//            "DiscountAmount": $('#_txtDiscountAmount').val(),
//            "GrandTotal": $('#_txtGrandTotal').val(),
//            "ReceivedAmount": $('#_txtReceivedAmount').val(),
//            "EchoBillItems": EchoBillItems,
//            "AdvanceSummary": AdvanceSummary,
//        }

//        $.ajax({
//            url: "/PhysiotherapyBillData/EditPhysiotherapyBilling",
//            data: model,
//            type: "POST",
//            dataType: "json",
//            success: function (data) {
//                alert(data);
//                ClearFailds();
//            },
//            error: function (errormessage) {
//                //alert(errormessage.responseText);
//            }
//        });
//    }
//}

function CreateNewPhysiotherapyBill() {

    window.location.href = url_CreateNew;
}
var selectedTotal = 0;
$(document).on('change', '.bill-checkbox', function () {
    var checkbox = $(this);
    var row = checkbox.closest('tr');
    var quantity = parseFloat(row.find('td:eq(6)').text()) || 0;
    var lineTotal = quantity;
    if (checkbox.is(':checked')) {
        selectedTotal += lineTotal;
        var TAmount = $("#txtTAmount").val();
        var ReceivedAmount = $("#txtReceivedAmount").val();
        $("#txtTAmount").val(parseFloat(TAmount) - parseFloat(lineTotal));
        $("#txtReceivedAmount").val(parseFloat(ReceivedAmount) - parseFloat(lineTotal));
    } else {
        selectedTotal -= lineTotal;
        var TAmount = $("#txtTAmount").val();
        var ReceivedAmount = $("#txtReceivedAmount").val();
        $("#txtTAmount").val(parseFloat(TAmount) + parseFloat(lineTotal));
        $("#txtReceivedAmount").val(parseFloat(ReceivedAmount) + parseFloat(lineTotal));
    }

});
