

function updateDueamount() {

    var R = $("#ReceivedAmount").val() == '' ? 0 : $("#ReceivedAmount").val();
    var A = $("#txtAmount").val() == '' ? 0 : $("#txtAmount").val();

    var regex = new RegExp('^[a-zA-Z]');
    if (regex.test(R)) {
        R = 0;
    }
    if (A == '') {
        A = 0;
    }

    var totaldeut = parseFloat(A) - parseFloat(R);
    $("#DueAmount").val(totaldeut);
}

function GetConsultancyBill() {

    var doctorId = $("#ddlDoctor").val();
    var departmentId = $("#ddlDepartment").val();
    var PatientType = $("#PatientType").val();

    if (departmentId != "" && PatientType != "") {
        $.ajax({
            url: "/HospitalVisit/GetConsultancyBill",
            data: { departmentId: departmentId, doctorId: doctorId, patientType: PatientType },
            type: "POST",
            dataType: "json",
            success: function (result) {
                $("#txtAmount").val(result.split('$')[0]);
                $("#ReceivedAmount").val(result.split('$')[0]);
                $("#ConsultancyDataId").val(result.split('$')[1]);
                //$('#ddlDoctor').select2('focus');
                //$('#ddlDoctor').select2('open');
            },
            error: function (errormessage) {
                //alert(errormessage.responseText);
            }
        });
    }
}
function SaveData() {
    var hospitalVisit = {
        Name: $('#PatientName').val(),
        Name1: $('#Name').val(),
        Date: $('#Date').val(),
        Department: $('#Department').val(),
        Doctor: $('#Doctor').val(),
        Category: $('#Category').val(),
        PurposeofVisit: $('#PurposeOfVisit').val(),
        Remarks: $('#Remarks').val(),
        PatientRegistrationId: $('#txtPatientRegistrationId').val(),
    };

    var consultancyBill = {
        PatientRegistrationId: $('#txtPatientRegistrationId').val(),
        TotalAmount: parseFloat($('#txtAmount').val()),
        ReceivedAmount: parseFloat($('#ReceivedAmount').val()),
        ConsultancyBillDataId: $('#ConsultancyBillDataId').val()
    };
    $.ajax({
        url: "/HospitalVisit/SaveData",
        //data: {
        //    Name: $('#PatientName').val(),
        //    Name1: $('#Name').val(),
        //    Date: $('#Date').val(),
        //    Department: $('#Department').val(),
        //    Doctor: $('#Doctor').val(),
        //    Category: $('#Category').val(),
        //    PurposeofVisit: $('#PurposeOfVisit').val(),
        //    Remarks: $('#Remarks').val(),
        //    PatientRegistrationId: $('#txtPatientRegistrationId').val(),

        //},
        data: JSON.stringify({
            data: hospitalVisit,
            tb_ConsultancyBill: consultancyBill
        }),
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
function saveHistoryVisit(patientId = "") {
    debugger
    if ($('#HospitalVisitID').val() == 0 || $('#HospitalVisitID').val() == undefined) {
        var PatientName = $("#txtPatientName").val();
        var PatientRegistrationId = $("#txtPatientRegistrationId").val();
        var Department = $("#ddlDepartment option:selected").text();
        var DepartmentId = $("#ddlDepartment option:selected").val();
        var Category = $("#ddlCategory option:selected").val();
        var Doctor = $("#ddlDoctor option:selected").text();
        var DoctorId = $("#ddlDoctor option:selected").val();
        var PurposeOfVisit = $("#txtPurposeVisit").val();
        var Remarks = $("#txtRemarks").val();
        var Date = $("#Datecurrent").val();
        var CardNo = $("#txtPatientCardNo").val();
        var isFreeConsultation = $('#chkFreeConsultation').is(":checked");
        var ReferedDoctor = "";
        var ReferedDoctorId = "";
        var IsWithoutfile = $('#chkWithoutFile').is(":checked");
        var totalAmount = $('#txtAmount').val();
        var receivedAmount = $('#ReceivedAmount').val();
        var consultancyBillDataId = $('#ConsultancyDataId').val();
        //alert(2);
        //alert(url_SaveHospitalVisit);
        if ($('#chkReferTo').is(":checked")) {
            ReferedDoctor = $("#fromDoctor option:selected").text();
            ReferedDoctorId = $("#fromDoctor option:selected").val();
        }
        if (PatientName.length > 0 && Department.length > 0 && DoctorId.length > 0) {
            var model={
                PatientName: PatientName, Department: Department, Category: Category,
                Doctor: Doctor, PurposeOfVisit: PurposeOfVisit, Remarks: Remarks,
                Date: Date, GenerateTokenDoctor: DoctorId, CardNo: CardNo,
                FreeConsultation: isFreeConsultation, ReferedDoctor: ReferedDoctor,
                DoctorId: DoctorId, DepartmentId: DepartmentId, ReferedDoctorId: ReferedDoctorId,
                PatientRegistrationId: PatientRegistrationId, IsWithoutFile: IsWithoutfile, TotalAmount: totalAmount, ReceivedAmount: receivedAmount, ConsultancyBillDataId: consultancyBillDataId,
                PaymentMode: $('#ddlPaymentMode option:selected').val()
            }
            var balance = {
                TotalAmount: totalAmount,
                ReceivedAmount: receivedAmount,
                ConsultancyBillDataId: consultancyBillDataId
            }
            $.ajax({
                url: url_SaveHospitalVisit,
                data: { data: model, tb_ConsultancyBill: balance },
                type: "POST",
                dataType: "json",
                success: function (result) {
                    alert(result.message);
                    $("#HospitalVisitID").val(result.id);
                    //window.open("/HospitalVisit/PrintReport/" + result.id, '_blank');
                    //  location.replace("/HospitalVisit/Index");

                },
                error: function (errormessage) {
                    //alert(errormessage.responseText);
                }
            });
        }
        else {
            alert("Please fill the mandatory fields");
        }



    }
    else {
        alert('Data already Saved.');
    }
}
$("#ddlWithoutFile").on('change', function () {
    alert('done');
})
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


function GetConsultancyBillData() {
    debugger
    var DoctorId = $("#ddlDoctor").val();
    var DepartmentId = $("#ddlDepartment").val();
    var txtPatientRegistrationId = $("#txtPatientRegistrationId").val();

    if (DepartmentId != "" && DepartmentId != "" && txtPatientRegistrationId) {
        $.ajax({
            url: "/HospitalVisit/GetConsultancyBillData",
            data: { DepartmentId: DepartmentId, DoctorId: DoctorId, PatientRegistrationId: txtPatientRegistrationId },
            type: "POST",
            dataType: "json",
            success: function (result) {
                console.log(result)
                debugger
                $("#txtAmount").val(result.consultancyListName);
                $("#txtAmount").val(result.consultancyListName);
                $("#DueAmount").val(result.dueAmount);
                $("#ReceivedAmount").val(result.receivedAmount);
                $("#txtAmountHidden").val(result.consultancyListName);
                $("#ReceivedAmountHidden").val(result.receivedAmount);
                $("#ConsultancyDataId").val(result.consultancyDataId);
                if (result.receivedAmount==0)
                {
                    $('#chkFreeConsultation').attr('checked', true);
                }
                //var patType = document.getElementById("PatientType");
                //for (var i = 0; i < patType.options.length; i++) {
                //    if (patType.options[i].text == result.patientType) {
                //        $('#PatientType').val(patType.options[i].value).trigger('change');
                //        return;
                //    }

                //}
                //$("#PatientType").val(result.patientType);
              
                //----------------------------commented ---x-rnik
                //if (result.noofDays <= 7) {
                //    $("#btnTokenPrint").focus();
                //    $('#chkFreeConsultation').attr('disabled', false);
                //    $('#chkFreeConsultation').attr('checked', true);
                //    $('#btnSaveHistoryVisit').css('display', 'none');
                //}
                //else {
                //    $("#ReceivedAmount").focus();
                //    $('#chkFreeConsultation').attr('disabled', true);
                //    $('#btnSaveHistoryVisit').css('display', '');

                //}
                //--------------

                var currentDate = new Date();

                const yyyy = currentDate.getFullYear();
                let mm = ('0' + (currentDate.getMonth() + 1)).slice(-2); // Months start at 0!
                let dd = ('0' + currentDate.getDate()).slice(-2);



                var td = yyyy + '' + mm + '' + dd
                //alert(td);
                //alert(result.sFreeTillDate);

                if (td <= result.sFreeTillDate) {
                    //alert('free');
                    $("#btnTokenPrint").focus();
                    $('#chkFreeConsultation').attr('disabled', false);
                    $('#chkFreeConsultation').attr('checked', true);
                    $('#btnSaveHistoryVisit').css('display', 'none');
                }
                else {
                    //alert('paid');

                    //$("#ReceivedAmount").focus();
                    $('#chkFreeConsultation').attr('disabled', true);
                    $('#chkFreeConsultation').attr('checked', false);
                    $('#btnSaveHistoryVisit').css('display', '');

                }

            },
            error: function (errormessage) {
                //alert(errormessage.responseText);
            }
        });
    }
}


function LoadPatientCount() {
    if (searchPatientTypeId == 0) {
        GetConsultancyBillData();
    }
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

            $("#txtDoctorCount").show();
            // $("#txtDoctorToken").show();
            //var type = $("#PatientType").val();
            //if (type == null || type == "" || type == undefined) {
            //    $("#PatientType").select2('focus');
            //    $("#PatientType").select2('open');
            //} else {
            //    $("#ReceivedAmount").focus();
            //}

            if (searchPatientTypeId > 0) {
                $('#PatientType').val(searchPatientTypeId).trigger('change');
                searchPatientTypeId = 0;
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}

function btnFreeConsultation() {
    if ($('#chkFreeConsultation').is(":checked")) {
        $('#btnTokenPrint').css('display', '');
        $('#btnSaveHistoryVisit').css('display', 'none');
        
        $("#txtAmount").val(0);
        $("#ReceivedAmount").val(0);

    }
    else {
        $('#btnTokenPrint').css('display', 'none');
        $('#btnSaveHistoryVisit').css('display', '');
       
        $("#txtAmount").val($("#txtAmountHidden").val());
        $("#ReceivedAmount").val($("#ReceivedAmountHidden").val());
    }
}

function btnTokenPrint() {
    var patientId = $("#txtPatientRegistrationId").val();
    if (patientId != "") {
        window.open('/HospitalVisit/PrintHospitalVisit/' + patientId, '_blank');
        //saveHistoryVisit(patientId);
    }
    else {
        alert('Please select Patient !')
    }
}

function PrintLastBillReport() {
    debugger
    var patientId = $("#txtPatientRegistrationId").val();
    console.log(patientId)
    if (patientId != "") {
        window.open('/Billing/PrintLastBillReport/' + patientId, '_blank');
    }
    else {
        alert('Please select Patient !')
    }
}


function btnReferTo() {
    if ($('#chkReferTo').is(":checked")) {
        $('#divReferTo').css('display', '');
        //$('#btnSaveHistoryVisit').css('display', 'none');
        document.getElementById('labToDoctor').innerHTML = "To Doctor";
        var Consultancy=$("#")
        
    }
    else {
        $('#divReferTo').css('display', 'none');
        //$('#btnSaveHistoryVisit').css('display', '');
        document.getElementById('labToDoctor').innerHTML = "Doctor";
    }
}

function btnWithoutFile() {
    if ($('#chkWithoutFile').is(":checked")) {
        //$('#divReferTo').css('display', '');
        //$('#btnSaveHistoryVisit').css('display', 'none');
        //document.getElementById('labToDoctor').innerHTML = "To Doctor";
    }
    else {
        //$('#divReferTo').css('display', 'none');
        //$('#btnSaveHistoryVisit').css('display', '');
        //document.getElementById('labToDoctor').innerHTML = "Doctor";
    }
}

function GettblPatientVisits(cardNo) {

    $("#tblPatientVisits").DataTable().destroy();
    loadtblPatientVisits(cardNo);
}
// Cancel button click handler
$('#tblPatientVisits').on('click', '.cancel-btn', function () {
    var id = $(this).data('id');

    if (confirm("Are you sure you want to Refund this Reciept ?")) {
        $.ajax({
            url: '/HospitalVisit/SaveRefundConsultancyBill',  // 🔁 Update this with your actual controller & action
            type: 'POST',
            data: { hospitalVisitId: id },
            success: function (response) {
                if (response.success) {
                    alert("Cancelled successfully!");
                    $('#tblPatientVisits').DataTable().ajax.reload(); // Refresh table
                } else {
                    alert("Cancellation failed: " + response.message);
                }
            },
            error: function () {
                alert("Error occurred while cancelling.");
            }
        });
    }
});

function loadtblPatientVisits(cardNo) {

    var value = cardNo == undefined ? 'null' : cardNo;
    if (value == 'null') {
        return;

    }

    $("#tblPatientVisits").DataTable({
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        searching: { regex: true },
        ajax: {
            url: "/HospitalVisit/GetPatientHospitalVisits",
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                data.Value = value;
                return JSON.stringify(data);
            },
            //dataSrc: function (result) {
            //    if (result.data.length > 0) {
            //        var lastVisit = result.data[result.data.length - 1];
            //        $('#ddlDepartment').val(lastVisit.departmentId).trigger('change');
            //        $('#ddlDoctor').val(lastVisit.doctorId).trigger('change');
            //        $('#PatientType').val(lastVisit.patientType).trigger('change');
            //    }
            //    return result;
            //},
        },
        columns: [
            { data: "tb_PatientRegistration.name" },
            { data: "date" },
            { data: "department" },
            { data: "doctor" },
            {
                data: "freeConsultation",
                render: function (data, type, row) {
                    if (data == true) {
                        return 'Yes';
                    }
                    else {
                        return 'No';
                    }
                }
            },
            {
                data: "id",
                render: function (data, type, row) {
                    return '<button class="btn btn-danger btn-sm cancel-btn" data-id="' + data + '"><i class="fa fa-times"></i></button>';
                }
            }
        ]


    });
}


function onPatientTypeChange() {
    GetConsultancyBillData();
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
                if (searchDoctorId > 0) {
                    $('#ddlDoctor').val(searchDoctorId).trigger('change');
                    searchDoctorId = 0;
                } else {
                    //$('#ddlDoctor').select2('focus');
                    //$('#ddlDoctor').select2('open');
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




