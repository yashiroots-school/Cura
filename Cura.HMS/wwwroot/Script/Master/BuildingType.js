function SaveBildingDetails() {
    var buildingName = $("#buildingName").val();
    var NoOFFloors = $("#NoOFFloors").val();
    $.ajax({
        url: '/BuildingType/AddBuildingdetails',
        data: {
            buildingName: buildingName, NoOFFloors: NoOFFloors
        },
        type: "POST",
        dataType: "json",
        success: function (result) {
            window.location.reload();
            alert("Data Saved Successfully");
        },
        error: function (errormessage) {

        }
    });
}
$(document).ready(function () {
    $("#tblBuildingBlock").DataTable({
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        retrieve: true,
        searching: { regex: true },
        ajax: {
            url: "/BuildingType/LoadTable",
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },
        columns: [
            { data: "name" },
            { data: "noOfFloors" },
            {
                data: "id",
                render: function (data, type, row) {
                    return `<a href="/Billing/PrintReport/${data}" target="_blank"><img src="/Cura/img/edit.png" alt="print" width="20px;"></a>`;
                }
            }
        ]
    });
});