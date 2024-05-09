function LoadCurrentDate() {
    var outputDate = "";
    var currentMonth = "";
    var currentDate = "";

    var date = new Date();

    var intMonth = date.getMonth() + 1;
    var intDate = date.getDate();

    if (intMonth > 9) {
        currentMonth = intMonth;
    }
    else {
        currentMonth = "0" + intMonth;
    }

    if (intDate > 9) {
        currentDate = intDate;
    }
    else {
        currentDate = "0" + intDate;
    }

    outputDate = date.getFullYear() + "-" + currentMonth + "-" + currentDate;
    document.getElementById("AdmitDate").value = outputDate;
}
function saveBilling() {
  
    var Name = $("#txtPatientName").val();
    var CardNo = $("#CardNo").val();
    var Gender = "";
    if ($('#Male').is(":checked") == true) {
        Gender = "Male";
    }
    if ($('#Female').is(":checked") == true) {
        Gender = "Female";
    }
    if ($('#Other').is(":checked") == true) {
        Gender = "Other";
    }

    var Age = $("#age").val();
    var Department = $("#Department option:selected").val();
    var Doctor = $("#Doctor option:selected").val();
    var Date = $("#AdmitDate").val();
    var IDBINumber = $("#IDBINumber").val();
    var BedNo = $("#hdnBedId").val();
    var SelectBed = $("#selectBed").val();
    var RoomType = $("#RoomType").val();
    var patientRegistrationId = $("#txtPatientRegistrationId").val();
    var language = $('#language option:selected').val();
    var roomNo = $('#RoomNo').val();
    var contactNum = $("#ContNum").val();
    var careOf = $("#CareOf").val();
    var aadhar = $("#AadhaarNum").val();
    var address = $("#Address").val();
    let institution = $('#Institution').val();
    let insurance = $('#Insurance').val();
    let policyNumber = $('#policynumber').val();
    let title = $("#Title").val();
    if (CardNo == "" || CardNo == undefined) {
        alert("Please Select Card No");
        return;
    }
    if (SelectBed == "" || SelectBed == undefined) {
        alert("Please Select Bed");
        return;
    }
    $("#btnSave").css('display', 'none');
    $.ajax({
        url: '/AdmitPatient/AddAdmitPatient',
        data: {
            Name: Name, CardNo: CardNo, Gender: Gender, Age: Age, DepartmentId: Department, DoctorId: Doctor, Date: Date, IDBINumber: IDBINumber, BedNo: BedNo, SelectBed: SelectBed, RoomType: RoomType,
            patientRegistrationId: patientRegistrationId, language: language, roomNo: roomNo
            , ContactNum: contactNum, Title: title, CareOf: careOf, Aadhaar: aadhar, Address: address, institution: institution, insurance: insurance, policyNumber: policyNumber
        },
        type: "POST",
        dataType: "json",
        success: function (result) {
            window.location.reload();
            alert(result);
        },
        error: function (errormessage) {

        }
    });
}

function ShowInsurance() {
    $('#company').show();
    $('#policy').show();
    $('#institute').hide();

}

function ShowInstitution() {
    $('#company').hide();
    $('#policy').hide();
    $('#institute').show();

}