var pharmacySale = {} || pharmacySale;
pharmacySale.medicineTable = [];
pharmacySale.isReturnMedicine = false;
pharmacySale.isBillNumber = false;
pharmacySale.PatientDepartmentId = 0;
pharmacySale.ConsultedDoctor = '';
pharmacySale.ConsultedDoctorId = 0;
pharmacySale.patientRegistrationId = 0;
pharmacySale.patientRegistrationNumber = 0;
pharmacySale.billSaved = false;
function CreateNew() {
    window.location.href = url_CreateNew;
}

window.onload = function () {
    $("#CardNo").focus();
}

$(document).ready(function () {

    $("#CardNo").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: "/HospitalVisit/PatientCardNo",
                type: "POST",
                dataType: "json",
                data: { Prefix: request.term },
                success: function (data) {
                    response($.map(data, function (item) {
                        return { label: item, value: item };
                    }))

                }
            })

        },
        autoFill: true,
        select: function (event, ui) {
            clearCalculationFields();
            pharmacySale.medicineTable = [];
            $.ajax({
                url: "/PharmacySale/GetPatientDetailsByCardNo/",
                data: { cardNo: ui.item.value },
                type: "GET",
                async: false,
                success: function (response) {
                    if (response != null && response.patientInfo != undefined && response.patientInfo != null) {
                        var result = response.patientInfo;
                        $('#txtPatientName').val(result.name);
                        $('#txtAge').val(result.age);
                        $('#txtSex').val(result.sex);
                        $('#txtAddress').val(result.address);
                        $('#txtCompany').val(result.company);
                        $('#txtInsuranceProvider').val(result.insuranceProvider);
                        $('#txtPolicyNumber').val(result.policyNumber);
                        $('#ddlPatientCalegory').val(result.patientCategory);
                        $('#txtAdvanceAmount').val(result.advAmount);
                        $('#txtPatientType').val(result.patientType);
                        $('#txtPatientType').val(result.patientType);
                        $('#txtNoOfDays').val(result.totalDays);
                        $('#txtPatientRegistrationId').val(result.patientRegistrationId);
                        $('#txtlastVisit').val(result.lastVisit);
                        pharmacySale.patientRegistrationId = result.patientRegistrationId;
                        pharmacySale.patientRegistrationNumber = $('#CardNo').val();
                        if (result.departmentId != undefined && result.departmentId != null) {
                            $("#ddlDeptId").val(result.departmentId).select2();
                            pharmacySale.PatientDepartmentId = result.departmentId;
                        }

                        if (result.doctor != undefined && result.doctor != null) {
                            $("#ddlDoctor").val(result.doctor).attr('doctor-id', result.doctorId);
                            pharmacySale.ConsultedDoctor = result.doctor;
                            pharmacySale.ConsultedDoctorId = result.doctorId;
                        }

                        $('#ddlDeptId').select2('focus');
                        $('#ddlDeptId').select2('open');

                    }
                    else {
                        $('#txtPatientName').val('');
                        $('#txtAge').val('');
                        $('#txtSex').val('');
                        $('#txtAddress').val('');
                        $('#txtCompany').val('');
                        $('#txtInsuranceProvider').val('');
                        $('#txtPolicyNumber').val('');
                        $('#ddlPatientCalegory').val('');
                        $('#txtAdvanceAmount').val('');
                        $('#txtPatientType').val('');
                        $('#txtPatientType').val('');
                        $('#txtNoOfDays').val('');
                        $('#txtPatientRegistrationId').val('');
                        $('#txtlastVisit').val('');
                        $("#ddlDeptId").val('0').select2();
                        $("#ddlDoctor").val('').attr('doctor-id', '');
                        pharmacySale.ConsultedDoctor = '';
                        pharmacySale.patientRegistrationId = 0;
                        pharmacySale.PatientDepartmentId = 0;
                        pharmacySale.isReturnMedicine = false;
                        pharmacySale.isBillNumber = false;
                        pharmacySale.patientRegistrationNumber = '';
                        alert('Patient details not found.');
                    }
                    if (response != null && response.billDetails != undefined && response.billDetails != null) {
                        var bill = response.billDetails;

                        $('#ddlBillNo')
                            .find('option')
                            .remove()
                            .end();
                        $('#ddlBillNo').append($("<option></option>").attr("value", "").text('---Select Bill No ---'));
                        $.each(bill, function (i, value) {

                            $('#ddlBillNo').append($("<option></option>").attr("value", value.pharmacySaleId).text(value.billNo));
                        });
                    }

                },
                error: function (errormessage) {
                    alert(errormessage);
                }
            });
        }
    });
    
})

function SaleRetrnOnclick() {

    pharmacySale.isReturnMedicine = $("#chkIsSaleRetrn").prop('checked');
    if (pharmacySale.isReturnMedicine == true)
        $('#ddlBillNo').prop("disabled", false);
    else {
        $('#ddlBillNo').prop("disabled", true);
        $('#ddlBillNo').val('').select2();
        clearFields();
        //clearPatientDetails();

    }
}

function clearFields() {
    $("#ddlstoreId").trigger('change');
    $("#ddlDeptId").val(pharmacySale.PatientDepartmentId).select2();
    $("#ddlDoctor").val(pharmacySale.ConsultedDoctor).attr('doctor-id', pharmacySale.ConsultedDoctorId);
    clearCalculationFields();

}
function clearCalculationFields() {
    $("#tblProductList tbody").html('');
    $("#txtTotalCharge").val('0');
    $("#txtGSTAmount").val('0');
    $("#txtDiscountAmount").val('0');
    $("#txtGrandTotal").val('0');
    $("#txtAdvanceAmount1").val('0');
    $("#txtReceivedAmount").val('0');
    $("#txtTotalDue").val('0');
}
function GetDepartmentDetails() {
    var billNo = $('#ddlBillNo').val();
    var patientRegistrationId = $('#txtPatientRegistrationId').val();

    $.ajax({
        url: url_GetDoctorDetailsByBillNo,
        data: { billNo: billNo, patientRegistrationId: patientRegistrationId },
        type: "GET",
        async: false,
        success: function (result) {
            $('#ddlDeptId').val(result);
        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });
    getdoctorName();
}

function udate() {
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
            url: url_PharmacySaleLoadTable,
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                //data.ParameterName = parameterValue;
                return JSON.stringify(data);
            }
        },
        columns: [

            { data: "srno" },
            { data: "patientName" },
            { data: "uhid" },
            { data: "billno" },
            { data: "dept" },
            { data: "doctor" },
            {
                data: "pharmacySaleId",
                render: function (data, type, row) {
                    if (isAdmin == "true") {
                        var html = `<div class="container" style="width:150px;">`;
                        html += `<div class="row">`;
                        html += `<span onclick="GetEditPO(${data})"><img src="/Cura/img/edit.png" alt="print" width="20px;"></span>&nbsp`;
                        html += '<a href="#" class="print-icon" onclick="GetPrint(' + row.pharmacySaleId + ',' + row.isReturn + ')"><img src="/Cura/img/print.svg" alt="View Image" height="15px;"></a></span>&nbsp&nbsp';
                        return html;
                    }
                    else {

                        var html = `<div class="container" style="width:150px;">`;
                        html += `<div class="row">`;
                        var IsPremssion = permissions.filter(x => x.SubModuleName == 'Billing' && x.ModuleName == 'Pharmacy');
                        var edit = IsPremssion.length == 0 ? false : (IsPremssion[0].Edit ? true : false);
                        var prit = IsPremssion.length == 0 ? false : (IsPremssion[0].View ? true : false);
                        if (edit) {
                            html += `<span onclick="GetEditPO(${data})"><img src="/Cura/img/edit.png" alt="print" width="20px;"></span>&nbsp`;
                        }
                        if (prit) {
                            html += '<span class="print-icon" onclick="GetPrint(' + row.pharmacySaleId + ',' + row.isReturn + ')"><img src="/Cura/img/print.svg" alt="View Image" height="15px;"></a></span>&nbsp&nbsp';
                        }
                        return html;
                    }
                }
            }
        ]
    });
}

function GetPrint(data, isReturn) {
    window.open("/PharmacySale/PrintPharmacyBillReport?pharmacySaleDetails=" + data + "|" + isReturn);
}


//document.addEventListener('keydown', function (event) {
//    if (event.ctrlKey && event.keyCode == 80) { // CTRL+P
//        GetPrint(data);
//        event.preventDefault(); // Prevent the default browser behavior
//    }
//});


function ReturnLoadData() {

    $("#tblPOReport").DataTable({
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        retrieve: true,
        searching: { regex: true },
        ajax: {
            url: "/PharmacySale/LoadTable/",
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },
        columns: [

            { data: "pharmacySaleReturnId" },
            { data: "patientName" },
            { data: "date" },
            { data: "discountAmount" },
            { data: "grandTotal" },
            { data: "receivedAmount" },


            {
                data: "pharmacySaleReturnId",
                render: function (data, type, row) {

                    if (isAdmin == "true") {
                        var html = '';
                        html += `<a href="/ PharmacySale/Edit/${data}"><img src="/Cura/img/edit.png" alt="print" width="20px;"></a>`;
                        html += `<span class="print-icon"><a href="" target="_blank"><img src="/Cura/img/print.svg" alt="View Image" height="15px;"></a></span>`;

                        return html;
                    }
                    else {
                        var html = '';
                        html += `<a href="/ PharmacySale/Edit/${data}"><img src="/Cura/img/edit.png" alt="print" width="20px;"></a>`;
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
                permissions.push(obj);
            }


        },
        error: function (errormessage) {
        }
    });
}

$(document).ready(function () {
    getPemissions();
    //LoadAdvanceTransactions(0);
    //GetBedCharges(0);

    $('#btnDummy').on('click', function () {
        LoadPatientDetails($('#txtPatientRegistrationId').val());
        // GetBedCharges($('#txtPatientRegistrationId').val());
        // LoadAdvanceTransactions($('#txtPatientRegistrationId').val());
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


    //$('#tblDataListCharges').on('change', '.clsChargeTxtBox', function () {
    //    CalculatePayment();
    //});

    attacheEvents();

});


function attacheEvents() {


    $('body').off('change', '#ddlstoreId');
    $('body').on('change', '#ddlstoreId', function () {
        if (!pharmacySale.isReturnMedicine || !pharmacySale.isBillNumber) {
            var storeId = $(this).find(':selected').val();
            $('#ddlProductId')
                .find('option')
                .remove()
                .end();

            $.ajax({
                url: "/PharmacySale/GetProductByStore/",
                data: { storeId: storeId },
                type: "GET",
                async: false,
                success: function (result) {
                    $('#ddlProductId').append($("<option></option>").attr("value", 0).text('---Select Product List ---'));
                    if (result != null) {
                        $.each(result, function (i, value) {
                            $('#ddlProductId').append($("<option></option>").attr("value", value.productInformationId).text(value.productNameFromatted).attr('data-qty', value.transferQuantity)
                                .attr('class', value.color));
                        });
                    }
                    $('#ddlProductId').val(0).select2();

                    setProductColor();

                    $('#ddlProductId').select2('focus');
                    $('#ddlProductId').select2('open');
                },
                error: function (errormessage) {
                    alert(errormessage);
                }
            });
        }

    });

    $('body').off('change', '#ddlBillNo');
    $('body').on('change', '#ddlBillNo', function () {
        $("#txtQuantity").val('');
        if ($(this).val() != '') {
            pharmacySale.isBillNumber = true;
            $("#tblProductList tbody").html('');
            pharmacySale.medicineTable = [];
            $.ajax({
                url: '/PharmacySale/GetProductByBill',
                data: { billId: $(this).find(':selected').val() },
                type: "GET",
                async: false,
                success: function (result) {
                    if (result != null) {
                        var products = result.billDetails;
                        var departmentDoctor = result.billDepartmentDoctor;
                        $('#ddlProductId')
                            .find('option')
                            .remove()
                            .end();

                        $('#ddlProductId').append($("<option></option>").attr("value", 0).text('---Select Product List ---'));
                        $('#ddlProductId').select2();
                        if (products != null) {
                            $.each(products, function (i, value) {
                                $('#ddlProductId').append($("<option></option>").attr("value", value.productInformationId).text(value.productNameFromatted).attr('data-qty', value.transferQuantity)
                                    .css('background-color', value.color));
                            });
                        }
                        setProductColor();
                        if (departmentDoctor != null) {
                            $("#ddlDeptId").val(departmentDoctor.departmentId).select2();
                            $("#ddlDoctor").val(departmentDoctor.doctorName).attr('doctor-id', departmentDoctor.doctorId);
                        }
                    }
                },
                error: function (errormessage) {
                    alert(errormessage);
                }
            });
        }
        else {
            pharmacySale.isBillNumber = false;
            clearFields();
        }
    });


    $('#ddlDeptId').on('select2:close', function () {
        var optionlen = $("#ddlstoreId option").length;
        if (optionlen > 1) {
            $('#ddlstoreId').select2('focus');
            $('#ddlstoreId').select2('open');
        }
        else {
            $('#ddlProductId').select2('focus');
            $('#ddlProductId').select2('open');
        }
    });

    $('#ddlProductId').on('select2:close', function () {
        $("#txtQuantity").focus();
    });

    $('body').off('keypress', '#txtQuantity');
    $('body').on('keypress', '#txtQuantity', function (event) {

        if (event.keyCode == 13) {
            $("#addProductListItem").trigger('click');
        }
    });


    $('body').off('click', '#addProductListItem');
    $('body').on('click', '#addProductListItem', function () {

        if (pharmacySale.isReturnMedicine && $("#ddlBillNo").val() == "") {
            alert("Please select a bill number");
            return;
        }


        var selectedProductId = $('#ddlProductId').val();
        var availableQty = $('#ddlProductId').find(':selected').attr('data-qty') != null && $('#ddlProductId').find(':selected').attr('data-qty') != undefined ? parseInt($('#ddlProductId').find(':selected').attr('data-qty')) : 0;
        var qty = $('#txtQuantity').val();

        var productName = $('#ddlProductId option:selected').text();
        var parts = productName.split('-').map(part => part.trim());
        if (parts.length >= 2) {
            var batch = parts[1];
            //console.log("Batch:", batch);
        }


        var ExpiryDate = productName.split('-')[productName.split('-').length - 1]
        productName = productName.split('-')[0]

        var index = pharmacySale.medicineTable.findIndex(x => x.productId == selectedProductId);
        if (index != -1) {
            alert(productName + " : Already added");
            return;
        }

        if (qty == "" || qty == "0") {
            alert("Please enter quantity of medicine!");
            return;
        }
        if ($("#ddlProductId").find(':selected').val() == "" || $("#ddlProductId").find(':selected').val() == "0") {
            alert("Please select a medicine");
            $('#ddlProductId').select2('focus');
            $('#ddlProductId').select2('open');
            return;
        }
        if (parseInt(qty) > availableQty) {
            alert("Medicine quantity can not exceed the available quantity.");
            return;
        }

        var stockData = "";
        $.ajax({
            url: "/PharmacySale/GetProductDetails/",
            data: { ProductId: parseInt(selectedProductId) },
            //type: "POST",
            dataType: "json",
            async: false,
            success: function (result) {
                stockData = result;
            },
            error: function (errormessage) {
                //alert(.responseText);
            }
        });

        if (stockData == null) {
            alert("stock not available!");
            return;
        }

        var gst = stockData.gst == null ? 0 : stockData.gst;
        var sgst = stockData.sgst == null ? 0 : stockData.sgst;
        var cgst = stockData.cgst == null ? 0 : stockData.cgst;
        var saleUnit = stockData.saleUnit == null ? 0 : stockData.saleUnit;
        var amt = stockData.MRP == null ? 0 : stockData.MRP;
        ExpiryDate = stockData.expiryDate;
        var totalAmt = parseFloat(qty) * parseFloat(saleUnit);
        var gstAmt = (totalAmt * gst / 100);

        var totalAmtWithGst = totalAmt + gstAmt;
        cnt++;

        var productDetails = {
            Id: cnt,
            productId: selectedProductId,
            productName: productName,
            expiryDate: ExpiryDate,
            batch: batch,
            quantity: qty,
            saleUnit: saleUnit,
            totalAmt: totalAmt,
            gstPercentage: gst,
            totalAmtWithGst: totalAmtWithGst,
            gstAmt: gstAmt
        };

        pharmacySale.medicineTable.push(productDetails);
        if (pharmacySale.medicineTable.length == 1) {
            $("#tblProductList tbody").html('');
            $("#txtTotalCharge").val('0');
            $("#txtGSTAmount").val('0');
            $("#txtDiscountAmount").val('0');
            $("#txtGrandTotal").val('0');
            $("#txtReceivedAmount").val('0');
            $("#txtTotalDue").val('0');
        }
        var htm = "";
        htm += '<tr id=Row_' + selectedProductId + '>';
        htm += '<td style="text-align:center;"></td >';
        htm += '<td style="text-align:center;"> ' + productName + '</td >';
        htm += '<td style="text-align:center;"> ' + ExpiryDate + '</td >';
        htm += '<td style="text-align:center;"> ' + batch + '</td >';
        htm += '<td style="text-align:center;"> ' + qty + '</td >';
        htm += '<td style="text-align:center;"> ' + saleUnit + '</td >';
        htm += '<td style="text-align:center;"> ' + totalAmt + '</td >';
        htm += '<td style="text-align:center;"> ' + gst + '</td >';
        htm += '<td style="text-align:center;"> <span id="spanTotalAmt_' + cnt + '" >' + totalAmtWithGst + '</span></td >';

        htm += '<td  style="display:none"> <input type="textbox" readonly  id="ProductInformationId_' + cnt + '"  value=' + selectedProductId + '  /></td >';
        htm += '<td  style="display:none"> <input type="textbox" readonly  id="Batch_' + cnt + '"  value=' + batch + '  /></td >';
        htm += '<td  style="display:none"> <input type="textbox" readonly id="ProductName_' + cnt + '" value=' + productName + '  class="form - control clsChargeTxtBox" /></td >';
        htm += '<td  style="display:none"> <input type="textbox" readonly id="Quantity_' + cnt + '" value=' + qty + '  class="form - control clsChargeTxtBox" /></td >';
        htm += '<td  style="display:none"> <input type="textbox" readonly id="SalePrice_' + cnt + '" value=' + saleUnit + '  class="form - control clsChargeTxtBox" /></td >';
        htm += '<td  style="display:none"> <input type="textbox" readonly id="Amout_' + cnt + '" value=' + totalAmt + '  class="form - control clsChargeTxtBox" /></td >';
        htm += '<td  style="display:none"> <input type="textbox" readonly id="Gst_' + cnt + '" value=' + gst + '  class="form - control clsChargeTxtBox" /></td >';
        htm += '<td  style="display:none"> <input type="textbox" id="SGST_' + cnt + '" value=' + sgst + '  class="form - control clsChargeTxtBox" /></td >';
        htm += '<td  style="display:none"> <input type="textbox" id="CGST_' + cnt + '" value=' + cgst + '  class="form - control clsChargeTxtBox" /></td >';
        htm += '<td  style="display:none"> <input type="textbox" id="TotalAmount_' + cnt + '" value=' + totalAmtWithGst + '  class="form - control clsChargeTxtBox" /></td >';


        htm += '<td class="col-md-2">';
        htm += '<span id="spnUpdate_' + cnt + '" class="delete-icon" style=""><a href="#"><img src="/Cura/img/delete.png" onclick="UpdateItemTable(' + selectedProductId + ');" alt="Delete" height="15px;" width="15px"></a></span>';

        htm += '</td>';

        htm += '</tr >';

        $('#tblProductList tbody').append(htm);
        updateTableSeial();
        calculatePayableAmount();
        $('#ddlProductId').prop('selectedIndex', 0).change();
        $('#txtQuantity').val('');

        $('#ddlProductId').select2('focus');
        $('#ddlProductId').select2('open');
    });


}

function setProductColor() {
    $("#ddlProductId").select2({
        templateResult: function (data, container) {
            if (data.element) {
                $(container).addClass($(data.element).attr("class"));
            }
            return data.text;
        }
    });
}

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

    //txtAdvanceAmount

    $.ajax({
        url: "/PharmacySale/GetAdvanceAmount",
        data: { patientRegistrationId: patientRegistrationId },
        type: "POST",
        success: function (result) {
            $('#txtAdvanceAmount').val(result);
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });

    //$.ajax({
    //    url: "/AdmitPatient/GetAdvanceByPatientRegistrationId",
    //    data: { patientRegistrationId: patientRegistrationId },
    //    type: "POST",
    //    success: function (result) {
    //        $('#divBillingAdvance').html(result);
    //        CalculatePayment();
    //    },
    //    error: function (errormessage) {
    //        //alert(errormessage.responseText);
    //    }
    //});
}

//function GetBedCharges(patientRegistrationId) {
//    $.ajax({
//        url: "/AdmitPatient/GetPatientBedDatByPatientRegistrationId",
//        data: { patientRegistrationId: patientRegistrationId },
//        type: "POST",
//        success: function (result) {
//            $('#divBedCharges').html(result);
//            CalculatePayment();
//        },
//        error: function (errormessage) {
//            //alert(errormessage.responseText);
//        }
//    });
//}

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
                getBillNumbers(patientRegistrationId);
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

function getBillNumbers(patientRegistrationId) {
    //$.ajax({
    //    url: '/PharmacySale/getBillNos',
    //    type: 'post',
    //    data: {
    //        patientRegistrationId: patientRegistrationId
    //    }
    //}).done(function (response) {
    //    $("ddlBillNo").html(response);
    //    }); 

    //$.ajax({
    //    url: url_GetBillNoByPatientId,
    //    data: { patientRegistrationId: patientRegistrationId },
    //    //type: "POST",
    //    dataType: "json",
    //    contentType: "application/json",
    //    async: false,
    //    success: function (res) {
    //        $.each(res.d, function (data, value) {
    //            alert(value[0].PharmacySaleId);
    //            $("#class").append($("<option></option>").val(value.CountryId).html(value.CountryName));
    //        })

    //    },
    //    error: function (errormessage) {
    //        //alert(.responseText);
    //    }
    //});
}

var cnt = 0;

function productCheckValidation(productName) {
    for (var i = 1; i <= cnt; i++) {
        var tblProductName = $('#ProductName_' + i).val();
        if (productName != undefined && productName == tblProductName) {
            i = cnt + 1;
            return "1";
        }
    }
    return "0";

}

function loadProducts() {
    var SelectedPharmacyId = document.getElementById("ddlstoreId").value();
    $.ajax({
        url: url_GetProductDetails,
        data: { ProductId: parseInt(selectedProductId) },
        //type: "POST",
        dataType: "json",
        async: false,
        success: function (result) {

        },
        error: function (errormessage) {
            //alert(.responseText);
        }
    });


}


function calculatePayableAmount() {
    var gstAmt = 0;
    var totalAmount = 0;
    var grandTotal = 0;
    var discountAmt = parseFloat($('#txtDiscountAmount').val()) ?? 0;
    if (parseFloat($('#txtDiscountAmount').val()) > parseFloat($('#txtGrandTotal').val())) {
        alert('Discount can not be greater than Total Amount !');
        $('#txtDiscountAmount').val(0);
        discountAmt = 0;
    }
    else {
        $.each(pharmacySale.medicineTable, function (i, value) {
            gstAmt += value.gstAmt;
            totalAmount += value.totalAmt;
            grandTotal += value.totalAmtWithGst;

        });
        $('#txtGSTAmount').val(gstAmt.toFixed(2));
        $('#txtTotalCharge').val(totalAmount.toFixed(2));
        grandTotal = grandTotal - discountAmt;
        $('#txtGrandTotal').val(grandTotal.toFixed(2));
        $('#txtTotalDue').val(grandTotal.toFixed(2));
    }
    return grandTotal;
}

function updateTableSeial() {
    $('#tblProductList tbody tr').each(function (index) {
        $(this).find('td:nth-child(1)').html(index + 1);
    });

}
function UpdateItemTable(id) {
    var value = $('#Amout_' + id).val();
    $('#Row_' + id).closest("tr").remove();
    updateTableSeial();
    var index = pharmacySale.medicineTable.findIndex(x => x.productId == id);

    pharmacySale.medicineTable.splice(index, 1);
    if (value == undefined || value == "" || value == null) {
        value = 0;
    }

    var grandTotal = calculatePayableAmount();
    var recieved = ($('#txtReceivedAmount').val() == '' && $('#txtReceivedAmount').val() == undefined) ? parseFloat($('#txtReceivedAmount').val()) : 0;
    recieved = recieved.toFixed(2);
    $('#txtTotalDue').val(grandTotal - recieved);
}


function CaluclationTotlAmount(totolAmt, gstAmt) {

    gstAmt = gstAmt + parseFloat($('#txtGSTAmount').val());
    $('#txtGSTAmount').val(gstAmt);

    totolAmt = totolAmt + parseFloat($('#txtTotalCharge').val());
    $('#txtTotalCharge').val(totolAmt);

    $('#txtGrandTotal').val(parseFloat($('#txtTotalCharge').val()) - parseFloat($('#txtDiscountAmount').val()));
    $('#txtTotalDue').val($('#txtGrandTotal').val());
}


function AddAdvancePayment() {
    if ($('#chkAdvancePayment').is(":checked") == true) {
        $('#txtAdvanceAmount1').val($('#txtAdvanceAmount').val());
        $('#txtReceivedAmount,#txtTotalDue').val('0');
    }
    else {
        $('#txtAdvanceAmount1').val('0');
        $("#txtDiscountAmount").trigger('onblur');
    }

}
function DueAmountCalculation() {
    if (parseFloat($('#txtReceivedAmount').val()) > parseFloat($('#txtTotalDue').val())) {
        debugger
        alert("Received Amount cannot be greater than Due Amount!");
         $('#txtReceivedAmount').val(0);
        
    }
    else
    {
        var advAmt = ($("#txtAdvanceAmount").val() != null && $("#txtAdvanceAmount").val() != "") ? $("#txtAdvanceAmount").val() : 0;
        pharmacySale.advanceAmount = parseFloat(advAmt).toFixed(2);
        pharmacySale.receivedAmount = ($('#txtReceivedAmount').val() != null && $('#txtReceivedAmount').val() != "") ? $('#txtReceivedAmount').val() : 0;
        pharmacySale.receivedAmount = parseFloat(pharmacySale.receivedAmount).toFixed(2);
        var grandTotal = ($("#txtGrandTotal").val() != null && $("#txtGrandTotal").val() != "") ? $("#txtGrandTotal").val() : 0;
        //if (pharmacySale.advanceAmount > pharmacySale.receivedAmount) {
        //    alert("Advance amount available!");
        //    $('#txtReceivedAmount').val('0');
        //    return;
        //}
        var dueAmount = grandTotal - parseFloat(pharmacySale.receivedAmount)
        $('#txtTotalDue').val(dueAmount.toFixed(2));
        pharmacySale.dueAmount = dueAmount;
    }
   
}

function DeleteDataListItem(element) {
    $('#' + element).closest('tr').remove();
}


//function CalculatePayment() {
//    let amountDue = 0;
//    let advancePaid = parseFloat($('#hdnTotalAdvance').val());
//    $('.clsCharge').each(function () {
//        amountDue = amountDue + parseFloat($(this).text());
//    });

//    $('.clsChargeTxtBox').each(function () {
//        amountDue = amountDue + parseFloat($(this).val());
//    });

//    $('#txtTotalCharge').val(amountDue);
//    $('#txtTotalAdvance').val(advancePaid);

//    if (advancePaid > amountDue) {
//        $('#txtTotalDue').val(advancePaid - amountDue);
//        $('#lblAmountDue').text('Total Refund Due: ');
//    }
//    else {
//        $('#txtTotalDue').val(amountDue - advancePaid);
//        $('#lblAmountDue').text('Total Amount Due: ');
//    }
//}

function SearchPharmacySalDetails(Ison) {
    var ReportData = '';
    $.ajax({
        url: url_SearchPharmacySalDetails,
        data: {
            "FromDate": $('#FromDate').val(),
            "ToDate": $('#ToDate').val(),
            "Deptid": $('#ddlDeptId').val(),
            "MedicineId": $('#ddlMedicineId').val(),
            "Switch": Ison,
            "PatientType": $('#ddlPatientType').val(),
            "PatientCategory": $('#ddlPatientCategory').val()
        },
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
    var advancedReveived = 0;
    var AdjAddvance = 0;
    var dueAmount = 0;
    var grandTotal = 0;
    var htm = "";
    $('#tbodyPhSaleReport').html("");

    for (var i = 0; i < ReportData.length; i++) {

        totalAmount = totalAmount + ReportData[i].totalAmount;
        discountAmount = discountAmount + ReportData[i].discountAmount;
        gstAmount = gstAmount + ReportData[i].gstAmount;
        dueAmount = dueAmount + ReportData[i].dueAmount;
        grandTotal = grandTotal + ReportData[i].totalAmount;
        advancedReveived = advancedReveived + ReportData[i].receivedAmount;
        AdjAddvance = AdjAddvance + ReportData[i].adjustamount;
        cnt++;
        htm = '<tr>';
        htm += '<td>' + cnt + '</td>';
        htm += '<td>' + ReportData[i].billNo + '</td>';
        htm += '<td>' + ReportData[i].patientName + '</td>';
        htm += '<td>' + ReportData[i].totalAmount + '</td>';
        htm += '<td>' + ReportData[i].discountAmount + '</td>';
        htm += '<td>' + ReportData[i].gstAmount + '</td>';
        htm += '<td>' + ReportData[i].receivedAmount + '</td>';
        htm += '<td>' + ReportData[i].adjustamount + '</td>';
        htm += '<td>' + ReportData[i].dueAmount + '</td>';
        htm += '<td>' + ReportData[i].grandTotal + '</td>';
        htm += '</tr > ';
        $('#tbodyPhSaleReport').append(htm);
    }
    htm = '<tr>';
    htm += '<td> </td>';
    htm += '<td></td>';
    htm += '<td>Total</td>';
    htm += '<td>' + totalAmount + '</td>';
    htm += '<td>' + discountAmount + '</td>';
    htm += '<td>' + gstAmount + '</td>';
    htm += '<td>' + advancedReveived + '</td>';
    htm += '<td>' + AdjAddvance + '</td>';
    htm += '<td>' + dueAmount + '</td>';
    htm += '<td>' + grandTotal + '</td>';
    htm += '</tr > ';
    $('#tbodyPhSaleReport').append(htm);
}

$('body').off('click', '#btnSaveBilling');
$('body').on('click', '#btnSaveBilling', function (event) {
    debugger
    var istrue = $('#NonHospiatalPatient').is(':checked');
    if (!istrue) {
        if (pharmacySale.patientRegistrationId == 0 || pharmacySale.patientRegistrationId == '')
            alert("Please select a patient!");
        else if ($("#ddlDeptId").find(':selected').val() == 0 || $("#ddlDeptId").find(':selected').val() == '')
        {
            alert("Please select department!");
            return;
        }
        else if (pharmacySale.isReturnMedicine == true && ($("#ddlBillNo").find(':selected').val() == 0 || $("#ddlBillNo").find(':selected').val() == '')) {
            alert("Please select a bill number!");
            return;
        }
    }

   
    
   // else {
       
        var patientBill = {
            patientRegistrationId: pharmacySale.patientRegistrationId,
            registrationNumber: pharmacySale.patientRegistrationNumber,
            isReturnBill: pharmacySale.isReturnMedicine,
            billId: pharmacySale.isReturnMedicine == true ? $("#ddlBillNo").find(':selected').val() : 0,
            storeId: $("#ddlstoreId").find(':selected').val(),
            departmentId: $("#ddlDeptId").find(':selected').val(),
            isAdvanceAmount: $("#chkAdvancePayment").prop('checked'),
            advanceAmount: $("#txtAdvanceAmount").val(),
            doctorId: $("#ddlDoctor").attr('doctor-id'),
            receivedAmount: $("#txtReceivedAmount").val(),
            discountAmount: $("#txtDiscountAmount").val(),
            paymentMode: $("#ddlPaymentMode").find(':selected').val(),
            dueAmount: $("#txtTotalDue").val(),
            CardNo: $("#CardNo").val(),
            
            Sex: $("#txtSex").val(),
            Age: $("#txtAge").val(),           
            Address: $("#txtAddress").val(),
            Name: $("#txtPatientName").val(),
           // Name: $("#txtPatientName").val(),
            ContactNumber: $("#txtPhoneNumber").val(),
        };

        var billPayment = {
            patientBill: patientBill,
            billProductItem: pharmacySale.medicineTable
    };
    console.log(billPayment)
        if (pharmacySale.medicineTable.length > 0) {
            $("#btnSaveBilling").attr('disabled', 'disabled');
            $("#btnSaveBilling").text('Saving...');
            $.ajax({
                url: "/PharmacySale/PostBill",
                data: { billPayment: billPayment },
                type: "POST",
                dataType: "json",
                success: function (data) {
                    if (data != null && data.isSuccess) {
                        alert("Success");
                        pharmacySale.billid = data.billid;
                        pharmacySale.isRetrun = data.isRetrun;
                        pharmacySale.billSaved = true;
                        $("#btnSaveBilling").text('Saved');
                        window.location.href = url_ManagePharmacySale;
                    }
                    else if (data != null && !data.isSuccess) {
                        alert(data.message);
                        $("#btnSaveBilling").removeAttr('disabled');
                        $("#btnSaveBilling").text('Save');
                    }
                    else {
                        $("#btnSaveBilling").removeAttr('disabled');
                        $("#btnSaveBilling").text('Save');
                    }
                },
                error: function (errormessage) {
                    $("#btnSaveBilling").removeAttr('disabled');
                    $("#btnSaveBilling").text('Save');
                }
            });
        }
        else {
            alert("Please enter medicine!");
            return;
        }
   // }
});

function SaveBilling() {
debugger
    let patientRegistrationId = $('#txtPatientRegistrationId').val();

    var istrue = $('#NonHospiatalPatient').is(':checked');
    console.log(istrue)
    if (!istrue) {

        if (typeof patientRegistrationId == undefined || patientRegistrationId == '' || patientRegistrationId == '0') {
            alert("Please select a patient!");
            return false;
        }
    }
    else {
        var billno = $('#ddlBillNo').val();
        var inPatient = $('#txtPatientType').val();
        var isReturn = $('#chkIsSaleRetrn').is(":checked")
        var dept = $('#ddlDeptId').val();
        if (isReturn) {
            if (billno == '') {
                alert("Please select bill number!");
                return;
            }
        }
        if (dept == 0) {
            alert("Please select department!!");
            return;
        }
        if (inPatient == 0) {
            alert("Please select patient type!");
            return;
        }
        var obj = {};
        var PharmacySaleItem = [];
        for (var i = 1; i <= cnt; i++) {
            if ($('#ProductInformationId_' + i).val() != undefined) {
                obj = {};
                obj.ProductName = $('#ProductName_' + i).val();
                obj.ProductInformationId = $('#ProductInformationId_' + i).val();
                obj.Quantity = $('#Quantity_' + i).val();
                obj.SalePrice = $('#SalePrice_' + i).val();
                obj.GST = $('#Gst_' + i).val();
                obj.Amount = $('#Amout_' + i).val();
                obj.SGST = $('#SGST_' + i).val();
                obj.CGST = $('#CGST_' + i).val();
                obj.TaxwithAmount = $('#TotalAmount_' + i).val();
                obj.PharmacySaleId = $('#PharmacySaleId' + i).val();
                obj.Batch = $('#Batch_' + i).val();
                PharmacySaleItem.push(obj);
            }
        }

        // Extract stock-related information
        var stockPositionId = $('#ddlstoreId').val();
        var productInformationId = $('#ddlProductId').val();
        var quantity = $('#txtQuantity').val();


        AdvanceSummary = {
            "AdvanceAmount": $('#txtAdvanceAmount1').val(),
            "PharmacyAmount": $('#txtGrandTotal').val(),
        }
        var model = {
            "BillNo": billno,
            "PatientRegistrationId": patientRegistrationId,
            "PatientName": $('#txtPatientName').val(),
            "CardNo": $('#CardNo').val(),
            "Age": $('#txtAge').val(),
            "Sex": $('#txtSex').val(),
            "Address": $('#txtAddress').val(),
            "Company": $('#txtCompany').val(),
            "Insurance": $('#txtInsuranceProvider').val(),
            "PolicyNumber": $('#txtPolicyNumber').val(),
            //"BillNo": $('#txtBillNo').val(),
            "TotalAmount": $('#txtTotalCharge').val(),
            "DiscountAmount": $('#txtDiscountAmount').val(),
            "GSTAmount": $('#txtGSTAmount').val(),
            "GrandTotal": $('#txtGrandTotal').val(),
            "ReceivedAmount": $('#txtReceivedAmount').val(),
            "DueAmount": $('#txtTotalDue').val(),
            "DueAmount": $('#txtTotalDue').val(),
            "IsReturn": $('#chkIsSaleRetrn').is(":checked"),
            "PharmacySaleItem": PharmacySaleItem,
            "AdvanceSummary": AdvanceSummary,
            "PharmacySaleId": $('#PharmacySaleId').val(),
            "InPatient": $('#txtPatientType').val() == 'InPatient' ? true : false,
            "PatientType": $('#ddlPatientCalegory').val(),
            "DoctorId": $('#ddlDoctor').val(),
            "DepartmentId": dept,
            "stockPositionId": stockPositionId,
            "productInformationId": productInformationId,
            "quantity": quantity
        }
        if (istrue) {
            model = {
                "BillNo": billno,
                "PatientRegistrationId": patientRegistrationId,
                "PatientName": $('#txtPatientName').val(),
                "CardNo": $('#CardNo').val(),
                "Age": $('#txtAge').val(),
                "Sex": $('#txtSex').val(),
                "Address": $('#txtAddress').val(),
                "Company": $('#txtCompany').val(),
                "Insurance": $('#txtInsuranceProvider').val(),
                "PolicyNumber": $('#txtPolicyNumber').val(),
                //"BillNo": $('#txtBillNo').val(),
                "TotalAmount": $('#txtTotalCharge').val(),
                "DiscountAmount": $('#txtDiscountAmount').val(),
                "GSTAmount": $('#txtGSTAmount').val(),
                "GrandTotal": $('#txtGrandTotal').val(),
                "ReceivedAmount": $('#txtReceivedAmount').val(),
                "DueAmount": $('#txtTotalDue').val(),
                "DueAmount": $('#txtTotalDue').val(),
                "IsReturn": $('#chkIsSaleRetrn').is(":checked"),
                "PharmacySaleItem": PharmacySaleItem,
                "AdvanceSummary": AdvanceSummary,
                "PharmacySaleId": $('#PharmacySaleId').val(),
                "InPatient": $('#txtPatientType').val() == 'InPatient' ? true : false,
                "PatientType": $('#ddlPatientCalegory').val(),
                "DoctorId": $('#ddlDoctor').val(),
                "DepartmentId": dept,
                "stockPositionId": stockPositionId,
                "productInformationId": productInformationId,
                "quantity": quantity,
                "ContactNumber": $('#txtPhoneNumber').val(),
                "NonHospiatalPatient": $('#NonHospiatalPatient').is(':checked')
            }

            console.log(model);
        }

        $.ajax({
            url: "/PharmacySale/SaveData",
            data: model,
            type: "POST",
            dataType: "json",
            success: function (data) {
                alert(data);
                //window.location.href = url_ManagePharmacySale;
            },
            error: function (errormessage) {
                //alert(errormessage.responseText);
            }
        });
    }
}

// Add event listener for CTRL+S
document.addEventListener('keydown', function (event) {
    if (event.ctrlKey && event.keyCode == 83 && pharmacySale.billSaved == false) { // CTRL+S
        // Call SaveBilling function when CTRL+S is pressed
        $("#btnSaveBilling").trigger('click');
        event.preventDefault(); // Prevent the default browser behavior (e.g., saving the page)
    }

    if (event.ctrlKey && event.keyCode == 82) {
        event.preventDefault();
        $("#txtReceivedAmount").focus();
    }
});


jQuery(document).bind("keyup keydown", function (e) {
    //debugger;
    //if (e.ctrlKey && e.keyCode == 80 && pharmacySale.billSaved == true) {
    //    alert('print');
    //    window.location.href = url_ManagePharmacySale;
    //    window.open("/PharmacySale/PrintPharmacyBillReport?pharmacySaleDetails=" + pharmacySale.billid + "|" + pharmacySale.isRetrun);
    //    e.preventDefault();
    //}
});


function setPatientType() {

}

function getdoctorName() {

    var deptid = $('#ddlDeptId').find(":selected").val();
    let patientRegistrationId = $('#txtPatientRegistrationId').val();
    $.ajax({
        url: "/PharmacySale/GetDoctorbyDepartmentVisit/",
        data: { department: deptid, patientId: patientRegistrationId },
        type: "GET",
        async: false,
        success: function (data) {

            $('#ddlDoctor').val('').removeAttr('doctor-id');
            if (data != null)
                $('#ddlDoctor').val(data.doctorName).attr('doctor-id', data.doctorId);;
        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });
}

function GetReportDetails() {
    //DateTime FromDate,DateTime ToDate
    var ReportData = '';
    $.ajax({
        url: url_GetReportDetails,// "/PharmacySale/GetReportDetails",
        data: { "FromDate": $('#FromDate').val(), "ToDate": $('#ToDate').val() },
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
    var dueAmount = 0;
    var grandTotal = 0;
    var htm = "";
    for (var i = 0; i < ReportData.length; i++) {

        totalAmount = totalAmount + ReportData[i].totalAmount;
        discountAmount = discountAmount + ReportData[i].discountAmount;
        gstAmount = gstAmount + ReportData[i].gstAmount;



        dueAmount = dueAmount + ReportData[i].dueAmount;
        grandTotal = grandTotal + ReportData[i].grandTotal;
        if (ReportType == "") {
            cnt++;
            htm = '<tr>';
            htm += '<td>' + cnt + '</td>';
            htm += '<td>' + ReportData[i].billNo + '</td>';
            htm += '<td>' + ReportData[i].patientName + '</td>';
            htm += '<td>' + ReportData[i].totalAmount + '</td>';
            htm += '<td>' + ReportData[i].discountAmount + '</td>';
            htm += '<td>' + ReportData[i].gstAmount + '</td>';
            htm += '<td>' + ReportData[i].gstAmount / 2 + '</td>';
            htm += '<td>' + ReportData[i].gstAmount / 2 + '</td>';
            htm += '<td>0</td>';
            htm += '<td>0</td>';
            htm += '<td>' + ReportData[i].dueAmount + '</td>';
            htm += '<td>' + ReportData[i].grandTotal + '</td>';
            htm += '</tr > ';
            $('#tbodyPhSaleReport').append(htm);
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
        htm += '<td>' + gstAmount / 2 + '</td>';
        htm += '<td>' + gstAmount / 2 + '</td>';
        htm += '<td>0</td>';
        htm += '<td>0</td>';
        htm += '<td>' + dueAmount + '</td>';
        htm += '<td>' + grandTotal + '</td>';
        htm += '</tr > ';

        $('#tbodyPhSaleReport').append(htm);
    }
    else {
        htm = '<tr>';
        htm += '<td>1</td>';
        htm += '<td>' + totalAmount + '</td>';
        htm += '<td>' + discountAmount + '</td>';
        htm += '<td>' + gstAmount + '</td>';
        htm += '<td>' + gstAmount + '</td>';
        htm += '<td>' + gstAmount + '</td>';
        htm += '<td>0</td>';
        htm += '<td>0</td>';
        htm += '<td>' + dueAmount + '</td>';
        htm += '<td>' + grandTotal + '</td>';
        htm += '</tr > ';
        $('#tbodyPhSaleCSReport').append(htm);
    }

}


function PharmacySalePDF(ReportType) {
    if (ReportType == 'PS') {
        window.open(url_PharmacySalePDF + "?FromDate=" + $('#FromDate').val() + "&ToDate=" + $('#ToDate').val() + "&Deptid=" + $('#ddlDeptId').val() + "&MedicineId=" + $('#ddlMedicineId').val() + "&ReportType=" + ReportType + "&PatientType=" + $('#ddlPatientType').val() + "&Switch=" + $('#aayushman').val() + "&PatientCategory=" + $('#ddlPatientCategory').val(), '_blank');
    } if (ReportType == 'PSC') {
        window.open(url_PharmacySalePDF + "?FromDate=" + $('#FromDate_').val() + "&ToDate=" + $('#ToDate_').val() + "&Deptid=" + $('#ddlDeptId_').val() + "&MedicineId=" + $('#ddlMedicineId_').val() + "&ReportType=" + ReportType + "&PatientType=" + $('#ddlPatientType').val() + "&Switch=" + $('#aayushman').val() + "&PatientCategory=" + $('#ddlPatientCategory').val(), '_blank');
    }
}


$(function () {

    $("#txtBillNo").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: '/PharmacySale/GetSalesReturnBillNo/',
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
            console.log("vikas - " + i.item);
            $("#txtBillNo").val(i.item.label);
            $("#PharmacySaleId").val(i.item.val);
            $("#txtPatientRegistrationId").val(i.item.val1);
        },
        minLength: 1
    });


});

function clearPatientDetails() {
    $('#txtAge').val('');
    $('#txtSex').val('');
    $('#txtAddress').val('');
    $('#txtCompany').val('');
    $('#txtInsuranceProvider').val('');
    $('#txtPolicyNumber').val('');
    $('#txtDischargedOn').val('');
    $('#txtNoOfDays').val('');

    $("#txtBillNo").val("");
    $("#PharmacySaleId").val("");
    $("#txtPatientRegistrationId").val("");
}
function GetSalesReturnBillData() {
    //alert($("#txtBillNo").val());
    LoadPatientDetails($('#txtPatientRegistrationId').val());
    LoadAdvanceTransactions($('#txtPatientRegistrationId').val());

}
function ClearFailds() {
    $('#txtPatientName').val("");
    $('#CardNo').val("");
    $('#txtAge').val("");
    $('#txtSex').val("");
    $('#txtAddress').val("");
    $('#txtCompany').val("");
    $('#txtInsuranceProvider').val("");
    $('#txtPolicyNumber').val("");
    $('#txtDischargedOn').val("");
    $('#txtAdvanceAmount').val("");
    $('#chkAdvancePayment').val("");
    $('#chkIsSaleRetrn').val("");
    $('#txtBillNo').val("");
}

function updateAmount(data) {
    var totalAmount = $("#BillTotalAmount_" + data.cnt).val();
    var qty = $("#BillQuantity_" + data.cnt).val();
    var salePrice = data.salePrice;
    var gst = data.gst;
    var totalAmt = parseFloat(qty) * parseFloat(salePrice);
    var gstAmt = (totalAmt * gst / 100);
    var tot_price = gstAmt + totalAmt;
    var txtGSTAmount_ = $("#txtGSTAmount_").val();

    var newtotalamount = totalAmt - totalAmount;

    $("#BillAmount_" + data.cnt).val(totalAmt);
    $("#BillTotalAmount_" + data.cnt).val(totalAmt);

    //gstAmt = gstAmt + parseFloat(txtGSTAmount_);
    $("#txtGSTAmount_").val(gstAmt);

    tot_price = parseFloat($("#txtTotalCharge_").val()) + parseFloat(newtotalamount);
    $("#txtTotalCharge_").val(tot_price);
    $("#txtGrandTotal_").val(tot_price - parseFloat($("#txtDiscountAmount_").val()));

    var due = $('#txtGrandTotal_').val()
    $('#txtReceivedAmount_').val(0);
    $('#txtTotalDue_').val(parseFloat(due - $('#txtReceivedAmount_').val()).toFixed(2));

    if ($('#txtTotalDue_').val() == 'NaN' || $('#txtTotalDue_').val() == '')
    {
        $('#txtTotalDue_').val(0);
    }
    if ($('#txtReceivedAmount_').val() == 'NaN' || $('#txtReceivedAmount_').val() == '' || $('#txtReceivedAmount_').val() <0) {
        $('#txtReceivedAmount_').val(0);
    }
   // $('#txtTotalDue_').val(parseFloat(due - $('#txtReceivedAmount_').val()));
}
function updatedue() {
    if (parseFloat($('#txtReceivedAmount_').val()) < parseFloat($('#txtTotalDue_').val())) {
        alert("Received Amount cannot be greater than Due Amount!");
        $('#txtReceivedAmount_').val(0);
    }
    else {
        var advAmt = parseFloat($('#txtAdvanceAmount1_').val());
        var recAmt = parseFloat($('#txtReceivedAmount_').val());

        if (advAmt > recAmt) {
            alert("Advance amount available!");
            $('#txtReceivedAmount').val('0');
            return;
        }
        $('#txtTotalDue_').val(parseFloat($('#txtGrandTotal_').val()) - recAmt);
        if ($('#txtTotalDue_').val() == 'NaN' || $('#txtTotalDue_').val() == '' || $('#txtReceivedAmount_').val() < 0) {
            $('#txtTotalDue_').val(0);
        }
    }
}
function PayDue(id) {
    $('#myModal').modal('show');
    // document.getElementById("mContent").style.display = "none";
}

function GetEditPO(id) {

    $('#exampleModal').modal('show');
    $.ajax({
        url: "/PharmacySale/GetEditPOItem",
        data: { id: id },
        type: "POST",
        dataType: "json",
        success: function (data) {

            $('#BilltxtPatientName').val(data.patientName);
            $('#BillCardNo').val(data.cardNo);
            $('#BilltxtAge').val(data.age);
            $('#BilltxtSex').val(data.sex);
            $('#BilltxtAddress').val(data.address);
            $('#BilltxtCompany').val(data.company);
            $('#BilltxtInsuranceProvider').val(data.insurance);
            $('#BilltxtPolicyNumber').val(data.policyNumber);
            $('#BilltxtDischargedOn').val(data.dischargedOn);
            $('#BilltxtAdvanceAmount').val(data.advanceSummary.advanceAmount);
            $('#BilltxtBillNo').val(data.billNo);

            $('#BillPharmacySaleId_').val(data.pharmacySaleId);
            $('#txtTotalCharge_').val(data.totalAmount);
            $('#txtGSTAmount_').val(data.gstAmount);
            $('#txtDiscountAmount_').val(data.discountAmount);
            $('#txtGrandTotal_').val(data.grandTotal);
            $('#txtAdvanceAmount1_').val(data.advanceSummary.advanceAmount);
            $('#txtReceivedAmount_').val(data.receivedAmount);
            //$('#txtReceivedAmount_').val();
            $('#txtTotalDue_').val(data.dueAmount);

            var chk = document.getElementsByName("chkIsSaleRetrn");
            for (var i = 0; i < chk.length; i++) {
                chk[i].checked = data.isReturn;
            }

            var chk = document.getElementsByName("chkAdvancePayment");
            for (var i = 0; i < chk.length; i++) {
                chk[i].checked = data.isAdvancePayment;
            }

            $('#tbodyPOItem').append("");
            $('#tbodyPOItem').html("");
            cnt = 0;

            for (var i = 0; i < data.stockModels.length; i++) {

                var pharmacySaleItemId = data.stockModels[i].pharmacySaleItemDetails.pharmacySaleItemId;
                var productName = data.stockModels[i].pharmacySaleItemDetails.productName;
                var expiryDate = data.stockModels[i].billingExpiryDate;
                var batchDes = data.stockModels[i].batchDes;
                var quantity = data.stockModels[i].pharmacySaleItemDetails.quantity;
                var salePrice = data.stockModels[i].pharmacySaleItemDetails.salePrice;
                var Amount = data.stockModels[i].pharmacySaleItemDetails.amount;
                var gst = data.stockModels[i].pharmacySaleItemDetails.gst;
                var totalAmount = data.stockModels[i].pharmacySaleItemDetails.amount;
                var pharmacySaleId = data.stockModels[i].pharmacySaleItemDetails.pharmacySaleId

                cnt++;
                var jsonobj = "{salePrice:" + salePrice + " ,gst:" + gst + ",cnt:" + cnt + "}";
                var htm = "";
                htm += '<tr id="Billing_ItemRow_' + cnt + '">';
                htm += '<td ><input  style="width:85%; padding-left:5px;" type="number" readonly id="BillPharmacySaleItemId_' + cnt + '"  value=' + pharmacySaleItemId + ' /></td>';
                htm += '<td ><select  style="width:95%" id="BillDdlProductId_' + cnt + '"></select></td>';
                htm += '<td ><input  style="width:85%; padding-left:5px;" type="text" readonly id="BillBatch_' + cnt + '"  value=' + batchDes + ' /></td>';
                htm += '<td ><input  style="width:85%; padding-left:5px;" type="text" readonly id="BillExpiryDate_' + cnt + '"  value=' + expiryDate + ' /></td>';
                htm += '<td ><input  style="width:85%; padding-left:5px;" type="number" min="0" id="BillQuantity_' + cnt + '"  value="' + quantity + '" onchange="updateAmount(' + jsonobj + ')"/></td>';
                htm += '<td ><input  style="width:85%; padding-left:5px;" type="number" readonly id="BillSalePrice_' + cnt + '"  value=' + salePrice + ' /></td>';
                htm += '<td ><input  style="width:85%; padding-left:5px;" type="number" readonly id="BillAmount_' + cnt + '"  value=' + Amount + ' /></td>';
                htm += '<td ><input  style="width:85%; padding-left:5px;" type="number" readonly id="BillGST' + cnt + '"  value=' + gst + ' /></td>';
                htm += '<td ><input  style="width:85%; padding-left:5px;" type="number" readonly id="BillTotalAmount_' + cnt + '"  value=' + totalAmount + ' /></td>';

                htm += '</td>';
                htm += '</tr>';
                $('#tbodyPOItem').append(htm);

                $.each(data.productInformationModel, function (key, value) {
                    $("#BillDdlProductId_" + cnt).append($("<option></option>").val(value.productInformationId).html(value.productName));
                });

                $("#BillDdlProductId_" + cnt + " option[value='" + data.stockModels[i].pharmacySaleItemDetails.productInformationId + "']").prop("selected", true);

            }
        },
        error: function (errormessage) {

        }
    });
}
function UpdateBillData() {
    var obj = {};
    var PharmacySaleItem = [];
    for (var i = 1; i <= cnt; i++) {
        if ($('#BillPharmacySaleItemId_' + i).val() != undefined) {
            obj = {};
            obj.PharmacySaleItemId = $("#BillPharmacySaleItemId_" + i).val();
            obj.ProductInformationId = $('#BillDdlProductId_' + i).val();
            obj.Quantity = $('#BillQuantity_' + i).val();
            obj.Amount = $('#BillAmount_' + i).val();
            obj.TaxwithAmount = $('#BillTotalAmount_' + i).val();
            obj.PharmacySaleId = $('#PharmacySaleId' + i).val();
            PharmacySaleItem.push(obj);
        }
    }
    AdvanceSummary = {
        "AdvanceAmount": $('#txtAdvanceAmount1_').val(),
        "PharmacyAmount": $('#txtGrandTotal_').val(),
    }
    var model = {
        "PharmacySaleId": $("#BillPharmacySaleId_").val(),
        "TotalAmount": $('#txtTotalCharge_').val(),
        "DiscountAmount": $('#txtDiscountAmount_').val(),
        "GSTAmount": $('#txtGSTAmount_').val(),
        "GrandTotal": $('#txtGrandTotal_').val(),
        "ReceivedAmount": $('#txtReceivedAmount_').val(),
        "DueAmount": $('#txtTotalDue_').val(),
        "PharmacySaleItem": PharmacySaleItem,
        "AdvanceSummary": AdvanceSummary,
    }

    $.ajax({
        url: "/PharmacySale/UpdateBillData",
        data: model,
        type: "POST",
        dataType: "json",
        success: function (data) {
            alert(data);
            window.location.href = url_ManagePharmacySale;
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });

}
function PharmacySalePSCPDF() {

}
function SearchPCReportDetails(Ison) {

    var Isnull = $('#aayushman').val();
    if (Isnull == '') {
        Ison = 0
    } else {
        Ison = Isnull;
    }
    var ReportData = '';
    $.ajax({
        url: url_SearchPCReport,
        data: {
            "FromDate": $('#FromDate_').val(),
            "ToDate": $('#ToDate_').val(),
            "Deptid": $('#ddlDeptId_').val(),
            "MedicineId": $('#ddlMedicineId_').val(),
            "Switch": Ison,
            "PatientType": $('#ddlPatientType').val(),
            "PatientCategory": $('#ddlPatientCategory').val()
        },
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
    var advancedReveived = 0;
    var AdjAddvance = 0;
    var dueAmount = 0;
    var grandTotal = 0;
    var htm = "";
    $('#tbodyPhSaleCSReport').html("");

    for (var i = 0; i < ReportData.length; i++) {

        totalAmount = totalAmount + ReportData[i].totalAmount;
        discountAmount = discountAmount + ReportData[i].discountAmount;
        gstAmount = gstAmount + ReportData[i].gstAmount;
        dueAmount = dueAmount + ReportData[i].dueAmount;
        grandTotal = grandTotal + ReportData[i].totalAmount;
        sgst = sgst + ReportData[i].sgst;
        cgst = cgst + ReportData[i].cgst;
        advancedReveived = advancedReveived + ReportData[i].receivedAmount;
        AdjAddvance = AdjAddvance + ReportData[i].adjustamount;
        cnt++;
        htm = '<tr>';
        htm += '<td style="padding-left:10px;">' + cnt + '</td>';
        htm += '<td style="padding-left:10px;">' + ReportData[i].totalAmount.toFixed(2) + '</td>';
        htm += '<td style="padding-left:10px;">' + ReportData[i].discountAmount.toFixed(2) + '</td>';
        htm += '<td style="padding-left:10px;">' + ReportData[i].gstAmount.toFixed(2) + '</td>';
        htm += '<td style="padding-left:10px;">' + ReportData[i].receivedAmount.toFixed(2) + '</td>';
        htm += '<td style="padding-left:10px;">' + ReportData[i].adjustamount.toFixed(2) + '</td>';
        htm += '<td style="padding-left:10px;">' + ReportData[i].dueAmount.toFixed(2) + '</td>';
        htm += '<td style="padding-left:10px;">' + ReportData[i].grandTotal.toFixed(2) + '</td>';
        htm += '</tr > ';
        $('#tbodyPhSaleCSReport').append(htm);
    }
    htm = '<tr>';
    htm += '<td style="padding-left:10px;font-weight: bold;">Total</td>';
    htm += '<td style="padding-left:10px;font-weight: bold;">' + totalAmount.toFixed(2) + '</td>';
    htm += '<td style="padding-left:10px;font-weight: bold;">' + discountAmount.toFixed(2) + '</td>';
    htm += '<td style="padding-left:10px;font-weight: bold;">' + gstAmount.toFixed(2) + '</td>';
    htm += '<td style="padding-left:10px;font-weight: bold;">' + advancedReveived.toFixed(2) + '</td>';
    htm += '<td style="padding-left:10px;font-weight: bold;">' + AdjAddvance.toFixed(2) + '</td>';
    htm += '<td style="padding-left:10px;font-weight: bold;">' + dueAmount.toFixed(2) + '</td>';
    htm += '<td style="padding-left:10px;font-weight: bold;">' + grandTotal.toFixed(2) + '</td>';
    htm += '</tr > ';
    $('#tbodyPhSaleCSReport').append(htm);
}
function PharmacySaleExcel(ReportType) {
    if (ReportType == 'PS') {
        window.open(url_PharmacySelExelReport + "?FromDate=" + $('#FromDate').val() + "&ToDate=" + $('#ToDate').val() + "&ReportType=" + ReportType + "&Deptid=" + $('#ddlDeptId').val() + "&MedicineId=" + $('#ddlMedicineId').val() + "&PatientType=" + $('#ddlPatientType').val() + "&Switch=" + $('#aayushman').val() + "&PatientCategory=" + $('#ddlPatientCategory').val(), '_blank');
    } else if (ReportType == 'PSC') {
        window.open(url_PharmacySelExelReport + "?FromDate=" + $('#FromDate_').val() + "&ToDate=" + $('#ToDate_').val() + "&ReportType=" + ReportType + "&Deptid=" + $('#ddlDeptId_').val() + "&MedicineId=" + $('#ddlMedicineId_').val() + "&PatientType=" + $('#ddlPatientType').val() + "&Switch=" + $('#aayushman').val() + "&PatientCategory=" + $('#ddlPatientCategory').val(), '_blank');
    }

}

function Search() {
    var ReportData = '';
    $.ajax({
        url: url_SearchReport,
        data: {
            "Id": $('#ddlSupId').val(),
            "expiryFrom": $('#FromDate').val(),
            "expiryTo": $('#ToDate').val(),
        },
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
    var Gross = 0;
    var Quantity = 0;
    var GST = 0;
    var CGST = 0;
    var SGST = 0;
    var Amount = 0;
    var htm = "";
    $('#tbodyEXPhSaleReport').html("");

    for (var i = 0; i < ReportData.length; i++) {

        Gross = Gross + ReportData[i].gross;
        Quantity = Quantity + ReportData[i].quantity;
        GST = GST + ReportData[i].gst;
        CGST = CGST + ReportData[i].cgst;
        SGST = SGST + ReportData[i].sgst;
        Amount = Amount + ReportData[i].amount;

        cnt++;
        htm = '<tr>';
        htm += '<td>' + cnt + '</td>';
        htm += '<td>' + ReportData[i].productName + '</td>';
        htm += '<td>' + ReportData[i].supplierName + '</td>';
        htm += '<td>' + ReportData[i].batchNo + '</td>';
        htm += '<td>' + ReportData[i].expiryDate + '</td>';
        htm += '<td>' + ReportData[i].gross + '</td>';
        htm += '<td>' + ReportData[i].quantity + '</td>';
        htm += '<td>' + ReportData[i].gst + '</td>';
        htm += '<td>' + ReportData[i].cgst + '</td>';
        htm += '<td>' + ReportData[i].sgst + '</td>';
        htm += '<td>' + ReportData[i].amount + '</td>';
        htm += '</tr > ';
        $('#tbodyEXPhSaleReport').append(htm);
    }
    htm = '<tr>';
    htm += '<td></td>';
    htm += '<td></td>';
    htm += '<td></td>';
    htm += '<td></td>';
    htm += '<td>Total </td>';
    htm += '<td>' + Gross + '</td>';
    htm += '<td>' + Quantity + '</td>';
    htm += '<td>' + GST + '</td>';
    htm += '<td>' + CGST + '</td>';
    htm += '<td>' + SGST + '</td>';
    htm += '<td>' + Amount + '</td>';
    htm += '</tr > ';
    $('#tbodyEXPhSaleReport').append(htm);
}

function ExpiryReportPDF() {
    window.open(url_ExpiryReportPDF + "?Id=" + $('#ddlSupId').val(), '_blank');
}
function ExpiryReportExcel() {
    window.open(url_ExpiryReportExcel + "?Id=" + $('#ddlSupId').val(), '_blank');
}
