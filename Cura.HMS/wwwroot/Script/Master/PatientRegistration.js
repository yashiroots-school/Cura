//$(function () {
//    $('#company').hide();
//    $('#policy').hide();
//});


function SaveData() {
    var patientName = $('#Name').val();
    var careOf = $('#CareOf').val();
    var patientAge = $('#textAgeValue').val();
    var contactNumber = $('#ContNum').val();
    var address = $('#Address').val();
    var sex = $("input[name='Sex']:checked").val();
    var maritalStatus = $("input[name='MaritalStatus']:checked").val();
    var title = $('#Title').val();

    if (patientName == "" || careOf == "" || patientAge == "" ||
        contactNumber == "" || contactNumber == "" || address == "" || sex == undefined || maritalStatus == undefined
        || title == "") {
        alert("Please fill the mandatory fields");
    }
    else {
        //var imgPatient = document.getElementById('ImgPatient').files[0];
        //var formData = new FormData();

        ////formData.append('name', dogName);

        //formData.append("httpPostedFileBase", imgPatient);

        $.ajax({
            url: "/PatientRegistration/SaveData",
            //processData: false,
            //contentType: false,
            data: {
                Cardno: $('#CardNo').val(),
                BatchNo: $('#BatchNo').val(),//Batch: $('#BatchNo').val(result.Batch), 
                AdmissionDate: $('#AdmissionDate').val(),
                Title: $('#Title').val(),
                Name: $('#Name').val(),
                //  Name1: $('#Name11').val(),
                DOB: $('#DOB').val(),
                Age: $('#textAgeValue').val(),
                ContactNumber: $('#ContNum').val(),
                Sex: $("input[name='Sex']:checked").val(),
                AlternativeNumber: $('#Numb').val(),
                Religion: $('#Religion option:selected').val(),
                BloodGroup: $('#Bloodgroup option:selected').val(),
                Profession: $('#txtProfession').val(),
                ContactPerson: $('#txtContactPerson').val(),
                MaritalStatus: $("input[name='MaritalStatus']:checked").val(),

                //  MaritalStatus:$( //$('#Maritalstatus').val(),
                EmailId: $('#txtEmail').val(),
                AddressDetails: $('#AddDetail').val(),
                District: $('#District').val(),
                City: $('#City').val(),
                Village: $('#Village').val(),

                Address: $('#Address').val(),
                State: $('#State').val(),
                Tehsil: $('#Tehsil').val(),
                Country: $('#Country').val(),
                AadhaarNumber: $('#AadhaarNum').val(),
                PancardNumber: $('#PancardNo').val(),
                Insurance: $('#insurance').val(),
                Institution: $('#institution').val(),
                CompanyName: $('#Insurance').val(),
                PolicyNumber: $('#policynumber').val(),
                ThumbImpression: $('#txtThumb').val(),
                //ImagePatient: "",
                CareOf: $('#CareOf').val(),
                Remarks: $('#txtRemarks').val()
            },
            type: "POST",
            dataType: "json",
            success: function (result) {
                
                alert(result);
                if (window.location.href.includes("EditPatientRegistration")) {
                    var PatientRegistrationId = $('#PatientRegistrationId').val();
                    window.location = "/ManagePatient/ViewPatient/" + PatientRegistrationId;
                }
                else {
                    //todo
                    //window.location = "/PatientRegistration/Billing";
                    //$('#PatientRegistrationId').val();
                    $('#btnTokenPrint').show();
                    $('#btnTokenPrint1').show();
                    btnTokenPrint();
                    window.location.href = url_Home;
                }
            },
            error: function (errormessage) {
                alert(errormessage.responseText);
            }
        });
    }
}
function btnTokenPrint() {
    var patientId = $('#PatientRegistrationId').val();
    //window.location = "/HospitalVisit/PrintHospitalVisit/" + patientId;
    var url = "/HospitalVisit/PrintHospitalVisit/" + patientId;
    window.open(url, '_blank');
    Print();
}
function Print() {
    var url = "/Billing/PrintLastBillReport";
    window.open(url, '_blank');
}
function InsertDataListItem(dataval, id) {
    $.ajax({
        url: "/PatientRegistration/SaveData",
        data: {
            dataval, id
        },
        type: "POST",
        dataType: "json",
        success: function (result) {
            alert(result);
            //ClearDataListItem();
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}

function ClearDataListItem() {

    $('#CardNo,#Name2,#Date1,#Age1,#DateBirth,#Title1,#BatchNo,#Institution,#CompanyName,#PolicyNumber,#Country,#AadhaarNum,#ContNum,#Sex1,#PancardNo,#Numb,#SName,#Bloodgroup,#Profession,#Tehsil,#ContactPerson,#Maritalstatus,#Eid,#AddDetail,#District,#City,#vill,#Address,#State1').val('');
    $('#SaveBtnId').text("Save");
    //window.Location = "../DataListItem/DataListItem";
    window.location.reload();
}
function AssignCardNo() {
    var cardNo = ("PMH/" + $('#BatchNo option:selected').text() + "/" + (patientCountAll + 1) + "");
    $('#CardNo').val(cardNo);
}

function GetDataItem(CardNo) {
    alert();
    $.ajax({
        url: "/PatientRegistration/GetDataListItem",
        data: {
            CardNo: CardNo
        },
        type: "POST",
        dataType: "json",
        success: function (data) {

            if (data != "") {
                $('#CardNo').val(data.cardNo),
                    $('#BatchNo').val(data.Batch),
                    $('#AdmissionDate').val(data.AdmissionDate),
                    $('#Title1').val(data.Title),
                    $('#Name2').val(data.Name),
                    $('#DateBirth').val(data.DOB),
                    $('#Age1').val(data.Age),
                    $('#ContNum').val(data.ContactNumber),
                    $("input[name='Sex']:checked").val(),
                    $('#Numb').val(),
                    $('#SName').val(),
                    $('#Bloodgroup').val(),
                    $('#Profession').val(),
                    $('#ContactPerson').val(),
                    $("input[name='MaritalStatus]:checked").val(),
                    //  MaritalStatus:$( //$('#Maritalstatus').val(),
                    $('#Eid').val(),
                    $('#AddDetail').val(),
                    $('#District').val(),
                    $('#City').val(),
                    $('#vill').val(),
                    $('#Address').val(),
                    $('#State1').val(),
                    $('#Tehsil').val(),
                    $('#Country').val(),
                    $('#AadhaarNum').val(),
                    $('#PancardNo').val(),

                    $('#Institution').val(),
                    $('#CompanyName').val(),
                    $('#PolicyNumber').val()
                $('#SaveBtnId').text("Update");
            }

        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}

function SaveDataListItem(indx) {
    var id = '#DataListId' + indx;
    var item = '#DataListItem' + indx;
    $.ajax({
        url: "/DataListItem/SaveDataListItem",
        data: {
            DataListId: $(id).val(), DataListItemId: $('#DataListItemId').val(), DataListItem: $(item).val()
        },
        type: "POST",
        dataType: "json",
        success: function (result) {
            alert(result);
            if (indx == 1) {
                getDistrictDDl();
            }
            if (indx == 2) {
                getStateDDl();
            }
            if (indx == 3) {
                getCityDDl();
            }
            if (indx == 4) {
                getVillageDDl();
            }
            if (indx == 5) {
                getCountryDDl();
            }
            if (indx == 6) {
                GetTehsil();
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}
function getDistrictDDl() {
    $.ajax({
        url: "/DataListItem/GetDistrict",
        data: "",
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != null) {
                $('#District').empty();
                $("#District").append($("<option/>").val("").text("--Select District--"));
                $.each(data, function (index, elem) {
                    $("#District").append($("<option     />").val(elem.dataListItemId).text(elem.dataListItem));
                });
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}
function getStateDDl() {
    $.ajax({
        url: "/DataListItem/GetState",
        data: "",
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != null) {
                $('#State').empty();
                $("#State").append($("<option/>").val("").text("--Select State--"));
                $.each(data, function (index, elem) {
                    $("#State").append($("<option     />").val(elem.dataListItemId).text(elem.dataListItem));
                });
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}
function getVillageDDl() {
    $.ajax({
        url: "/DataListItem/GetVillage",
        data: "",
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != null) {
                $('#Village').empty();
                $("#Village").append($("<option/>").val("").text("--Select Village--"));
                $.each(data, function (index, elem) {
                    $("#Village").append($("<option     />").val(elem.dataListItemId).text(elem.dataListItem));
                });
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}
function getCityDDl() {
    $.ajax({
        url: "/DataListItem/GetCity",
        data: "",
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != null) {
                $('#City').empty();
                $("#City").append($("<option/>").val("").text("--Select City--"));
                $.each(data, function (index, elem) {
                    $("#City").append($("<option     />").val(elem.dataListItemId).text(elem.dataListItem));
                });
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}
function getCountryDDl() {
    $.ajax({
        url: "/DataListItem/GetCountry",
        data: "",
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != null) {
                $('#Country').empty();
                $("#Country").append($("<option/>").val("").text("--Select Country--"));
                $.each(data, function (index, elem) {
                    $("#Country").append($("<option     />").val(elem.dataListItemId).text(elem.dataListItem));
                });
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}
function GetTehsil() {
    $.ajax({
        url: "/DataListItem/GetTehsil",
        data: "",
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != null) {
                $('#Tehsil').empty();
                $("#Tehsil").append($("<option/>").val("").text("--Select Tehsil--"));
                $.each(data, function (index, elem) {
                    $("#Tehsil").append($("<option     />").val(elem.dataListItemId).text(elem.dataListItem));
                });
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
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

function ClearDataListItem() {
    $('#DataListId1,#DataListItemId,#DataListItem').val('');
    $('#ItemSaveBtnId').text("Save");
    //window.Location = "../DataListItem/DataListItem";
    window.location.reload();
}


function CalculateDOB() {
    var year = $('#ageYear').val();
    var months = $('#ageMonths').val();
    var days = $('#ageDays').val();


    var date = new Date();

    var outputMonth = "";
    var outputDays = "";

    date.setFullYear(date.getFullYear() - year, date.getMonth() - months, date.getDate() - days);

    var monthValue = date.getMonth() + 1;
    if (monthValue > 9) {
        outputMonth = monthValue;
    }
    else {
        outputMonth = "0" + monthValue;
    }

    var daysValue = date.getDate();
    if (daysValue > 9) {
        outputDays = daysValue;
    }
    else {
        outputDays = "0" + daysValue;
    }

    outputDate = date.getFullYear() + "-" + outputMonth + "-" + outputDays;
    $('#textAgeValue').val(year);
    $("#DOB").val(outputDate);
    //CalculateAge();
}

function CalculateAge() {
    var birthDay = document.getElementById("DOB").value;

    var DOB = new Date(birthDay);
    var today = new Date();

    var a = moment(today);
    var b = moment(DOB);

    var years = a.diff(b, 'year');
    b.add(years, 'years');

    var month = a.diff(b, 'months');
    b.add(month, 'months');

    var day = a.diff(b, 'days');

    //var age = today.getTime() - DOB.getTime();
    //var elapsed = new Date(age);

    //var year = today.getFullYear() - DOB.getFullYear();
    //var month = today.getMonth() - DOB.getMonth();
    //var day = today.getDate() - DOB.getDate()

    $('#ageYear').val(years);
    $('#ageMonths').val(month);
    $('#ageDays').val(day);

    $('#textAgeValue').val(years);

}

function SaveInstitute() {
    var name = $("#txtInstitute").val();
    if (name != null && name != "") {
        $.ajax({
            url: "/PatientRegistration/SaveInstitute",
            data: {
                name: name
            },
            type: "POST",
            dataType: "json",
            success: function (result) {
                alert(result);
                //ClearDataListItem();
            },
            error: function (errormessage) {
                //alert(errormessage.responseText);
            }
        });
    }
}
function SaveInsuranceDetails() {
    var name = $("#txtInsurance").val();
    if (name != null && name != "") {
        $.ajax({
            url: "/PatientRegistration/SaveInsurance",
            data: {
                name: name
            },
            type: "POST",
            dataType: "json",
            success: function (result) {
                alert(result);
                // ClearDataListItem();
            },
            error: function (errormessage) {
                //alert(errormessage.responseText);
            }
        });
    }
}