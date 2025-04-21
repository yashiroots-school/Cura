
//function testt() {
//    //$('#PatiebtType').val('236');
//    $("#PatiebtType").select2("val", "General");

//};
function ClickConsultancyDataName() {
    $('#ConsultancyDataName').attr("readonly", false);
}
function DeleteRecords(id) {

    var confirmation = confirm("Are you sure you want to delete this record?");

    if (confirmation) {
        $.ajax({
            url: "/ConsultancyBillDataList/DeleteConsultancyList",
            data: { ConsultancyDataId: id },
            //type: "POST",
            dataType: "json",
            async: false,
            success: function (result) {
                alert(result);
                window.location.reload();
            },
            error: function (errormessage) {
                alert(errormessage);
            }
        });
    }
}

function SaveConsultancyList() {
    if ($('#ConsultancyDatatName').val() == "") {
        alert("Please enter the ListName");
        return;
    }
    $.ajax({
        url: "/ConsultancyBillDataList/SaveConsultancyList",
        data: { ConsultancyDataId: $('#ConsultancyDataId').val(), ConsultancyDataName: $('#ConsultancyDataName').val() },
        type: "POST",
        dataType: "json",
        success: function (result) {
            //clearCouncil();
            //var iscode = $.cookie("iscode");
            //if (iscode == "200") {
            $('#ConsultancyDataName').val("").attr("readonly", true);
            alert(result);
            //    $("#mymessage").css("color", "green");
            //    $('#myalertbox').modal({
            //        backdrop: 'static'
            //    });
            //    $("#myalertbox").modal("show");
            //    $.cookie('iscode', null, { path: '/' })
            //}

        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}

function SaveConsultancyListItem() {
    if ($('#ConsultancyListName').val() == "") {
        alert("Please enter the ListName");
        return;
    }

    $.ajax({
        url: "/ConsultancyBillDataList/SaveConsultancyListItem",
        data: {
            ConsultancyDataId: $('#ConsultancyDataId1').val(), ConsultancyListId: $('#ConsultancyListId').val(),
            ConsultancyListName: $('#ConsultancyListName').val(), PatiebtType: $('#PatientType').val(), DepartmentId: $('#DepartmentId').val(), DoctorId: $('#DoctorId').val(), NoofDays: $('#NoofDays').val(), AfterDaysValue: $('#AfterDaysValue').val()
        },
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
    $('#ConsultancyDataId1,#ConsultancyListId,#ConsultancyListName').val('');
    $('#ItemSaveBtnId').text("Save");
    //window.Location = "../DataListItem/DataListItem";
    window.location.reload();

}
function GetConsultancyList(ConsultancyListId) {
    debugger
    $.ajax({
        url: "/ConsultancyBillDataList/GetConsultancyListName",
        data: { ConsultancyListId: ConsultancyListId },
        type: "POST",
        dataType: "json",
        success: function (data) {
            console.log(data)
            if (data != "") {
                $('#ConsultancyDataId1').val(data.consultancyDataId).trigger('change');
                $('#ConsultancyListId').val(data.consultancyListId).trigger('change');
                $('#PatientType').val(data.patiebtType).trigger('change');
                $('#DepartmentId').val(data.departmentId).trigger('change');
                $('#DoctorId').val(data.doctorId).trigger('change');
                $('#ConsultancyListName').val(data.consultancyListName);
                $('#NoofDays').val(data.noofDays);
                $('#AfterDaysValue').val(data.afterDaysValue);
                $('#ItemSaveBtnId').text("Update");
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}