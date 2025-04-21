function roundValue(value) {
    var roundedValue = Math.round(value / 100) * 100;
    return roundedValue;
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
    var quantity = parseInt($('#txtQuantity').val());
    $.ajax({
        url: urlbillecho,
        data: { id: id, quantity: quantity },
        type: "POST",
        dataType: "json",
        async: false,
        success: function (result) {
            console.log(result)
            if (result != null) {
                const qty = parseInt($('#txtQuantity').val());
                itemList.push({ Quantity: qty });

                result[0].value = roundValue(result[0].value);
                r++;
                var htm = "";
                var destinationtype = $("#ddlDestination").select2('data');
                var destination = destinationtype[0].text;
                if (destination != 'Local') {
                    htm += '<tr id=Row_' + r + '>';
                    htm += '<td style="display:none;"><input type="textbox" readonly  id="removeid" value="' + r + '"/></td >';
                    htm += '<td style="width:50px;text-align:center;">' + r + '</td >';
                    htm += '<td style="width:200px;text-align:center;">' + result[0].name + '</td >';
                    htm += '<td style="width:200px;text-align:center;">' + result[0].value + '</td >';
                    htm += '<td style="width:200px;text-align:center;">' + qty + '</td >';
                    htm += '<td  style="width:100px;text-align:center;" ><input type="textbox" class="form-control" readonly  id="Discount_' + r + '"  value=0  /></td >';
                    htm += '<td style="width:200px;text-align:center;"> ' + (result[0].value) + '</td >';
                    htm += '<td   style="width:200px;text-align:center;"> <input class="form-control" type="textbox" readonly id="TotalRecived_' + r + '" value=0 /></td >';
                    htm += '<td style="width:100px;text-align:center;"><input type="textbox" class="form-control" readonly  id="Due_' + r + '"  value=' + qty * result[0].value + '  /></td >';
                    htm += '<td style="width:200px;text-align:center;"> <span id="del" class="delete-icon" style=""><a href="#"><img src="/Cura/img/delete.png" onclick="DeleteechRecords(' + r + ');" alt="Delete" style="height:15px;width:15px" /></a></span></td >';
                    htm += '<td  style="display:none"> <input type="textbox" readonly  id="Name_' + r + '"  value=' + result[0].name + '  /></td >';
                    htm += '<td  style="display:none"> <input type="textbox" readonly  id="Value_' + r + '"  value=' + result[0].value + '  /></td >';
                    htm += '<td  style="display:none"> <input type="textbox" readonly id="TotalValue_' + r + '" value=' + result[0].value + ' /></td >';
                    htm += '<td  style="display:none"> <input type="textbox" readonly id="Id_' + r + '" value=' + result[0].id + ' /></td >';
                    htm += '</tr>';
                }
                else
                {
                    htm += '<tr id=Row_' + r + '>';
                    htm += '<td style="display:none;"><input type="textbox" readonly  id="removeid" value="' + r + '"/></td >';
                    htm += '<td style="width:50px;text-align:center;">' + r + '</td >';
                    htm += '<td style="width:200px;text-align:center;">' + result[0].name + '</td >';
                    htm += '<td style="width:200px;text-align:center;">' + result[0].minimumcharges + '</td >';
                    htm += '<td style="width:200px;text-align:center;">' + qty + '</td >';
                    htm += '<td  style="width:100px;text-align:center;" ><input type="textbox" class="form-control" readonly  id="Discount_' + r + '"  value=0  /></td >';
                    htm += '<td style="width:200px;text-align:center;"> ' + (result[0].minimumcharges) + '</td >';
                    htm += '<td   style="width:200px;text-align:center;"> <input class="form-control" type="textbox" readonly id="TotalRecived_' + r + '" value=0 /></td >';
                    htm += '<td style="width:100px;text-align:center;"><input type="textbox" class="form-control" readonly  id="Due_' + r + '"  value=' + result[0].minimumcharges + '  /></td >';
                    htm += '<td style="width:200px;text-align:center;"> <span id="del" class="delete-icon" style=""><a href="#"><img src="/Cura/img/delete.png" onclick="DeleteechRecords(' + r + ');" alt="Delete" style="height:15px;width:15px" /></a></span></td >';
                    htm += '<td  style="display:none"> <input type="textbox" readonly  id="Name_' + r + '"  value=' + result[0].name + '  /></td >';
                    htm += '<td  style="display:none"> <input type="textbox" readonly  id="Value_' + r + '"  value=' + result[0].minimumcharges + '  /></td >';
                    htm += '<td  style="display:none"> <input type="textbox" readonly id="TotalValue_' + r + '" value=' + result[0].minimumcharges + ' /></td >';
                    htm += '<td  style="display:none"> <input type="textbox" readonly id="Id_' + r + '" value=' + result[0].id + ' /></td >';
                    htm += '</tr>';

                }
                $('#tblEchoBill').append(htm);
                var totalAmount = parseFloat($('#txtTAmount').val()) + (parseFloat(result[0].value));
                $('#txtTAmount').val(totalAmount);

                var grndTotal = parseFloat(totalAmount + parseFloat($('#txtDiscountAmount').val())) - parseFloat($('#txtAdvanceAmount1').val());
                $('#txtGrandTotal').val(grndTotal);

                $('#txtTotalDue').val($('#txtGrandTotal').val());
                calculateDiscountAndReceivedAmounts();
            }

        },
        error: function (errormessage) {
            alert(errormessage);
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
//function DeleteechRecords(id) {
//    
//    var value = $('#Value_' + id).val();
//    $('#Row_' + id).closest("tr").remove();

//    if (value == undefined || value == "" || value == null) {
//        value = 0;
//    }
//    var totalAmount = parseFloat($('#txtTAmount').val()) - parseFloat(value);
//    $('#txtTAmount').val(totalAmount);

//    var grndTotal = parseFloat($('#txtGrandTotal').val()) - parseFloat(value);
//    $('#txtGrandTotal').val(grndTotal);
   
//    var rc = $('#txtReceivedAmount').val(grndTotal);
//    if (rc==0 || rc == "") {
//        rc = 0;
//    }
//    $('#txtTotalDue').val(grndTotal - parseFloat(rc));

//}

function CreateNewEchoBill() {
    
    window.location.href = url_CreateNew;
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

function ClickEchoDataName() {
    $('#EchoDataName').attr("readonly", false);
}
function SaveEchoList() {
    if ($('#EchoDataName').val() == "") {
        alert("Please enter the ListName");
        return;
    }
    $.ajax({
        url: "/AmbulanceDataList/SaveEchoList",
        data: {
            EchoDataId: $('#EchoDataId').val(),
            EchoDataName: $('#EchoDataName').val()
        },
        type: "POST",
        DataType: "json",
        success: function (result) {
            $('#EchoDataName').val("").attr("readonly", true);
            alert(result);
            window.location.reload();
            //$("#EchoDataId1").html("");
            //for (var i = 0; i < result.length; i++) {
            //    $("#EchoDataId1").append("<option value=" + result[i].echoDataId + ">" + result[i].echoDataName + "</option>");
            //}
        },
        error: function (errormessage) {

        }
    });
}

function SaveEchoListItem() {
    if ($('#EchoDataId1').val() == "") {
        alert("Please enter the ListName");
        return;
    }
    var KiloMeter = $('#TxtKM').val();
    var ChargesPerKM = $('#TxtChargesPerKM').val();
    var MinimumCharges = $('#TxtMinimumCharges').val();
    if (KiloMeter == "") {
        alert("Please enter the KiloMeter");
        $('#TxtKM').focus();
        return;
    }

    if (ChargesPerKM == "") {
        alert("Please enter the Charges Per KM.");
        $('#TxtChargesPerKM').focus();
        return;
    }
    if (MinimumCharges == "") {
        alert("Please enter the Minimum Charges.");
        $('#TxtMinimumCharges').focus();
        return;
    }
    $.ajax({
        url: "/AmbulanceDataList/SaveEchoListItem",
        //data: { EchoListId: $('#EchoDataId1').val(), EchoDataId: $('#EchoListId').val(), EchoListName: $('#EchoListName').val() },
        data: { AmbulanceDataId: $('#EchoDataId1').val(), AmbulanceListId: $('#EchoListId').val(), AmbulanceListName: $('#EchoListName').val(), KiloMeter: KiloMeter, ChargesPerKM: ChargesPerKM, MinimumCharges: MinimumCharges },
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
    $('#EchoDataId1,#EchoListId,#EchoListName').val('');
    $('#ItemSaveBtnId').text("Save");
    //window.Location = "../DataListItem/DataListItem";
    window.location.reload();

}
function UpdateEcoBillData() {   
    var listname = $("#datlstitem").val();
    var dataname = $("#dataname").val()
    var id = $('#EchoListId_').val();
    var TxtUpdtKM = $("#TxtUpdtKM").val();
    var TxtUpdt_CrgsPerKM = $("#TxtUpdt_CrgsPerKM").val();
    var TxtMinimumCharges = $("#TxtMinimumCharges").val()
    $.ajax({
        url: url_UpdateProductDetails,
        data: { EchoListId: id, EchoListName: listname, EchoDataName: dataname, KiloMeter: TxtUpdtKM, ChargesPerKM: TxtUpdt_CrgsPerKM, MinimumCharges: TxtMinimumCharges },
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
function UpdateEcoData(id, AmbulanceDataId) {
    $('#EchoListId').val(id);
    $('#EchoDataId1').val(AmbulanceDataId).trigger('change'); 
    $('#TxtChargesPerKM').val($('#EchoChargesPerKM_' + id).val());
    $('#TxtMinimumCharges').val($('#EchoMinimumCharges_' + id).val());
}
function GetEchoListName(EchoListId) {
    $.ajax({
        url: "/EchoDataList/GetEchoListName",
        data: { EchoListId: EchoListId },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != "") {
                $('#EchoDataId1').val(data.EchoDataId);
                $('#EchoListId').val(data.EchoListId);
                $('#EchoListName').val(data.EchoListName);  
                $('#TxtKM').val(data.KiloMeter);
                $('#TxtChargesPerKM').val(data.KiloMeter);
                $('#ItemSaveBtnId').text("Update");
            }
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
function AddAdvancePayment() {
    if ($('#chkAdvancePayment').is(":checked") == true) {
        $('#txtAdvanceAmount1').val($('#txtAdvanceAmount').val());
        var grnd = parseFloat($('#txtGrandTotal').val()) + parseFloat($('#txtAdvanceAmount').val());
        $('#txtGrandTotal').val(grnd);
        $('#txtReceivedAmount,#txtTotalDue').val('0');
    }
    else
        $('#txtAdvanceAmount1').val('0');

}
function localcharges() {
    if ($('#chkLocalCharges').is(":checked") == true) {
        //$('#txtAdvanceAmount1').val($('#txtAdvanceAmount').val());
        //var grnd = parseFloat($('#txtGrandTotal').val()) + parseFloat($('#txtAdvanceAmount').val());
        //$('#txtGrandTotal').val(grnd);
        //$('#txtReceivedAmount,#txtTotalDue').val('0');
    }
    else
        $('#txtAdvanceAmount1').val('0');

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
    //var dept = $('#ddlDeptId').val();
    //if (dept == 0) {
    //    alert("Please select department!!");
    //    return;
    //}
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
            obj.EchoDataId = $('#Id_' + i).val();
            obj.Amount = $('#Value_' + i).val();
            obj.DiscountAmount = parseFloat($('#Discount_' + i).val());
            obj.DueAmount = parseFloat($('#Due_' + i).val());
            obj.ReceivedAmount = parseFloat($('#TotalRecived_' + i).val());
            obj.Quantity = itemList[i - 1].Quantity;
            EchoBillItems.push(obj);
        }
        console.log(obj)
    }
    console.log(EchoBillItems)
    AdvanceSummary = {
        "AdvanceAmount": $('#txtAdvanceAmount1').val(),
        "PharmacyAmount": $('#txtGrandTotal').val(),
    }
    var model = {
        "PatientRegistrationId": patientRegistrationId,
        "PatientName": $('#txtPatientName').val(),
        "TotalAmount": $('#txtTAmount').val(),
        "CardNo": $('#CardNo').val(),
        "Age": $('#age').val(),
        "Sex": $('#Sex').val(),
        "Address": $('#Address').val(),
        "DiscountAmount": $('#txtDiscountAmount').val(),
        "GrandTotal": $('#txtGrandTotal').val(),
        "ReceivedAmount": $('#txtReceivedAmount').val(),
        "DueAmount": $('#txtTotalDue').val(),
        "AmbulanceBillItems": EchoBillItems,
        "AdvanceSummary": AdvanceSummary,
        "PharmacySaleId": $('#PharmacySaleId').val(),
        //"DepartmentId": dept,
        "IsAdvancePayment": $('#chkAdvancePayment').is(':checked'),
        PaymentMode: $('#ddlPaymentMode option:selected').val(),
        AmbulanceBillId: $('#hdnEcgId').val(),
        "Destination": $('#txtdestination').val()

    }

    if (istrue) {
        model = {
            "PatientRegistrationId": patientRegistrationId,
            "PatientName": $('#txtPatientName').val(),
            "CardNo": $('#CardNo').val(),
            "Age": $('#age').val(),
            "Sex": $('#Sex').val(),
            "Address": $('#Address').val(),
            "TotalAmount": $('#txtTAmount').val(),
            "DiscountAmount": $('#txtDiscountAmount').val(),
            "GrandTotal": $('#txtGrandTotal').val(),
            "ReceivedAmount": $('#txtReceivedAmount').val(),
            "DueAmount": $('#txtTotalDue').val(),
            "AmbulanceBillItems": EchoBillItems,
            "AdvanceSummary": AdvanceSummary,
            "PharmacySaleId": $('#PharmacySaleId').val(),
            //"DepartmentId": dept,
            "IsAdvancePayment": $('#chkAdvancePayment').is(':checked'),
            PaymentMode: $('#ddlPaymentMode option:selected').val(),
            AmbulanceBillId: $('#hdnEcgId').val(),
            "NonHospiatalPatient": $('#NonHospiatalPatient').is(':checked'),
            "Doctor": $('#ddlDoctor option:selected').text(),
            "DepartmentId": $('#ddlDepartment option:selected').val(),
            "PatientCategory": $('#NonPatientCalegory option:selected').val(),
            "PhoneNumber": $('#txtPhoneNumber').val(),
            "Destination": $('#txtdestination').val()

        }
    }
    console.log(model)
    $.ajax({
        url: "/AmbulanceData/SaveData",
        data: model,
        type: "POST",
        dataType: "json",
        success: function (data) {
            alert(data.message);
            $("#txtecgBillId").val(data.ambulanceBillId);
            // window.location.href = "/AmbulanceData/PrintBillReport?id=" + data.ambulanceBillId + "&createdBy=" + $("#useName").val();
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
                //if (data.AdvanceSummary != null || data.AdvanceSummary != undefined) {
                //    var a = data.advanceSummary == null || data.advanceSummary == undefined ? 0 : data.advanceSummary.advanceAmount
                //    $("#xAdvanceAmount").val(data.patientRegistration.advanceAmount);
                //    $("#xAdvancePayment").val(a);
                //    var chk = document.getElementsByName("xAdvancePayment");
                //    if (parse.parseFloat(data.advanceSummary[0].advanceAmount) != 0) {
                //        chk.checked = true;
                //    }
                //}
                if (data.ambulanceBill != null || data.ambulanceBill != undefined) {
                    //$("#_txtTotalDue").val(data.echoBill.dueAmount);
                    var a = data.advanceSummary == null || data.advanceSummary == undefined ? 0 : data.advanceSummary.advanceAmount
                    $("#_txtTAmount").val(data.ambulanceBill.totalAmount);
                    $("#_txtDiscountAmount").val(data.ambulanceBill.discountAmount);
                    $("#_txtAdvanceAmount1").val(a);
                    $("#_txtTotalDue").val(data.ambulanceBill.grandTotalAmount);
                    $("#_txtGrandTotal").val(data.ambulanceBill.grandTotalAmount)
                    $('#_txtReceivedAmount').val(data.ambulanceBill.receivedAmount);
                    var isAdv = data.ambulanceBill.isAdvancePayment
                    if (isAdv) {
                        $("#chkAdvancePayment").prop("checked", true)
                        $('#_txtAdvanceAmount1').val(data.patientRegistration.advanceAmount);
                    }
                }
                if (data.ambulaceBIllItem != null || data.ambulaceBIllItem != undefined) {
                    r = 0;
                    $('#tblEchoBill1').html("");
                    for (var i = 0; i < data.ambulaceBIllItem.length; i++) {
                        var xrayBIllItemId = data.ambulaceBIllItem[i].ambulanceBillItemId;
                        var xrayBillId = data.ambulaceBIllItem[i].ambulanceBillId
                        var EchoDataId = data.ambulaceBIllItem[i].ambulanceDataId;
                        var Amount = data.ambulaceBIllItem[i].amount;

                        r++;
                        var htm = "";
                        htm += '<tr id="Billing_ItemRow_' + r + '">';
                        htm += '<td style="display:none;"><input type="number" readonly id="XrayBillItemId_' + r + '"  value=' + xrayBIllItemId + ' /></td>';
                        htm += '<td style="display:none;"><input type="number" readonly id="XrayBillId_"  value=' + xrayBillId + ' /></td>';
                        htm += '<td style="padding-left:5px;"><input class="form-control" readonly type="text" readonly id="XrayBillItemId_' + r + '"  value=' + r + ' /></td>';
                        htm += '<td style="padding-left:5px;"><select id="ddlEcho_' + r + '" class="form-control" onclick="UpdateFeids(' + r + ');" ></select></td>';
                        htm += '<td style="padding-left:5px;"><input class="form-control" type="text" readonly id="Values_' + r + '"  value=' + Amount + ' /></td>';
                        htm += '<td style="padding-left:5px;"><input class="form-control" type="text" readonly id="TotalAmount_' + r + '"  value=' + Amount + ' /></td>';
                        htm += '</tr>';
                        $('#tblEchoBill1').append(htm);

                        $.each(data.ddlCEcho, function (key, value) {
                            $("#ddlEcho_" + r).append($("<option></option>").val(value.ambulanceDataId).html(value.ambulanceDataName));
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
            url: "/AmbulanceData/SaveReturnData",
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
function GetPrint(id, createdBy) {
    if (id != 0) {
        //window.open("/EchoBillData/GenerateReportEchoBill" + "?id=" + id , '_blank');
        window.open("/AmbulanceData/PrintBillReport?id=" + id + "&createdBy=" + createdBy);
    }
}
function PayReturn(id,amount) {
    $('#exampleModal1').modal('show');
    //var amt = $('#TotalAmt_' + id).val();
    $('#EchTotalAmt').val(amount);
    $('#EchoBillID_').val(id);
}
function SaveEditXrayBilling() {
    
    if ($('#_txtReceivedAmount').val() == "" || $('#_txtReceivedAmount').val() == 0 || $('#_txtReceivedAmount').val() == undefined) {
        $('#Error').css('display', 'block');

        return;
    }
    var obj = {};
    var XrayBillItems = [];
    for (var i = 1; i <= r; i++) {
        obj = {};
        obj.XrayBillItemId = $('#XrayBillItemId_' + i).val();
        obj.XrayBillId = $('#XrayBillId_').val();
        obj.XrayDataId = $('#ddlEcho_' + i).val();
        obj.Amount = $('#Values_' + i).val();
        XrayBillItems.push(obj);
    }

    AdvanceSummary = {
        //"AdvanceAmount": $('#txtAdvanceAmount1').val(),
        "PharmacyAmount": $('#_txtGrandTotal').val(),
    }
    var model = {
        "XrayBillId": $('#XrayBillId_').val(),
        "DueAmount": $('#_txtTotalDue').val(),
        "TotalAmount": $('#_txtTAmount').val(),
        "DiscountAmount": $('#_txtDiscountAmount').val(),
        "GrandTotal": $('#_txtGrandTotal').val(),
        "ReceivedAmount": $('#_txtReceivedAmount').val(),
        "XrayBillItems": XrayBillItems,
        "AdvanceSummary": AdvanceSummary,
    }

    $.ajax({
        url: "/AmbulanceData/EditSonoBilling/",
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

function UpdateFeids(r) {
    
    var xrayDataIt = $("#ddlEcho_" + r).val()
    var XrayBillId = $("#XrayBillId_").val();
    $.ajax({
        url: url_getvaluesformName,
        data: { id: xrayDataIt, Billid: XrayBillId },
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
                //$("#_txtTAmount").val(total);
                //var a = total + parseFloat($("#_txtDiscountAmount").val()) + parseFloat($("#_txtAdvanceAmount1").val());
                //$("#_txtGrandTotal").val(a);
                //var rec = parseFloat($('#_txtReceivedAmount').val());
                //var gnd = parseFloat($('#_txtGrandTotal').val());
                //$('#_txtTotalDue').val(gnd - rec);
            } else {

            }
        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });
}
function DueAmountCalculation() {

    var grnd = $('#txtGrandTotal').val();
    var updateDueAmount = $('#txtReceivedAmount').val();
    if (updateDueAmount == "") {
        $('#txtTotalDue').val(grnd);
        return;
    }
    var due = parseFloat(grnd) - parseFloat(updateDueAmount)
    $('#txtTotalDue').val(due);
}

function SaveEditEchoBilling() {
    let ReceivedAmount = $('#_txtReceivedAmount').val();
    if (typeof ReceivedAmount == undefined || ReceivedAmount == '' || ReceivedAmount == '0') {
        alert("Please enter the received amount!");
    }
    else {
        var count = 0;
        var EchoDataIt = $("#ddlEcho_" + r).val()
        var EchoBillId = $("#EchoBillId_").val();
        $.ajax({
            url: url_getvaluesformName,
            data: { id: EchoDataIt, Billid: EchoBillId },
            type: "POST",
            dataType: "json",
            success: function (data) {
                if (data != null) {
                    count = parseFloat(data);
                }
            },
        });

        var obj = {};
        var EchoBillItems = [];
        for (var i = 1; i <= r; i++) {
            obj = {};
            obj.EchoBillItemId = $('#EchoBillItemId_' + i).val();
            obj.EchoBillId = $('#EchoBillId_').val();
            obj.EchoDataId = $('#ddlEcho_' + i).val();
            obj.Amount = $('#Values_' + i).val();
            EchoBillItems.push(obj);
        }

        AdvanceSummary = {
            //"AdvanceAmount": $('#txtAdvanceAmount1').val(),
            "PharmacyAmount": $('#_txtGrandTotal').val(),
        }
        var model = {
            "EchoBillId": $('#EchoBillId_').val(),
            "DueAmount": $('#_txtTotalDue').val(),
            "TotalAmount": $('#_txtTAmount').val(),
            "DiscountAmount": $('#_txtDiscountAmount').val(),
            "GrandTotal": $('#_txtGrandTotal').val(),
            "ReceivedAmount": $('#_txtReceivedAmount').val(),
            "EchoBillItems": EchoBillItems,
            "AdvanceSummary": AdvanceSummary,
        }

        $.ajax({
            url: "/EchoBillData/EditEchoBilling",
            data: model,
            type: "POST",
            dataType: "json",
            success: function (data) {
                alert(data);
                ClearFailds();
            },
            error: function (errormessage) {
                //alert(errormessage.responseText);
            }
        });
    }
}
function RedirectToIndex() {
    window.location.href = url_ManageEchoBill;
}
function ClearFailds() {
    $('#_txtTotalDue').val('');
    $('#_txtTAmount').val('');
    $('#_txtDiscountAmount').val('');
    $('#_txtGrandTotal').val('');
    $('#_txtReceivedAmount').val('');
}
function DueAmountCalculation_() {
    if ($('#_txtReceivedAmount').val() != "") {
        $('#_txtTotalDue').val(parseFloat($('#_txtGrandTotal').val()) - parseFloat($('#_txtReceivedAmount').val()));
    }
}
//function DueAmountCalculation() {
//    if ($("#txtReceivedAmount").val() != '') {
//        $("#txtTotalDue").val(parseFloat($("#txtGrandTotal").val()) - parseFloat($("#txtReceivedAmount").val()));
//    }
//}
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
function CreateAmbulanceEchoBill() {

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