function SaveRoomDetails() {
    //var RooomId = $("#RoomID").val();
    var RoomCode = $("#RoomCode").val();
    var RoomType = $("#RoomType option:selected").val();
    var RoomCharges = $("#RoomCharges").val();
    var AddRoomSetup = $("#AddRoomSetup").val();
    var SelectBuildingBlock = $("#BuildingBlockName option:selected").val();
    var SelectFloorNo = $("#SelectFloorNo option:selected").val();
    var NoofRooms = $("#NoofRooms").val();
    var BuildingID = $("#BuildingID").val();
    var DoctorCharges = $("#DoctorChanges").val();
    var NurshingCharges = $("#NurshingChanges").val();

    $.ajax({
        url: '/BuildingRoom/AddRoomDetails',
        data: {
            RoomCode: RoomCode, RoomType: RoomType, RoomCharges: RoomCharges, AddRoomSetup: AddRoomSetup, SelectBuildingBlock: SelectBuildingBlock, SelectFloorNo: SelectFloorNo, NoofRooms: NoofRooms, BuildingID: BuildingID, DoctorCharges: DoctorCharges, NurshingCharges: NurshingCharges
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
//function GetDetails(id)
//{
  
//}
$(document).ready(function () {
    //$('.edit-icon').on('click', function () {
    //    debugger
    //    // Your function logic here
    //    alert("Edit icon clicked!");
    //});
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
                    return `<a href="/Billing/PrintReport/${data}" target="_blank"><img src="/Cura/img/print.svg" alt="print" width="20px;"></a> | <button type="button" onclick="GetRoomDetails(${data})" class="edit-icon" style="background: none; border: none; padding: 0;"><img src="/Cura/img/edit.png" alt="print" width="20px;"></button>`;
                }
            }
        ]
    });
});
let suppressLoadNoOfFloors = '';
function GetRoomDetails(id) {
    $.ajax({
        url: '/BuildingRoom/GetRoomDetails',
        data: {
            Id: id
        },
        //type: "POST",
        dataType: "json",
        success: function (data) {
            console.log(data)
            $("#BuildingID").val(data[0].buildingID);
            console.log($("#BuildingID").val());
            $("#BuildingBlockName").val(data[0].selectBuildingBlock).trigger('change');
            suppressLoadNoOfFloors = data[0].selectBuildingBlock;
            //LoadNoOfFloors(data[0].selectBuildingBlock)
            //$("#BuildingBlockName").on('change', LoadNoOfFloors);
           
            $("#SelectFloorNo").val(data[0].selectFloorNo).trigger('change');
            $("#RoomCode").val(data[0].roomCode);
            $("#RoomType").val(data[0].roomType).trigger('change');
            $("#RoomCharges").val(data[0].roomCharges);
            $("#NoofRooms").val(data[0].noofRooms);
            $("#DoctorChanges").val(data[0].roomDoctorCharges);
            $("#NurshingChanges").val(data[0].nurshing);
        },
        error: function (errormessage) {

        }
    });
}
function LoadNoOfFloors() {
    debugger
    if (suppressLoadNoOfFloors == '') {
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
}
