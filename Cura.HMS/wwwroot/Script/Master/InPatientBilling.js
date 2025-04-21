var IsAdmin = false;
$(document).ready(function () {
    //LoadAdvanceTransactions(0);
    //GetBedCharges(0);

    $('#btnDummy').on('click', function () {
        LoadPatientDetails($('#txtPatientRegistrationId').val());
        GetBedCharges($('#txtPatientRegistrationId').val());
        LoadAdvanceTransactions($('#txtPatientRegistrationId').val());
    });

    $('#PrintPreview').on('click', function (e) {
        e.preventDefault();
        PrintPreview($(this).attr('href'));
        //let url = $(this).attr('href');
        //let regId = $('#txtPatientRegistrationId').val();
        //window.location.href = url + "?id=" + regId;
    });

    $('#PrintSummary').on('click', function (e) {
        e.preventDefault();
        PrintPreview($(this).attr('href'));
        //let url = $(this).attr('href');
        //let regId = $('#txtPatientRegistrationId').val();
        //window.location.href = url + "?id=" + regId;
    });

    $('#tblDataListCharges').on('change', '.clsChargeTxtBox', function () {
        CalculatePayment();
    });
});

function PrintPreview(url) {
    let regId = $('#txtPatientRegistrationId').val();
    if (regId == '' || regId == '0') {
        alert("Please select a patient!");
    }
    else {
        window.location.href = url + "?id=" + regId;
    }
}

function LoadAdvanceTransactions(patientRegistrationId) {
    debugger
    $.ajax({
        url: "/AdmitPatient/GetAdvanceByPatientRegistrationId",
        data: { patientRegistrationId: patientRegistrationId },
        type: "POST",
        success: function (result) {
            $('#divBillingAdvance').html(result);
            CalculatePayment();
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}

function GetBedCharges(patientRegistrationId) {
    $.ajax({
        url: "/AdmitPatient/GetPatientBedDatByPatientRegistrationId",
        data: { patientRegistrationId: patientRegistrationId },
        type: "POST",
        success: function (result) {
            $('#divBedCharges').html(result);
            CalculatePayment();
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}

function LoadPatientDetails(patientRegistrationId) {
    $.ajax({
        url: "/AdmitPatient/GetPatientInfo",
        data: { patientRegistrationId: patientRegistrationId },
        type: "POST",
        success: function (data) {
            if (data != null) {
                let today = new Date();
                let yyyy = today.getFullYear();
                let mm = today.getMonth() + 1; // Months start at 0!
                let dd = today.getDate();

                if (dd < 10) dd = '0' + dd;
                if (mm < 10) mm = '0' + mm;

                let formattedToday = mm + '/' + dd + '/' + yyyy + ' ' + today.getHours().toString().padStart(2, '0') + ":" +
                    today.getMinutes().toString().padStart(2, '0') + ":" + today.getSeconds().toString().padStart(2, '0');

                $('#txtAge').val(data.age);
                $('#txtSex').val(data.sex);
                $('#txtAddress').val(data.address);
                $('#txtCompany').val(data.institution);
                $('#txtInsuranceProvider').val(data.companyName);
                $('#txtPolicyNumber').val(data.policyNumber);
                $('#txtDischargedOn').val(formattedToday);
                $('#txtNoOfDays').val(data.noOfDays);
            }
            else {
                alert("Invalid data!");
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}

function addDataListItem() {
    if ($('.clsEmptyTR').length > 0)
        $('.clsEmptyTR').remove();

    let selectedDataListVal = $('#ddlDataListItem').val().split("__");
    let dayBased = selectedDataListVal[2];
    let noOfDays = parseFloat(selectedDataListVal[2]);
    if (selectedDataListVal[2] == "0") {
        noOfDays = 1;
    }
    let amount = noOfDays * parseFloat(selectedDataListVal[1]);
    amount = amount * parseInt($("#txtquantity").val());
    var readonly = IsAdmin ? "" : "readonly='readonly'";
    $('#tblDataListCharges tbody').append("<tr><td>" + selectedDataListVal[0] + "</td><td><input oninput='CalculatePayment()' type='text' " + readonly + " class='form-control clsChargeTxtBox' value='" + amount + "' /></td><td><input type='text' readonly='readonly' class='form-control ' value='" + $("#txtquantity").val() + "' /></td>" +
        "<td><span id='spnDelete_" + selectedDataListVal[0].replace(/\s/g, '') + "' class='delete-icon'><a href='#'><img src='/Cura/img/delete.png' onclick=\"DeleteDataListItem('spnDelete_" + selectedDataListVal[0].replace(/\s/g, '') + "');\" alt='Delete'" +
        "height='15px;' width='15px' ></a ></span>" + "</td></tr>");
    $("#ddlDataListItem").val('0').trigger('change');
    $("#txtquantity").val(1);
    CalculatePayment();
}


function DeleteDataListItem(element) {
    $('#' + element).closest('tr').remove();
    CalculatePayment();
}

function CalculatePayment() {
    debugger
    let amountDue = 0;
    let advancePaid = 0;
    
    if ($('#hdnTotalAdvance').val() == undefined || !$("#chkAdvancedBilling").is(":checked")) {
        advancePaid = 0;
    } else {
        advancePaid = parseFloat($('#hdnTotalAdvance').val());
    }
    $('.clsCharge').each(function () {
        debugger
        amountDue = amountDue + parseFloat($(this).text());
    });
    $('.clsdrCharge').each(function () {
        debugger
        amountDue = amountDue + parseFloat($(this).text());
    });

    $('.clsnrCharge').each(function () {
        debugger
        amountDue = amountDue + parseFloat($(this).text());
    });

    $('.clsChargeTxtBox').each(function () {
        amountDue = amountDue + parseFloat($(this).val());
    });
    amountDue = amountDue + parseFloat($('#footerTotalCharge input').val()) + parseFloat($('#footerTotalDoctoreCharge input').val()) + parseFloat($('#footerTotalNurshingCharge input').val());
    $('#txtTotalCharge').val(amountDue);
    $('#txtTotalAdvance').val(advancePaid);
    if (advancePaid > amountDue) {
        $('#txtTotalDue').val(advancePaid - amountDue);
        $('#lblAmountDue').text('Total Refund Due: ');
    }
    else {
        $('#txtTotalDue').val(amountDue - advancePaid);
        $('#lblAmountDue').text('Total Amount Due: ');
    }
}

function SaveBilling() {
    debugger
    let patientRegistrationId = $('#txtPatientRegistrationId').val();
    if (typeof patientRegistrationId == undefined || patientRegistrationId == '' || patientRegistrationId == '0') {
        alert("Please select a patient!");
    }
    else {
        let bedInfo = [];
        let advanceInfo = [];
        let dataList = [];

        $('#tblBedTransfers tr').each(function () {
            if ($(this).find('td').length > 0) {
                item = {};
                item["room"] = $(this).find("td:nth-child(1)").text();
                item["bed"] = $(this).find("td:nth-child(2)").text();
                item["admittedOn"] = $(this).find("td:nth-child(3)").text();
                item["dischargedOn"] = $(this).find("td:nth-child(4)").text();
                item["transferOn"] = $(this).find("td:nth-child(5)").text();
                item["totalHours"] = $(this).find("td:nth-child(6)").text();
                item["totalDays"] = $(this).find("td:nth-child(7)").text();
                item["cost"] = $(this).find("td:nth-child(8)").text();
                bedInfo.push(item);
            }
        });

        $('#tblAdvance tr').each(function () {
            if ($(this).find('td').length > 0) {
                item = {};
                item["amount"] = $(this).find("td:nth-child(1)").text();
                item["paidOn"] = $(this).find("td:nth-child(2)").text();
                advanceInfo.push(item);
            }
        });


        $('#tblDataListCharges tr').each(function () {
            if ($(this).find('td').length > 0) {
                item = {};
                item["item"] = $(this).find("td:nth-child(1)").text();
                item["amount"] = $(this).find("td:nth-child(2)").find('input').val();
                item["qty"] = $(this).find("td:nth-child(3)").find('input').val();
                // Calculate baseAmt as amount divided by Qty
                var amount = parseFloat(item["amount"]);
                var Qty = parseFloat(item["qty"]);
                item["baseAmt"] = (isNaN(amount) || isNaN(Qty)) ? "" : (amount / Qty).toFixed(2);
                dataList.push(item);
            }
        });
        console.log(advanceInfo, bedInfo)
        $.ajax({
            url: "/AdmitPatient/SaveBilling",
            data: {
                PatientRegistrationId: patientRegistrationId, PatientName: $('#txtPatientName').val(),
                CardNo: $('#CardNo').val(), Age: $('#txtAge').val(),
                Sex: $('#txtSex').val(), Address: $('#txtAddress').val(), Company: $('#txtCompany').val(),
                Insurance: $('#txtInsuranceProvider').val(), PolicyNumber: $('#txtPolicyNumber').val(),
                DischargedOn: $('#txtDischargedOn').val(), BedInfo: JSON.stringify(bedInfo),
                AdvanceInfo: JSON.stringify(advanceInfo), DataList: JSON.stringify(dataList),
                TotalCharges: $('#txtTotalCharge').val(), TotalAdvancePaid: $('#txtTotalAdvance').val(),
                TotalAmountDue: $('#txtTotalDue').val(),
                PatientType: $('#txtPatientType').val(),
                ReceiveAmount: $('#txtReceivedAmount').val(),
                PaymentMode: $('#txtpaymentmode').val(),
                ReturnAmount: $('#txtReturnAmount').val(),
                DiscountAmount: $('#txtDiscount').val(),
                IsAdvancedAmountAdjust: $("#chkAdvancedBilling").is(":checked"),
                IsDischargedOn: $("#chkdischarge").is(":checked"),
                DepartmentId: $('#ddlDeptId').val(),
                DoctorId: $('#ddlDoctorid').val()
            },
            type: "POST",
            success: function (data) {
                if (data.success == "true") {
                    window.location.href = "/AdmitPatient/BillPrint?id=" + data.invoice;

                }
                else {
                    alert("Unable to save billing as the following error occurred: " + data.reason);
                }

            },
            error: function (errormessage) {
                //alert(errormessage.responseText);
            }
        });
    }
}
function getdoctorName(deptid) {
   // var deptid = $('#ddlDeptId option:selected').text();
    $.ajax({
        url: "/AdmitPatient/GetDoctorNameById",
        data: { "Id": deptid },
        type: "GET",
        async: false,
        success: function (data) {
            console.log(data)
            $('#ddlDoctor').val(data.name);
            $('#ddlDoctorid').val(data.id);
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}