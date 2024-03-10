function SearchData() {
    $('#tblManageInvestigation').DataTable().destroy();
    // $('#tblBillingReport').DataTable().ajax.reload();
    LoadData();
}


function LoadData() {
    var fromDate = $("#fromDate").val();
    var toDate = $("#toDate").val();

    $("#tblManageInvestigation").DataTable({
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        //retrieve: true,
        searching: { regex: true },
        ajax: {
            url: "/Investigation/GetInvestigationDetails?fromdate=" + fromDate + "&todate=" + toDate + "&name=" + name + "",
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },
        columns: [
            {
                data: "tb_PatientRegistration.name",
                render: function (data, type, dataToSet) {
                    if (dataToSet.tb_PatientRegistration != null) {
                        return `${dataToSet.tb_PatientRegistration.name}`;
                    }
                    else {
                        return `${dataToSet.tb_NonPMHPatient.name}`;
                    }
                }
            },
            {
                data: "tb_PatientRegistration.cardNo",
                render: function (data, type, dataToSet) {
                    if (dataToSet.tb_PatientRegistration != null) {
                        return `${dataToSet.tb_PatientRegistration.cardNo}`;
                    }
                    else {
                        return `${dataToSet.tb_NonPMHPatient.nonPMHPatientId}`;
                    }
                }
            },
            { data: "date" },
            { data: "doctor" },
            { data: "department" },
            {
                data: "labInvestigationId",
                render: function (data, type, dataToSet) {
                    if (isAdmin == "true") {
                        return `<span class="edit-icon"><a href="/Investigation/EditLabInvestigation/${dataToSet.labInvestigationId}"><img src="/Cura/img/edit.png" alt="Edit Image" height="15px;" width="15px"></a></span>
                            <span class="print-icon"><a href="/Investigation/PrintLabReport/${dataToSet.labInvestigationId}" target="_blank"><img src="/Cura/img/print.svg" alt="View Image" height="15px;"></a></span>
                            <span class="delete-icon" style="display:none" onclick="OnClickDelete('${dataToSet.name}','${dataToSet.patientRegistrationId}')"><img src="/Cura/img/delete.png" alt="Delete Image" height="15px;"></span>`;
                    }
                    else {

                        var IsPremssion = permissions.filter(x => x.SubModuleName == 'ManageInvestigation' && x.ModuleName == 'Lab');
                        var IsEdit = IsPremssion == undefined ? false : (IsPremssion[0].Edit ? true : false);
                        var IsView = IsPremssion == undefined ? false : (IsPremssion[0].View ? true : false);
                        var IsDelete = IsPremssion == undefined ? false : (IsPremssion[0].Delete ? true : false);

                        var html = '';
                        if (IsEdit) {
                            html += `<span class="edit-icon"><a href="/Investigation/EditLabInvestigation/${dataToSet.labInvestigationId}"><img src="/Cura/img/edit.png" alt="Edit Image" height="15px;" width="15px"></a></span>`;
                        }
                        if (IsDelete) {
                            html += '<span class="delete-icon" style="display:none" onclick="OnClickDelete('${dataToSet.name}','${dataToSet.patientRegistrationId}')"><img src="/Cura/img/delete.png" alt="Delete Image" height="15px;"></span>`;
                        }
                        if (IsView) {
                            html += `<span class="print-icon"><a href="/Investigation/PrintLabReport/${dataToSet.labInvestigationId}" target="_blank"><img src="/Cura/img/print.svg" alt="View Image" height="15px;"></a></span>`;
                        }
                        return html;
                    }                    
                }
            }
        ]
    });


}

function LoadLabFromToDate() {
    //Load Date's in Page Load Time
    var today = new Date();
    let yyyy = today.getFullYear();
    let mm = today.getMonth() + 1; // Months start at 0!
    let dd = today.getDate();

    if (dd < 10) dd = '0' + dd;
    if (mm < 10) mm = '0' + mm;

    let formattedToday = yyyy + '-' + mm + '/' + dd;


    document.getElementById("fromDate").value = formattedToday;
    document.getElementById("toDate").value = formattedToday;
}