$(document).ready(function () {
    $("#tblBuildingBlock").DataTable({
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        retrieve: true,
        searching: { regex: true },
        ajax: {
            url: "/RoomAndBedSetup/LoadTable",
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },
        columns: [
            { data: "name" },
            { data: "floorNo" },
            { data: "roomNo" },
            { data: "roomType" },
            { data: "roomcode" },
            { data: "noOfFeeds" }
        ]
    });
});
$("#tblBuildingBlock").on('click', 'tr', function () {
    var $row = $(this).closest("tr");        // Finds the closest row <tr>
    var FloorNumber = $row.find("td:nth-child(2)").text();
    var RoomNumber = $row.find("td:nth-child(3)").text();
    var BlockName = $row.find("td:nth-child(1)").text();
    var RoomType = $row.find("td:nth-child(4)").text();
    var RoomCode = $row.find("td:nth-child(5)").text();
    var NoOfBeds = $row.find("td:nth-child(6)").text();
    var html = '<option val="">Select Bed No</option>';
    for (var i = 1; i <= NoOfBeds; i++) {
        html += '<option val=' + i + '>' + i + '</option>';
    }
    if (window.opener != null && !window.opener.closed) {
        var txtRoomCode = window.opener.document.getElementById("RoomCode");
        var txtBlockName = window.opener.document.getElementById("BlockName");
        var txtFloorNo = window.opener.document.getElementById("FloorNo");
        var txtRoomNo = window.opener.document.getElementById("RoomNo");
        var txtRoomType = window.opener.document.getElementById("RoomType");
        var txtNoOfBeds = window.opener.document.getElementById("NoofBeds");

        txtRoomCode.value = RoomCode;
        txtBlockName.value = BlockName;
        txtFloorNo.value = FloorNumber;
        txtRoomNo.value = RoomNumber;
        txtRoomType.value = RoomType;
        txtNoOfBeds.innerHTML = html;

    }
    window.close();
})