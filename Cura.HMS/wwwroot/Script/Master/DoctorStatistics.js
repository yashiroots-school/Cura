$(document).ready(function () {
    var fromDate = $("#fromDate").val();
    var toDate = $("#toDate").val();
    var doctor = $('#ddlDoctor option:selected').val();
    var department = $('#ddlDepartment option:selected').val();
    LoadTblDoctorStatistics(fromDate, toDate, doctor, department);
})

function GetTblDoctorStatistics() {
    
    var fromDate = $("#fromDate").val();
    var toDate = $("#toDate").val();
    var doctor = $('#ddlDoctor option:selected').val();
    var department = $('#ddlDepartment option:selected').val();
    $('#TblDoctorStatistics').DataTable().destroy();

    LoadTblDoctorStatistics(fromDate, toDate, doctor, department);
}

function LoadTblDoctorStatistics(fromDate, toDate, doctor, department) {
    $("#TblDoctorStatistics").DataTable({
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        searching: { regex: true },
        ajax: {
            url: "/HospitalVisit/LoadDoctorStatistics?fromdate=" + fromDate + "&todate=" + toDate + "&doctor=" + doctor + "&department=" + department + "",
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },
        columns: [
            { data: "doctor" },
            { data: "totalAmount" },
            { data: "count" }
        ]
    });
}