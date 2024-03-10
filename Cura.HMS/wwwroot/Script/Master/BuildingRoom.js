function SaveRoomDetails() {
    var RoomCode = $("#RoomCode").val();
    var RoomType = $("#RoomType option:selected").val();
    var RoomCharges = $("#RoomCharges").val();
    var AddRoomSetup = $("#AddRoomSetup").val();
    var SelectBuildingBlock = $("#BuildingBlockName option:selected").val();
    var SelectFloorNo = $("#SelectFloorNo option:selected").val();
    var NoofRooms = $("#NoofRooms").val();
    var BuildingID = $("#BuildingID").val();


    $.ajax({
        url: '/BuildingRoom/AddRoomDetails',
        data: {
            RoomCode: RoomCode, RoomType: RoomType, RoomCharges: RoomCharges, AddRoomSetup: AddRoomSetup, SelectBuildingBlock: SelectBuildingBlock, SelectFloorNo: SelectFloorNo, NoofRooms: NoofRooms, BuildingID: BuildingID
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
            url: "/BuildingRoom/LoadTable",
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },
        columns: [
            { data: "selectBuildingBlock" },
            { data: "selectFloorNo" },
            { data: "roomCode" },
            { data: "roomType" },
            { data: "roomCharges" },
            //{ data: "addRoomSetup" },

            { data: "selectFloorNo" },
            {
                data: "id",
                render: function (data, type, row) {
                    return `<a href="/Billing/PrintReport/${data}" target="_blank"><img src="/Cura/img/edit.png" alt="print" width="20px;"></a>`;
                }
            }
        ]
    });
});
function LoadNoOfFloors() {
    var name = $("#BuildingBlockName option:selected").text();
    $.ajax({
        url: '/BuildingType/GetNoOfFloors',
        data: {
            Name: name
        },
        type: "POST",
        dataType: "json",
        success: function (data) {
            var floorNo = parseInt(data.noofFloors);
            $("#SelectFloorNo").html('');
            $("#SelectFloorNo").append($("<option></option>").val("").text("--Select Floor No--"));
            for (var i = 1; i <= floorNo; i++) {
                $("#SelectFloorNo").append($("<option></option>").val(i).text(i));
            }
            //$.each(data, function (index, elem) {
            //    $("#SelectFloorNo").append($("<option></option>").val(elem.noofFloors).text(elem.noofFloors));
            //})

        },
        error: function (errormessage) {

        }
    });
}