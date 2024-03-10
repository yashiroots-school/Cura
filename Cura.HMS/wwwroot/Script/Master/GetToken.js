function SearchData() {
    var fromDate = $("#fromDate").val();
    var toDate = $("#toDate").val();
    var batch = $("#selectBatch option:selected").val();
    var cardNo = $("#txtCardNo").val();
    $.ajax({
        url: url_getToken,
        data: { fromDate: fromDate, toDate: toDate, batch: batch, cardNo: cardNo },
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
                    htm += '<td>' + elem.patientName + '</td>';
                    htm += '<td>' + (elem.tokenNo != null ? elem.tokenNo : '-') + '</td>';
                    htm += '<td>' + (elem.department != null ? elem.department : '-') + '</td>';
                    htm += '<td><a href="/HospitalVisit/PrintReport/' + elem.cardNo + '" target="_blank"><img src="/Cura/img/print.svg" alt="print" width="20px;"></a>';
                    htm += '</td></tr>';
                });
                $("#tblHospitalVisit tbody").append(htm);
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}
$(document).ready(function () {
    var todayDate = $("#Datecurrent").val();
    LoadData(todayDate, todayDate);
})
function GetDataDateWise() {
    var fromDate = $("#fromDate").val();
    var toDate = $("#toDate").val();
    $('#tblHospitalVisit').DataTable().destroy();
    // $('#tblBillingReport').DataTable().ajax.reload();
    LoadData(fromDate, toDate);
}
showPage = function (page) {
    $(".line-content").hide();
    $(".line-content").each(function (n) {
        if (n >= pageSize * (page - 1) && n < pageSize * page)
            $(this).show();
    });
}

showPage(1);

$("#pagin li a").click(function () {
    $("#pagin li a").removeClass("current");
    $(this).addClass("current");
    showPage(parseInt($(this).text()))
});
function LoadData(fromDate, toDate) {
    $("#tblHospitalVisit").DataTable({
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        searching: { regex: true },
        ajax: {
            url: "/HospitalVisit/LoadTable?fromdate=" + fromDate + "&todate=" + toDate + "",
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },
        columns: [
            { data: "patientName" },
            { data: "careOf" },
            { data: "address" },
            { data: "tokenNo" },
            { data: "department" },
            { data: "doctor" },
            { data: "generateTokenDoctor" },
            { data: "contactNo" },
            {
                data: "id",
                render: function (data, type, dataToSet) {
                    if (isAdmin == "true") {
                        return `<span class="edit-icon" onclick="editDoctor(${dataToSet.id},'${dataToSet.doctor}','${dataToSet.department}')"><img src="/Cura/img/edit.png" alt="Edit Image" height="15px;" width="15px"></span>
                                <span class="print-icon"><a href="/HospitalVisit/PrintReport/${data}"><img src="/Cura/img/print.svg" alt="Edit Image" height="15px;" width="15px"></a></span>`;
                    }
                    else {
                        
                        var IsPremssion = permissions.filter(x => x.SubModuleName == 'OutPatient' && x.ModuleName == 'Reception');
                        var IsEdit = IsPremssion == undefined ? false : (IsPremssion[0].Edit ? true : false);
                        var IsView = IsPremssion == undefined ? false : (IsPremssion[0].View ? true : false);
                        var html = '';
                        if (IsEdit) {
                            html += `<span class="edit-icon" onclick="editDoctor(${dataToSet.id},'${dataToSet.doctor}','${dataToSet.department}')"><img src="/Cura/img/edit.png" alt="Edit Image" height="15px;" width="15px"></span>`;
                        }
                        if (IsView) {
                            html += `<span class="print-icon"><a href="/HospitalVisit/PrintReport/${data}"><img src="/Cura/img/print.svg" alt="Edit Image" height="15px;" width="15px"></a></span>`;
                        }
                        return html;
                    }
                }
            }
        ]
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
function editDoctor(id, currentDoctor, currentDepartment) {

    $.ajax({
        url: "/HospitalVisit/GetDoctorList",
        type: "POST",
        dataType: "json",
        success: function (result) {
            result['id'] = id;
            result['doctor'] = currentDoctor;
            result['department'] = currentDepartment;
            var bodyHtml = $("<div />").append($('#modelEditHospitalVisit').tmpl(result)).html();
            showModelDialogBox("Change Doctor", bodyHtml, true, true, "Save", "Close", "saveEditDoctor(" + id + ",'" + currentDoctor + "','" + currentDepartment + "')", "", "", "");

            $('#editDoctorField').select2();
            $('#editDepartField').select2();
        },
        error: function (errormessage) {

        }
    });

};

function saveEditDoctor(id, currentDoctor, currentDepartment) {

 

    var saveflag = 1;
    $('#editDoctorField').parent().find('span').remove();
    $('#editDepartField').parent().find('span').remove();

    var editDoctor = $("#editDoctorField option:selected").text();
    var editDoctorId = $("#editDoctorField option:selected").val();

    var editDept = $("#editDepartField option:selected").text();
    var editDeptId = $("#editDepartField option:selected").val();


    if (editDoctorId == 0) {
        $('#editDoctorField').parent().append('<span class="model-error">Please select doctor</span>');
        saveflag = 0;
    }
   

    if (editDeptId == 0) {
        editDept = currentDepartment;
        $("#editDepartField option").each(function () {
            if ($(this).text() == currentDepartment) {
                editDeptId = $(this).val();
            }
        })
    }
    

    if (currentDoctor == editDoctor) {        
        $('#editDoctorField').parent().append('<span class="model-error">You cannot chose the same Doctor</span>');
        saveflag = 0;
    }
    
    //if (currentDepartment == editDept) {        
    //    $('#editDepartField').parent().append('<span class="model-error">You cannot chose the same Department</span>');
    //    saveflag = 0;
    //}  

    if (editDoctorId != 0  && saveflag == 1) {
        $.ajax({
            url: "/HospitalVisit/SaveEditDoctor",
            data: { id: id, editDoctor: editDoctor, editDoctorId: editDoctorId, editDept: editDept, editDeptId: editDeptId },
            type: "POST",
            dataType: "json",
            success: function (result) {
                closeModelDialogBox();
                alert(result);
                GetDataDateWise();
            },
            error: function (errormessage) {

            }
        });
    }
    $('#editDoctorField').select2();
    $('#editDepartField').select2();

};