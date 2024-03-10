function SaveData() {

    $.ajax({
        url: "/Staff/SaveData",
        data: {
            StaffId: $('#StaffId').val(),
            StaffName: $('#StaffName').val()
        },
        type: "POST",
        dataType: "json",
        success: function (result) {
            alert(result);
            ClearDataListItem();
        },
        error: function (errormessage) {

        }
    });
}
function ClearDataListItem() {
    $('#StaffId, #StaffName').val();
    $('#SaveBtn').text("Save");
    window.location.reload();
}
$('#AddEducation').click(function () {
    var selectQualification = '';
    selectQualification += '<select id="Qualification' + educationCount + '" class="form-control"><option val="">Select Qualification</option>';
    $.each(educationalQualification, function (index, elem) {
        selectQualification += '<option val=' + elem.dataListItem + '>' + elem.dataListItem + '</option>';
    });
    selectQualification += '</option>';
    var myvar = '<tr>' + '<td style="padding-left: 10px;' + 'padding-right: 10px;">' + '<div class="sexbox">' +
        ' <input type="checkbox" class="form-control">' +
        ' </div>' +
        ' </td>' +
        // ' <td><input type="text" id="EducationSno' + educationCount + '" class="form-control"></td>' +
        ' <td name="Qualification[' + educationCount + ']">' + selectQualification + '</td>' +
        ' <td name="RegNo[' + educationCount + ']" ><input type="text" id="RegNo' + educationCount + '" class="form-control"></td>' +

        ' <td name="EduPlace[' + educationCount + ']" ><input type="text" id="EduPlace' + educationCount + '" class="form-control"></td>' +
        ' <td><input type="file" id="EduDocument' + educationCount + '" name="std_pic" class="form-control" /></td>' +
        ' </tr>';
    $("#tblEducationDetails tbody").append(myvar);
    educationCount++;
});
$('#RemoveEducation').click(function () {
    $('#tblEducationDetails tr:last').remove();
    educationCount--;
});

$("#AddWorkExperience").click(function () {

    var myvar = '<tr>' +
        '<td style="padding-left: 10px;' +
        'padding-right: 10px;">' +
        '<div class="sexbox">' +
        '<input type="checkbox" class="form-control" id="no2" name="defaultExampleRadios">' +
        '</div>' +
        '</td>' +
        // '<td><input type="text" id="WorkSno' + workDetailsCount + '" class="form-control"></td>' +
        '<td><input type="text" id="OrganizationName' + workDetailsCount + '" class="form-control"></td>' +
        '<td><input type="date" id="FromDate' + workDetailsCount + '" class="form-control"></td>' +
        '<td><input type="date" id="ToDate' + workDetailsCount + '" class="form-control"></td>' +
        '<td><input type="text" id="WorkPlace' + workDetailsCount + '" class="form-control"></td>' +
        '<td><input type="file"  id="WorkDocument' + workDetailsCount + '" name="std_pic" class="form-control" /></td>' +
        '</tr>';

    $("#tblWorkExperience tbody").append(myvar);
    workDetailsCount++;
})
$("#RemoveWorkExperience").click(function () {
    $('#tblWorkExperience tr:last').remove();
    workDetailsCount--;
})
$("#AddDocument").click(function () {

    var myvar = '<tr>' +
        '<td style="padding-left: 10px;' +
        'padding-right: 10px;">' +
        '<div class="sexbox">' +
        '<input type="checkbox" class="form-control" id="no2" name="defaultExampleRadios">' +
        '</div>' +
        '</td>' +
        '<td>' +
        '<select class="form-control" id="ddlSelectDocument' + documentCount + '">' +
        '<option disabled selected value="">Select Document</option>' +
        '<option value="Adarcard">Adarcard</option>' +
        '<option value="Pancard">Pancard</option>' +
        '<option value="Passport">Passport</option>' +
        '</select>' +
        '</td>' +
        //'<td><input type="text" id="txtDocument' + documentCount + '" class="form-control"></td>' +
        '<td><input type="file" id="ddlDocument' + documentCount + '" name="std_pic" class="form-control" /></td>' +
        '</tr>';
    $("#tblDocument tbody").append(myvar);
    documentCount++;

})
$("#RemoveDocument").click(function () {
    $('#tblDocument tr:last').remove();
    documentCount--;
})
function SaveData() {
    var Id = $("#StaffId").val();
    var DateOfJoining = $("#DateOfJoin").val();
    var StaffName = $("#StaffName").val();
    var SurName = $("#SurName").val();
    var DateOfBirth = $("#DateOfBirth").val();
    var BloodGroup = $("#BloodGroup option:selected").val();
    var PhoneNumber = $("#PhoneNo").val();
    var EmailId = $("#EmailID").val();
    var Place = $("#Place").val();
    var Address = $("#Address").val();
    var EmployeeId = $("#EmpId").val();
    var Gender = "";

    
    if ($('#Male').is(":checked") == true) {
        Gender = "Male";
    }
    if ($('#Female').is(":checked") == true) {
        Gender = "Female";
    }
    if ($('#Others').is(":checked") == true) {
        Gender = "Others";
    }
    if (DateOfJoining == "" || SurName == "" || StaffName == "" ||
        PhoneNumber == "" || Place == "" || Address == "" || Gender == "") {
        alert("Please fill the mandatory fields");
        return;
    }
    if (EmployeeId == "") {
        EmployeeId = 0;
    }
    var staffDetails = new Array();
    var staff = {};
    staff.Id = Id;
    staff.DateOfJoining = DateOfJoining;
    staff.StaffName = StaffName;
    staff.SurName = SurName
    staff.DateOfBirth = DateOfBirth;
    staff.BloodGroup = BloodGroup;
    staff.PhoneNumber = PhoneNumber;
    staff.EmailId = EmailId;
    staff.Place = Place;
    staff.Address = Address;
    staff.Gender = Gender;
    staff.EmployeeId = EmployeeId;
    if ($("#staffImage").get(0).files.length != 0) {
        staff.Image = $("#staffImage").get(0).files[0].name;
    }
    staffDetails.push(staff);

    var educationDetails = new Array();
    var workDetails = new Array();
    var documentDetails = new Array();

    for (var i = 0; i < educationCount; i++) {
        var education = {};
        education.Qualification = $("#Qualification" + i + " option:selected").val();
        education.RegNo = $("#RegNo" + i).val();
        //education.BoardAndUniversity = $("#BoardAndUniversity" + i).val();
        education.Place = $("#EduPlace" + i).val();
        education.Document = $("#EduDocument" + i).val();
        if (education.Qualification.length > 0) {
            educationDetails.push(education);
        }
    }
    for (var i = 0; i < workDetailsCount; i++) {
        var work = {};
        work.OrganizationName = $("#OrganizationName" + i).val();
        work.FromDate = $("#FromDate" + i).val();
        work.ToDate = $("#ToDate" + i).val();
        work.Place = $("#WorkPlace" + i).val();
        work.Document = $("#WorkDocument" + i).val();

        if (work.OrganizationName.length > 0) {
            workDetails.push(work);
        }
    }

    for (var i = 0; i < documentCount; i++) {
        var document = {};
        document.Type = $("#ddlSelectDocument" + i + " option:selected").val();
        document.Document = $('#ddlDocument' + i).val();

        if (document.Type.length > 0) {
            documentDetails.push(document);
        }
    }

    var formData = new FormData();
    if ($("#staffImage").get(0).files != undefined) {
        var fileUpload = $("#staffImage").get(0);
        formData.append("image", fileUpload.files[0]);
    }
    for (var i = 0; i < educationCount; i++) {
        if ($("#EduDocument" + i).get(0).files != undefined) {
            var fileUpload = $("#EduDocument" + i).get(0);
            formData.append("image", fileUpload.files[0]);
        }
    }
    for (var i = 0; i < workDetailsCount; i++) {
        if ($("#WorkDocument" + i).get(0).files != undefined) {
            var fileUpload = $("#WorkDocument" + i).get(0);
            formData.append("image", fileUpload.files[0]);
        }
    }
    for (var i = 0; i < documentCount; i++) {
        if ($("#ddlDocument" + i).get(0).files != undefined) {
            var fileUpload = $("#ddlDocument" + i).get(0);
            formData.append("image", fileUpload.files[0]);
        }
    }
    formData.append("staff", JSON.stringify(staffDetails));
    formData.append("educationDetail", JSON.stringify(educationDetails));
    formData.append("workDetail", JSON.stringify(workDetails));
    formData.append("documentDetail", JSON.stringify(documentDetails));

    $.ajax({
        url: "/Staff/AddStaffDetails",
        data: formData,
        type: "POST",
        contentType: false,
        processData: false,
        success: function (result) {
            window.location.reload();
            alert("Data Saved Successfully");
        },
        error: function (errormessage) {

        }
    });

    //$.post("/Staff/AddStaffDetails?staff=" + JSON.stringify(staffDetails) + "&educationDetail=" + JSON.stringify(educationDetails) + "&workDetail=" + JSON.stringify(workDetails) + "&documentDetail=" + JSON.stringify(documentDetails), function (result) {
    //    window.location.reload();
    //    alert("Data Saved Successfully");
    //});
}
function LoadCurrentDate1() {
    //Load Date's in Page Load Time
    var date = new Date();
    var getdateformat, getmonthformat;
    if (date.getDate() < 10) {
        getdateformat = "-0" + date.getDate();
    }
    else {
        getdateformat = "-" + date.getDate();
    }
    if ((date.getMonth() + 1) < 10) {
        getmonthformat = "-0" + (date.getMonth() + 1);
    }
    else {
        getmonthformat = "-" + date.getMonth() + 1;
    }
    var currentDate = date.getFullYear() + getmonthformat + getdateformat;
    document.getElementById("DateOfBirth").value = currentDate;
    document.getElementById("DateOfJoin").value = currentDate;
}

function stringifyFileObject(file) {
    const obj = {
        lastModified: file.lastModified,
        name: file.name,
        size: file.size,
        type: file.type,
        webkitRelativePath: file.webkitRelativePath,
    }

    return obj;
}

