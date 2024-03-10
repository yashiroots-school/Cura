var editedLabValues = "";
$('input[type="checkbox"]').click(function () {
    var checkedInvestigation = [];
    var existingTable = [];

    $('#InvestigationListName input:checked').each(function () {
        checkedInvestigation.push($(this).data('listid'));
    });

    if (checkedInvestigation.length > 0) {
        $('#btnSaveLabDetails').css('display', 'inline-block');
    }
    else {
        $('#btnSaveLabDetails').css('display', 'none');
    }

    $('#InvestigationDetails .discharge-border').each(function () {
        var id = $(this).data('investigationtable');
        if (!checkedInvestigation.includes(id)) {
            $(this).remove();
            $('#tabs_Menu a').each(function () {
                if ($(this).attr("href").includes(id)) {
                    $(this).parent().remove();
                }
            });
            $('#tabs_Menu li').removeClass("active");
            $('#InvestigationDetails .discharge-border').removeClass("active");
            $('#tabs_Menu li').first().addClass("active");
            $('#InvestigationDetails .discharge-border').first().addClass("active");
        }
        existingTable.push($(this).data('investigationtable'));
    });

    var excluded = $(checkedInvestigation).not(existingTable);
    var result = excluded.get();

    if (result.length > 0) {
        $.ajax({
            url: "/Investigation/GetInvestigationDataList",
            data: { InvestigationListId: result },
            type: "POST",
            dataType: "json",
            success: function (result) {
                Array.prototype.forEach.call(result.data, item => {
                    $('#InvestigationTableTemplate').tmpl(item).appendTo('#InvestigationDetails');
                    $('#InvestigationTabTemplate').tmpl(item).appendTo('#tabs_Menu');
                });
                $('#tabs_Menu li').removeClass("active");
                $('#InvestigationDetails .discharge-border').removeClass("active");
                $('#tabs_Menu li').first().addClass("active");
                $('#InvestigationDetails .discharge-border').first().addClass("active");

            },
            error: function (errormessage) {

            }
        });
    }
});

function saveLabDetails() {
    var labInvestigation = {};
    var nonPMHPatient = {};
    var isNonPmhPatient = $('#btnNonPMHPatient').is(":checked");

    nonPMHPatient.name = "";
    nonPMHPatient.age = "";
    nonPMHPatient.sex = "";
    nonPMHPatient.contactNumber = "";
    nonPMHPatient.doctor = "";
    //nonPMHPatient.department = "";

    labInvestigation.patientRegistrationId = "";
    labInvestigation.doctor = "";
    labInvestigation.department = "";

    if (isNonPmhPatient) {
        nonPMHPatient.name = $('#nonPmhPatientName').val();
        nonPMHPatient.age = $('#nonPmhAge').val();
        nonPMHPatient.sex = $('#NonPmhMale').is(":checked") ? "Male" : "Female";
        nonPMHPatient.contactNumber = $('#nonPmhContactNo').val();
        nonPMHPatient.doctor = $('#nonPmhDoctor').val();
        //nonPMHPatient.department = $('#nonPmhDepartment').val();
    }
    else {
        labInvestigation.patientRegistrationId = $('#txtPatientRegistrationId').val();
        labInvestigation.doctor = $("#ddlDoctor option:selected").val();
        labInvestigation.department = $("#ddlDepartment option:selected").val();
    }

    var labInvestigationDetails = new Array();

    $('#InvestigationDetails input').each(function () {
        var labInvestigationDetail = {};
        var id = $(this)[0].id;
        //if ($(this).val().length > 0 && editedLabValues.indexOf(id) != -1) {
            labInvestigationDetail.investigationDataId = this.id;
            labInvestigationDetail.result = $(this).val();
            labInvestigationDetails.push(labInvestigationDetail);
        //}
    });
    if (labInvestigationDetails.length == 0) {
        alert("Please lab investigation details");
        return;
    }
    if ((!isNonPmhPatient && (labInvestigation.patientRegistrationId.length == 0 ||
        labInvestigation.doctor.length == 0 ||
        labInvestigation.department.length == 0
    ))
        || (isNonPmhPatient && (nonPMHPatient.name.length == 0 ||
            nonPMHPatient.age.length == 0 ||
            nonPMHPatient.sex.length == 0 ||
            nonPMHPatient.contactNumber == 0 ||
            nonPMHPatient.doctor == 0))) {
        alert('Please fill the mandatory fields');
    }
    else {
        $.ajax({
            url: "/Investigation/SaveLabDetails",
            data: {
                strLabInvestigation: JSON.stringify(labInvestigation),
                strLabInvestigationDetails: JSON.stringify(labInvestigationDetails),
                strNonPmhPatient: JSON.stringify(nonPMHPatient),
                isNonPmhPatient: isNonPmhPatient
            },
            type: "POST",
            dataType: "json",
            success: function (result) {
                alert(result.message);
                window.open("/Investigation/PrintLabReport/" + result.id, "_blank");
                location.reload();
            },
            error: function (errormessage) {
                alert('Error occured !');
            }
        });
    }
}

function btnNonPMHPatient() {
    if ($('#btnNonPMHPatient').is(":checked")) {
        $('#nonPmhPatient').css('display', 'block');
        $('#pmhPatient').css('display', 'none');
    }
    else {
        $('#nonPmhPatient').css('display', 'none');
        $('#pmhPatient').css('display', 'block');
    }
}
function Edited(x) {
    if (editedLabValues.indexOf(x) == -1) {
        editedLabValues = editedLabValues + x + ',';
    }
}