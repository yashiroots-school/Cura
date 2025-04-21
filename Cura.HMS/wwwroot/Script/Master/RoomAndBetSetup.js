function SaveRoomBedDetails() {
    var BlockName = $("#BlockName option:selected").val();
    var FloorNo = $("#FloorNo option:selected").val();
    var RoomNo = $("#RoomNo option:selected").val();
    var RoomType = $("#RoomType option:selected").val();
    var RoomCode = $("#RoomCode").val();
    var NoofBeds = $("#NoofBeds").val();


    $.ajax({
        url: '/RoomAndBedSetup/AddRoomBedDetails',
        data: {
            BuildingBlock: BlockName, FloorNo: FloorNo, RoomNo: RoomNo, RoomType: RoomType, RoomCode: RoomCode, NoofBeds: NoofBeds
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
            { data: "noOfFeeds" },
            {
                data: "id",
                render: function (data, type, row) {
                    return `<a href="/Billing/PrintReport/${data}" target="_blank"><img src="/Cura/img/print.svg" alt="print" width="20px;"></a>''<a href="/Billing/PrintReport/${data}" target="_blank"><img src="/Cura/img/edit.png" alt="print" width="20px;"></a>`;
                }
            }
        ]
    });
});
function LoadNoOfFloors() {
    var name = $("#BlockName option:selected").text();
    $.ajax({
        url: '/BuildingType/GetNoOfFloors',
        data: {
            Name: name
        },
        type: "POST",
        dataType: "json",
        success: function (data) {
            var floorNo = parseInt(data.noofFloors);
            $("#FloorNo").html('');
            $("#FloorNo").append($("<option></option>").val("").text("--Select Floor No--"));
            for (var i = 1; i <= floorNo; i++) {
                $("#FloorNo").append($("<option></option>").val(i).text(i));
            }

        },
        error: function (errormessage) {

        }
    });
}
function LoadRoomType() {
    var name = $("#RoomNo option:selected").text();
    $.ajax({
        url: '/BuildingType/GetRoomType',
        data: {
            Name: name
        },
        type: "POST",
        dataType: "json",
        success: function (data) {
            $("#RoomType").html('');
            $("#RoomType").append($("<option></option>").val("").text("--Select Room Type--"));
            $.each(data, function (index, elem) {
                $("#RoomType").append($("<option></option>").val(elem.roomType).text(elem.roomType));
            });
            // $("#RoomCode").val(data.);
        },
        error: function (errormessage) {

        }
    });
}
function LoadRoomCode() {
    var name = $("#RoomNo option:selected").text();
    var type = $("#RoomType option:selected").text();
    $.ajax({
        url: '/BuildingType/GetRoomCode',
        data: {
            Name: name, Type: type
        },
        type: "POST",
        dataType: "json",
        success: function (data) {

            $("#RoomCode").val(data.roomCode);
        },
        error: function (errormessage) {

        }
    });
}
function loadRoomDetails() {
    var name = $("#BlockName option:selected").text();
    var floorNo = $("#FloorNo option:selected").text();
    $.ajax({
        url: '/BuildingType/GetRoomDetails',
        data: {
            Name: name, FloorNo: floorNo
        },
        type: "POST",
        dataType: "json",
        success: function (data) {
            $("#RoomNo").html('');
            $("#RoomNo").append($("<option></option>").val("").text("--Select Room No--"));
            $.each(data, function (index, elem) {
                $("#RoomNo").append($("<option></option>").val(elem.noofRooms).text(elem.noofRooms));
            });
            //$("#RoomNo").val(data.roomNo);
           // $("#RoomType").val(data.roomType);
            //$("#RoomCode").val(data.roomCode);
        },
        error: function (errormessage) {

        }
    });
}