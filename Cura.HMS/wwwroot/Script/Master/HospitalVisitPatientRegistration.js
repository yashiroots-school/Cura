//function SaveData() {

//    $.ajax({
//        url: "/HospitalVisit/SaveData",
//        data: {
//            Name: $('#PatientName').val(),
//            Name1: $('#Name').val(),
//            Date: $('#Date').val(),
//            Department: $('#Department').val(),
//            Doctor: $('#Doctor').val(),
//            Category: $('#Category').val(),
//            PurposeofVisit: $('#PurposeOfVisit').val(),
//            Remarks: $('#Remarks').val()


//        },
//        type: "POST",
//        dataType: "json",
//        success: function (result) {
//            alert(result);
//            ClearDataListItem();
//        },
//        error: function (errormessage) {
//            //alert(errormessage.responseText);
//        }
//    });
//}

function ClearDataListItem() {
    $('#PatientName,#Name, #Date,#Department, #Doctor, #Category, #PurposeOfVisit, #Remarks').val('');
    $('#SaveBtn').text("Save");
    window.location.reload();
}
function addRowHandlers() {
    var table = document.getElementById("tblHospitalVisit");
    var rows = table.getElementsByTagName("tr");
    for (i = 0; i < rows.length; i++) {
        var currentRow = table.rows[i];
        var createClickHandler =
            function (row) {
                return function () {
                    var cell = row.getElementsByTagName("td")[1];
                    var id = cell.innerHTML;
                    $("#txtPatientName").val(id);
                    $('#modelPatient').modal('hide');
                };
            };
        currentRow.onclick = createClickHandler(currentRow);
    }
}

function saveHistoryVisit_bkp() {

    var BatchNo = $("#BatchNo option:selected").text();
    var cardNo = $("#CardNo").val();
    var PatientName = $("#txtPatientName").val();
    var Department = $("#ddlDepartment option:selected").text();
    var DepartmentId = $("#ddlDepartment option:selected").val();
    var Category = $("#ddlCategory option:selected").val();
    var Doctor = $("#ddlDoctor option:selected").text();
    var DoctorId = $("#ddlDoctor option:selected").val();
    var PurposeOfVisit = $("#txtPurposeVisit").val();
    var Remarks = $("#txtRemarks").val();
    var Date = $("#Datecurrent").val();
    var InPatient = $('#chkInPatient').is(":checked");

    var Amount = $("#txtAmount").val();
    var ReceivedAmount = $("#txtReceivedAmount").val();
    var DueAmount = $("#txtDueAmount").val();
    var ConsultancyDataId = $("#ConsultancyDataId").val();
    var PatientType = $("#PatientType").val();

    //alert(1);
    //alert(url_SaveHospitalVisit);


    if (PatientName.length > 0 && Department.length > 0 && DoctorId.length > 0) {
        $.ajax({
            url: url_SaveHospitalVisit,
            data: {
                PatientName: PatientName, Department: Department, Category: Category,
                Doctor: Doctor, PurposeOfVisit: PurposeOfVisit, Remarks: Remarks,
                Date: Date, GenerateTokenDoctor: DoctorId, BatchNo: BatchNo, PatientType: PatientType,
                CardNo: cardNo, InPatient: InPatient, DoctorId: DoctorId, DepartmentId: DepartmentId, Amount: Amount,
                ReceivedAmount: ReceivedAmount, DueAmt: DueAmount, ConsultancyDataId: ConsultancyDataId,
                PaymentMode: $('#ddlPaymentMode option:selected').val()
            },
            type: "POST",
            dataType: "json",
            success: function (result) {
                console.log("Success", result.id);
                alert(result);
                window.open("/Billing/PrintLastBillReport", '_blank');
                //showModelDialogBox("Alert", result, false, true, "", "Close", "", "", "", "/PatientRegistration/PatientRegistration");
                //location.reload()  // reload the current page
                window.location = "/PatientRegistration/PatientRegistration";
                //location.reload()  // reload the current page
            },
            error: function (errormessage) {
                alert(errormessage.responseText);
            }
        });
    }
    else {
        alert("Please fill the mandatory fields");
    }

}

function saveHistoryVisit() {

    var BatchNo = $("#BatchNo option:selected").text();
    var cardNo = $("#CardNo").val();
    var PatientName = $("#txtPatientName").val();
    var Department = $("#ddlDepartment option:selected").text();
    var DepartmentId = $("#ddlDepartment option:selected").val();
    var Category = $("#ddlCategory option:selected").val();
    var Doctor = $("#ddlDoctor option:selected").text();
    var DoctorId = $("#ddlDoctor option:selected").val();
    var PurposeOfVisit = $("#txtPurposeVisit").val();
    var Remarks = $("#txtRemarks").val();
    var Date = $("#Datecurrent").val();
    var InPatient = $('#chkInPatient').is(":checked");

    var Amount = $("#txtAmount").val();
    var ReceivedAmount = $("#txtReceivedAmount").val();
    var DueAmount = $("#txtDueAmount").val();
    var ConsultancyDataId = $("#ConsultancyDataId").val();
    var PatientType = $("#PatientType").val();

    //alert(1);
    //alert(url_SaveHospitalVisit);


    if (PatientName.length > 0 && Department.length > 0 && DoctorId.length > 0) {
        $.ajax({
            url: url_SaveHospitalVisit,
            data: {
                PatientName: PatientName, Department: Department, Category: Category,
                Doctor: Doctor, PurposeOfVisit: PurposeOfVisit, Remarks: Remarks,
                Date: Date, GenerateTokenDoctor: DoctorId, BatchNo: BatchNo, PatientType: PatientType,
                CardNo: cardNo, InPatient: InPatient, DoctorId: DoctorId, DepartmentId: DepartmentId, Amount: Amount,
                ReceivedAmount: ReceivedAmount, DueAmt: DueAmount, ConsultancyDataId: ConsultancyDataId,
                PaymentMode: $('#ddlPaymentMode option:selected').val()
            },
            type: "POST",
            dataType: "json",
            success: function (result) {
                console.log("Success", result.id);
                alert(result);
                //---x-rnik--commented
                //window.open("/Billing/PrintLastBillReport", '_blank');


                //showModelDialogBox("Alert", result, false, true, "", "Close", "", "", "", "/PatientRegistration/PatientRegistration");
                //location.reload()  // reload the current page
                window.location = "/PatientRegistration/PatientRegistration";
                //location.reload()  // reload the current page
            },
            error: function (errormessage) {
                alert(errormessage.responseText);
            }
        });
    }
    else {
        alert("Please fill the mandatory fields");
    }

}
//$(".test1").click(function (e) {
//    var $row = $(this).closest("tr");        // Finds the closest row <tr> 
//    var name = $row.find("td:nth-child(2)").text();
//    var RegId = $row.find("td:nth-child(3)").text();
//    var id = $row.find("td:nth-child(1)").text();
//    // $("#tblPatientReg").find(".nr");
//    var textName = $("#txtPatientName");
//    textName.val(name);
//    $("#modelPatient").modal('hide');

//    $.ajax({
//        url: "/HospitalVisit/GetLastVisit",
//        data: { id: id, name: name, RegId: RegId },
//        type: "POST",
//        dataType: "json",
//        success: function (data) {
//            if (data != null) {
//                $("#lastVisit").text(data.lastVisit);
//                $("#totalDue").text(data.totalDue);
//                $("#totalDays").text(data.totalDays + " Days")
//            }
//        },
//        error: function (errormessage) {

//        }
//    });
//})
function getPatientDetails() {
    var name = $("#txtName").val();
    $.ajax({
        url: url_getPatientDetails,
        data: { name: name },
        type: "POST",
        dataType: "json",
        success: function (result) {

            $("#tblHospitalVisit tbody").html('');
            if (result.length > 0) {

                htm = '';
                $("#totalRecords").html(result.length);
                $.each(result, function (index, elem) {
                    var count = index + 1;
                    htm += '<tr>';
                    htm += '<td>' + count + '</td>';
                    htm += '<td>' + elem.name + '</td>';
                    htm += '<td>' + (elem.cardNo != null ? elem.cardNo : '-') + '</td>';
                    htm += '<td>' + (elem.batchNo != null ? elem.batchNo : '-') + '</td>';
                    htm += '<td>' + (elem.contactNumber != null ? elem.contactNumber : '-') + '</td>';
                    htm += '</tr>';
                });
                $("#tblHospitalVisit tbody").append(htm);
                addRowHandlers();  // get Name in table row click
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}

function DueAmountCalculation() {
    var amt = $("#txtAmount").val();
    var recamt = $("#txtReceivedAmount").val();
    var dueAmt = parseInt(amt) - parseInt(recamt);
    $("#txtDueAmount").val(dueAmt);
}

function GetConsultancyBill() {

    var doctorId = $("#ddlDoctor").val();
    var departmentId = $("#ddlDepartment").val();

    var PatientType = $("#PatientType").val();
    if (departmentId != "" && PatientType != "" && doctorId != "") {
        $.ajax({
            url: "/HospitalVisit/GetConsultancyAmount",
            data: { departmentId: departmentId, doctorId: doctorId, patientType: PatientType },
            type: "POST",
            dataType: "json",
            success: function (result) {
                if (result.success) {
                    $("#txtAmount").val(result.data.split('$')[0]);
                    $("#txtReceivedAmount").val(result.data.split('$')[0]);
                    DueAmountCalculation();
                    $("#ConsultancyDataId").val(result.data.split('$')[1]);
                    if ($('#DueAmount').val() == 'Nan') {
                        $('#DueAmount').attr('value', 0);
                    }
                } else {
                    alert(result.message);
                }
            },
            error: function (errormessage) {
                //alert(errormessage.responseText);
            }
        });



    }

    //$('#ddlDoctor').select2('focus');
    //$('#ddlDoctor').select2('open');
}

function onDepartmentChange() {
    var department = $("#ddlDepartment").select2('data');
    $.ajax({
        url: "/PatientRegistration/GetDoctorsByDepartment",
        data: { DepartmentName: department[0].text },
        type: "POST",
        dataType: "json",
        success: function (result) {
            $('#ddlDoctor').empty();
            if (result.success) {
                var data = [];
                data.push({ id: 0, text: 'Select Doctor' });
                $.each(result.data, function (idx, item) {
                    data.push({ id: item.staffId, text: item.name })
                });
                $('#ddlDoctor').select2({
                    data: data
                });
                $('#ddlDoctor').select2('focus');
                $('#ddlDoctor').select2('open');
            } else {
                alert(result.message);
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}

function LoadPatientCount() {

    //var doctorID = $("#ddlDoctor option:selected").val();
    var Name = $("#ddlDoctor option:selected").text();
    $.ajax({
        url: "/HospitalVisit/GetTokenByName",
        data: { Name: Name },
        type: "POST",
        dataType: "json",
        success: function (result) {
            $("#countToken").text(result.active);
            $("#inactiveCountToken").text(result.inActive);
            //$("#DoctorToken").text(doctorID);

            btnInPatient();
            // $("#txtDoctorToken").show();
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });

    GetConsultancyBill();
}

function btnInPatient() {
    if ($('#chkInPatient').is(":checked")) {
        $('#txtDoctorCount').css('display', 'none');
    }
    else {
        $('#txtDoctorCount').css('display', 'block');
    }
}