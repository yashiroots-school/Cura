
$(document).ready(function () {
    $("#tblBedPrice").DataTable({
        autoWidth: true,
        paging: true,
        retrieve: true,
        searching: { regex: true }
    });

    $('#bedpriceForm').submit(function () {
        HideErrorMsgs();
        var roomTypeVal = $('#RoomType').val();
        let roomType = [];
        $('.roomTypeCls').each(function () {
            roomType.push($(this)[0].innerText);
        })

        if (roomTypeVal == "Select" || roomTypeVal == "") {
            $('#errorRoomType').show();
            $('#errorRoomTypeExists').hide();

            event.preventDefault();
        }
        else if ($.inArray(roomTypeVal, roomType) > -1) {
            $('#errorRoomTypeExists').show();
            $('#errorRoomType').hide();

            event.preventDefault();
        }

    });

    $('#RoomType').on('change', function () {
        HideErrorMsgs();
    });
});

function HideErrorMsgs() {
    $('#errorRoomTypeExists').hide();
    $('#errorRoomType').hide();
}

function EditPrice(id) {
    $('#txtCost_' + id).show();
    $('#updateBedPrice_' + id).show();
    $('#cancelBedPrice_' + id).show();

    $('#lblCost_' + id).hide();
    $('#editBedPrice_' + id).hide();
    $('#deleteBedPrice_' + id).hide();
}

function CancelEditPrice(id){
    $('#txtCost_' + id).hide();
    $('#updateBedPrice_' + id).hide();
    $('#cancelBedPrice_' + id).hide();

    $('#lblCost_' + id).show();
    $('#editBedPrice_' + id).show();
    $('#deleteBedPrice_' + id).show();
}

function UpdatePrice(id) {
    let cost = $('#txtCost_' + id).val();
    $.ajax({
        url: '/HospitalBed/UpdatePrice',
        data: {
            ID: id, Cost: cost
        },
        type: "POST",
        dataType: "json",
        success: function (result) {
            if (result != null && result != '') {
                alert("Unable to update data as an error occurred. The error is: " + result);
            }
            else {
                alert("Data updated successfully");
                CancelEditPrice(id);
                $('#lblCost_' + id).text(cost);
            }
        },
        error: function (errormessage) {
            alert("Unable to update data as an error occurred. The error is: " + errormessage);
        }
    });
}

function DeletePrice(id) {
    if (window.confirm("Are you sure you want to delete this record?")) {
        $.ajax({
            url: '/HospitalBed/DeletePrice',
            data: {
                id: id
            },
            type: "POST",
            dataType: "json",
            success: function (result) {
                if (result != null && result != 'true' && result != true) {
                    alert("Unable to delete data as an error occurred");
                }
                else {
                    $('#row_' + id).hide();
                    alert("Data deleted successfully");
                }
            },
            error: function (errormessage) {
                alert("Unable to delete data as an error occurred. The error is: " + errormessage);
            }
        });
    }
}