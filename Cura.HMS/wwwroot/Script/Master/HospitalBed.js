function SaveRoomBedDetails() {
    var RoomCode = $("#RoomCode").val();
    var NoofBeds = $("#NoofBeds option:selected").val();
    if (NoofBeds.toLowerCase() == "Select Bed No".toLowerCase()) {
        NoofBeds = "0";
    }
    var BedNo = $("#BedNo").val();
    var BedCode = $("#BedCode").val();
    var BedIdAndRoomNo = $("#BedIdAndRoomNo").val();
    var BlockName = $("#BlockName").val();
    var FloorNo = $("#FloorNo").val();
    var RoomNo = $("#RoomNo").val();
    var RoomType = $("#RoomType").val();
    $.ajax({
        url: '/HospitalBed/AddRoomBedDetails',
        data: {
            RoomCode: RoomCode, NoofBeds: NoofBeds, BedNo: BedNo, BedCode: BedCode, BedIdAndRoomNo: BedIdAndRoomNo, BlockName: BlockName, FloorNo: FloorNo, RoomNo: RoomNo, RoomType: RoomType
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
    
    $("#tblHospitalBed").DataTable({
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        retrieve: true,
        searching: { regex: true },
        ajax: {
            url: "/HospitalBed/LoadTable",
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },
        columns: [
            { data: "roomCode" },
            { data: "buildingBlockName" },
            { data: "noOfBeds" },
            { data: "bedNo" },
            { data: "bedCode" },
           // { data: "roomNoBedId" },
            { data: "floorNo" },
            { data: "roomNo" },
            { data: "roomType" },
            {
                data: "id",
                render: function (data, type, row) {
                    return `<a href="/Billing/PrintReport/${data}" target="_blank"><img src="/Cura/img/edit.png" alt="print" width="20px;"></a>`;
                }
            }
        ]
    });
});