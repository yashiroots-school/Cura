function GetDataDateWise() {
    var fromDate = $("#fromDate").val();
    var toDate = $("#toDate").val();
    var staffDepart = $("#staffDepartment").val();
    var staffDesig = $("#staffDesignation").val();
    var staffQuali = $("#staffQualification").val();
    
        $('#tblStaffReport').DataTable().destroy();
        // $('#tblBillingReport').DataTable().ajax.reload();
        LoadData(fromDate, toDate, staffDepart, staffDesig, staffQuali);
    
}
function LoadData(fromDate, toDate, staffDepart, staffDesig, staffQuali) {
    $("#tblStaffReport").DataTable({
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        retrieve: true,
        searching: { regex: true },
        ajax: {
            url: "/Staff/LoadTable?fromdate=" + fromDate + "&todate=" + toDate + "&department=" + staffDepart + "&designation=" + staffDesig + "&qualification=" + staffQuali + "",
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },
        columns: [
            { data: "uniqueId" },
            { data: "staffName" },
            { data: "surName" },
            { data: "dateOfJoining" },
            { data: "phoneNumber" },
            { data: "qualification" },
            { data: "department" },
            { data: "designation" },
            {
                data: "staffId",
                render: function (data, type, row) {
                    if (isAdmin == "true") {
                        var html = '';
                        html += `<a href="/Staff/Edit/${data}"><img src="/Cura/img/edit.png" alt="print" width="20px;"></a>`;
                        html += `<a href="/Staff/View/${data}"><img src="/Cura/img/view.png" alt="print" width="20px;"></a>`;
                        html += `<span onclick="DeleteStaffDetsils(${data})"><img src="/Cura/img/delete.png" alt="print" width="20px;"></span>`;
                        return html;
                    }
                    else {
                        var html = '';
                        html += `<a href="/Staff/Edit/${data}"><img src="/Cura/img/edit.png" alt="print" width="20px;"></a>`;
                        html += `<a href="/Staff/View/${data}"><img src="/Cura/img/view.png" alt="print" width="20px;"></a>`;
                        //html += `<span onclick="DeleteStaffDetsils(${data})"><img src="/Cura/img/delete.png" alt="print" width="20px;"></span>`;
                        return html;
                    }
                }
            }
        ]
    });
}
function DeleteStaffDetsils(id) {
    

    $.ajax({
        url: "/Staff/delete",
        data: { id: id },
        type: "POST",
        dataType: "json",
        success: function (result) {
            window.location.reload();
            GetDataDateWise(); 
            alert("Data Deleted Successfully");           
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
};
function GetStaffExcelReport() {
    var fromDate = $("#fromDate").val();
    var toDate = $("#toDate").val();
    var staffDepart = $("#staffDepartment").val();
    var staffDesig = $("#staffDesignation").val();
    var staffQuali = $("#staffQualification").val();
    window.location = "/Staff/GetStaffExcelReport?fromdate=" + fromDate + "&todate=" + toDate + "&department=" + staffDepart + "&designation=" + staffDesig + "&qualification=" + staffQuali + "";
}