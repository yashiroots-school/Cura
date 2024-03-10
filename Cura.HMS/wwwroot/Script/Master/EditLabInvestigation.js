$(document).ready(function () {
    if (labInvestigation != null) {
        if (labInvestigation.patientRegistrationId != null) {
            $('#nonPmhPatient').css('display', 'none');
            $('#pmhPatient').css('display', 'block');

            $('#txtPatientRegistrationId').val(labInvestigation.tb_PatientRegistration.patientRegistrationId);
            $('#txtPatientName').val(labInvestigation.tb_PatientRegistration.name);
            $('#age').val(labInvestigation.tb_PatientRegistration.age);
            $('#CardNo').val(labInvestigation.tb_PatientRegistration.cardNo);

            var sex = labInvestigation.tb_PatientRegistration.sex;
            if (sex.toUpperCase() == "MALE") {
                $('#Male').prop('checked', true);
            }
            else {
                $('#Female').prop('checked', true);
            }

            $("#ddlDoctor option").each(function () {
                if ($(this).val() == labInvestigation.doctor) {
                    $(this).attr('selected', 'selected');
                }
            });

            $("#ddlDepartment option").each(function () {
                if ($(this).val() == labInvestigation.department) {
                    $(this).attr('selected', 'selected');
                }
            });
        }
        else {
            $('#nonPmhPatient').css('display', 'block');
            $('#pmhPatient').css('display', 'none');
            $('#btnNonPMHPatient').prop('checked', true);

            $('#nonPmhPatientName').val(labInvestigation.tb_NonPMHPatient.name);
            $('#nonPmhAge').val(labInvestigation.tb_NonPMHPatient.age);
            $('#nonPmhContactNo').val(labInvestigation.tb_NonPMHPatient.contactNumber);
            $('#nonPmhDoctor').val(labInvestigation.tb_NonPMHPatient.doctor);

            var sex = labInvestigation.tb_NonPMHPatient.sex;
            if (sex.toUpperCase() == "MALE") {
                $('#NonPmhMale').prop('checked', true);
            }
            else {
                $('#NonPmhFemale').prop('checked', true);
            }
        }
    }

    if (investigationListId != null && investigationListId.length > 0) {
        $('#InvestigationListName input').each(function () {
            if (investigationListId.includes($(this).data('listid'))) {
                $(this).prop('checked', true);
            }
        });

        Array.prototype.forEach.call(investigationDataList.value.data, item => {
            $('#InvestigationTableTemplate').tmpl(item).appendTo('#InvestigationDetails');
            $('#InvestigationTabTemplate').tmpl(item).appendTo('#tabs_Menu');
        });
        $('#tabs_Menu li').removeClass("active");
        $('#InvestigationDetails .discharge-border').removeClass("active");
        $('#tabs_Menu li').first().addClass("active");
        $('#InvestigationDetails .discharge-border').first().addClass("active");

        $('#btnSaveLabDetails').css('display', 'inline-block');

        loadOldData();
    }
});

function loadOldData() {
    $('#InvestigationDetails input').each(function () {
        var inputItem = $(this);
        var value = $.map(labInvestigationDetails, function (labInvestigationDetail) {
            if (labInvestigationDetail.investigationDataId == inputItem[0].id) {
                inputItem[0].value = labInvestigationDetail.result;
            }
        });
    });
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
                loadOldData();
            },
            error: function (errormessage) {

            }
        });
    }

});

function saveLabDetails() {
    var labInvestigationId = $('#labInvestigationId').val();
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

        if ($(this).val().length > 0) {
            labInvestigationDetail.investigationDataId = this.id;
            labInvestigationDetail.result = $(this).val();
            labInvestigationDetails.push(labInvestigationDetail);
        }
    });

    if ((!isNonPmhPatient && (labInvestigation.patientRegistrationId.length == 0 ||
        labInvestigation.doctor.length == 0 ||
        labInvestigation.department.length == 0 ||
        labInvestigationDetails.length == 0))
        || (isNonPmhPatient && (nonPMHPatient.name.length == 0 ||
            nonPMHPatient.age.length == 0 ||
            nonPMHPatient.sex.length == 0 ||
            nonPMHPatient.contactNumber == 0 ||
            nonPMHPatient.doctor == 0))) {
        alert('Please fill the mandatory fields');
    }
    else {
        $.ajax({
            url: "/Investigation/SaveEditedLabDetails",
            data: {
                labInvestigationId: labInvestigationId,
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