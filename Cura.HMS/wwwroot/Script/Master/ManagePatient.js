function SearchData() {
    $('#tblManagePatient').DataTable().destroy();
    // $('#tblBillingReport').DataTable().ajax.reload();
    LoadData();
}

function GetManagePatientExcelReport() {
    var fromDate = $("#fromDate").val();
    var toDate = $("#toDate").val();
    var batch = $("#selectBatch option:selected").val();
    var category = $("#selecCategory option:selected").val();
    var age = "";
    var sex = "";
    var filterReligion = "";
    var filterDistrict = "";
    var filterTehsil = "";
    var filterVillage = "";

    if (isAdmin == "true") {
        age = $("#filterAge").val();
        sex = $("#filterSex option:selected").val();
        filterReligion = $("#filterReligion option:selected").val();
        filterDistrict = $("#filterDistrict option:selected").val();
        filterTehsil = $("#filterTehsil option:selected").val();
        filterVillage = $("#filterVillage option:selected").val();
    }

    //$.post("/AdmitPatient/GenerateExcelReport?"
    //    + "fromdate=" + JSON.stringify(fromDate)
    //    + "&todate=" + JSON.stringify(toDate)
    //    + "&doctorId=" + JSON.stringify(doctor),
    //    + "&departmentId=" + JSON.stringify(department), function (result) {
    //    });

    window.location = "/ManagePatient/GetManagePatientExcelReport?fromdate=" + fromDate + "&todate=" + toDate + "&age=" + age + "&sex=" + sex + "&religion=" + filterReligion + "&filterDistrict=" + filterDistrict + "&filterTehsil=" + filterTehsil + "&filterVillage=" + filterVillage + "";
}

function LoadData() {
    var fromDate = $("#fromDate").val();
    var toDate = $("#toDate").val();
    var batch = $("#selectBatch option:selected").val();
    var category = $("#selecCategory option:selected").val();
    var age = "";
    var sex ="";
    var filterReligion = "";
    var filterDistrict = "";
    var filterTehsil = "";
    var filterVillage = "";

    if (isAdmin == "true") {
         age = $("#filterAge").val();
         sex = $("#filterSex option:selected").val();
         filterReligion = $("#filterReligion option:selected").val();
         filterDistrict = $("#filterDistrict option:selected").val();
         filterTehsil = $("#filterTehsil option:selected").val();
         filterVillage = $("#filterVillage option:selected").val();
    }

    //$('#tblManagePatient tfoot th').each(function () {
    //    var title = $(this).text();
    //    $(this).html('<input type="text" placeholder="Search ' + title + '" />');
    //});

    var datatable = $("#tblManagePatient").DataTable({
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        //retrieve: true,
        searching: { regex: true },
        ajax: {
            url: "/ManagePatient/GetPatientDetails?fromdate=" + fromDate + "&todate=" + toDate + "&age=" + age + "&sex=" + sex + "&religion=" + filterReligion + "&filterDistrict=" + filterDistrict + "&filterTehsil=" + filterTehsil + "&filterVillage=" + filterVillage + "",
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {                
                return JSON.stringify(data);
            }
        },
        columns: [
            //{ data: "sNo" },
            { data: "name" },
            { data: "cardNo" },
            { data: "batchNo" },
            { data: "title" },
            { data: "careOf" },
            { data: "contactNumber" },
            { data: "address" },
            { data: "age" },
            { data: "sex" },
            { data: "district" },
            { data: "tehsil" },
            { data: "village" },
            { data: "religion" },
            { data: "registeredBy" },
            { data: "editedBy" },  
            {
                data: "isCancelled",
                render: function (data, type, dataToSet) {
                    if (dataToSet.isCancelled == 0) {
                        return 'Active';
                    }
                    else {
                        return 'Cancelled';
                    }
                }
            },
            { data: "cancelledBy" },            
            {
                data: "patientRegistrationId",
                render: function (data, type, dataToSet) {
                    if (isAdmin == "true") {
                        return `<span class="edit-icon"><a href="/PatientRegistration/EditPatientRegistration/${dataToSet.patientRegistrationId}"><img src="/Cura/img/edit.png" alt="Edit Image" height="15px;" width="15px"></a></span>
                            <span class="view-icon"><a href="/ManagePatient/ViewPatient/${dataToSet.patientRegistrationId}"><img src="/Cura/img/view.png" alt="View Image" height="15px;"></a></span>
                            <span class="delete-icon" onclick="OnClickDelete('${dataToSet.name}','${dataToSet.patientRegistrationId}')"><img src="/Cura/img/delete.png" alt="Delete Image" height="15px;"></span>`;
                    }
                    else {
                        var IsPremssion = permissions.filter(x => x.SubModuleName == 'PatientRegistration' && x.ModuleName == 'Reception');
                        var IsEdit = IsPremssion == undefined ? false : (IsPremssion[0].Edit ? true : false);
                        var IsDelete = IsPremssion == undefined ? false : (IsPremssion[0].Delete ? true : false);
                        var IsView = IsPremssion == undefined ? false : (IsPremssion[0].View ? true : false);
                        var html = '';
                        if (IsEdit) {
                            html += `<span class="edit-icon"><a href="/PatientRegistration/EditPatientRegistration/${dataToSet.patientRegistrationId}"><img src="/Cura/img/edit.png" alt="Edit Image" height="15px;" width="15px"></a></span>`;
                        }
                        if (IsDelete) {
                            html += `<span class="delete-icon" onclick="OnClickDelete('${dataToSet.name}','${dataToSet.patientRegistrationId}')"><img src="/Cura/img/delete.png" alt="Delete Image" height="15px;"></span>`;
                        }
                        if (IsView) {
                            html += `<span class="view-icon"><a href="/ManagePatient/ViewPatient/${dataToSet.patientRegistrationId}"><img src="/Cura/img/view.png" alt="View Image" height="15px;"></a></span>`;
                        }
                        return html;
                                
                    }                   
                }
            }
        ],
        columnDefs: [
            { targets: 6, visible: false },
            { targets: 7, visible: false },
            { targets: 8, visible: false },
            { targets: 9, visible: false },
            { targets: 10, visible: false },
            { targets: 11, visible: false },
        ],
        //initComplete: function () {
        //    this.api().columns().every(function () {
        //        var that = this;

        //        $('input', this.footer()).on('keyup change clear', function () {
        //            if (that.search() !== this.value) {
        //                that
        //                    .search(this.value)
        //                    .draw();
        //            }
        //        });
        //    });
        //}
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
                obj.Delete = result[i].edit;
                permissions.push(obj);
            }
        },
        error: function (errormessage) {
        }
    });
}
function OnClickDelete(cardNo, id) {
    showModelDialogBox("Delete Patient: " + cardNo, "Are you Sure ?", true, true, "Delete", "Close", "deletePatient('" + id + "')", "", "", "");
}

function deletePatient(id) {
    $.ajax({
        url: "/PatientRegistration/DeletePatient/",
        data: { id: id },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data) {               
                showModelDialogBox("Success", "Record deleted successfully.", false, true, "", "Close", "", "", "", "");
                SearchData();
            }
            else {
                showModelDialogBox("Alert", "An error occurred while processing your request.", false, true, "", "Close", "", "", "", "");
            }
        },
        error: function (errormessage) {
        }
    });
}