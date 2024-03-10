$(document).ready(function () {
    LoadAdvanceTransactions(0);
    GetBedCharges(0);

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
    let noOfDays = $('#txtNoOfDays').val();
    if (selectedDataListVal[2] == "0") {
        noOfDays = 1;
    }

    let amount = noOfDays * parseFloat(selectedDataListVal[1]);
    
    $('#tblDataListCharges tbody').append("<tr><td>" + selectedDataListVal[0] + "</td><td><input type='number' class='form-control clsChargeTxtBox' value='" + amount + "' /></td>" +
        "<td><span id='spnDelete_" + selectedDataListVal[0].replace(/\s/g, '') + "' class='delete-icon'><a href='#'><img src='/Cura/img/delete.png' onclick=\"DeleteDataListItem('spnDelete_" + selectedDataListVal[0].replace(/\s/g, '') + "');\" alt='Delete'" +
        "height='15px;' width='15px' ></a ></span>" + "</td></tr>");
    $("#ddlDataListItem").val('0').trigger('change');

    CalculatePayment();
}

function DeleteDataListItem(element) {
    $('#' + element).closest('tr').remove();
}

function CalculatePayment() {
    let amountDue = 0;
    let advancePaid = parseFloat($('#hdnTotalAdvance').val());
    $('.clsCharge').each(function () {
        amountDue = amountDue + parseFloat($(this).text());
    });

    $('.clsChargeTxtBox').each(function () {
        amountDue = amountDue + parseFloat($(this).val());
    });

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
    let patientRegistrationId = $('#txtPatientRegistrationId').val();
    if (typeof patientRegistrationId == undefined || patientRegistrationId == '' || patientRegistrationId == '0') {
        alert("Please select a patient!");
    }
    else {
        let bedInfo = [];
        let advanceInfo = [];
        let dataList = [];

        $('#tblBedCharges tr').each(function () {
            if ($(this).find('td').length > 0) {
                item = {};
                item["building"] = $(this).find("td:nth-child(1)").text();
                item["room"] = $(this).find("td:nth-child(2)").text();
                item["bed"] = $(this).find("td:nth-child(3)").text();
                item["admittedOn"] = $(this).find("td:nth-child(4)").text();
                item["dischargedOn"] = $(this).find("td:nth-child(5)").text();
                item["cost"] = $(this).find("td:nth-child(6)").text();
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
                dataList.push(item);
            }
        });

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
                ReceiveAmount: $('#txtReceivedAmount').val()
            },
            type: "POST",
            success: function (data) {               
                if (data.success == "true") {
                    window.location.href = "/AdmitPatient/PrintPatientBillingSummary?id=" + data.invoice;
                   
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