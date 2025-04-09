//function SaveBildingDetails() {
//    var buildingName = $("#buildingName").val();
//    var NoOFFloors = $("#NoOFFloors").val();
//    $.ajax({
//        url: '/BuildingType/AddBuildingdetails',
//        data: {
//            buildingName: buildingName, NoOFFloors: NoOFFloors
//        },
//        type: "POST",
//        dataType: "json",
//        success: function (result) {
//            window.location.reload();
//            alert("Data Saved Successfully");
//        },
//        error: function (errormessage) {

//        }
//    });
//}
$(document).ready(function () {
    $("#tblDischarge").DataTable({
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        retrieve: true,
        searching: { regex: true },
        ajax: {
            url: "/DischargeSummary/LoadTable",
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },
        columns: [
            { data: "dataListItemName" },
            { data: "dataListName" },
            {
                data: "dataListItemId",
                render: function (data, type, row) {
                    return `
                        <a href="#" class="edit-btn" data-id="${row.dataListItemId}" data-list-id="${row.dataListId}" 
                           data-name="${row.dataListName}" data-item-name="${row.dataListItemName}">
                            <i class="fa fa-pencil"></i>
                        </a>
                        <a href="#" class="delete-btn" data-id="${row.dataListItemId}">
                            <i class="fa fa-trash"></i>
                        </a>
                    `;
                }
            }
        ]
    });
});

// Handle Edit Click
$(document).on("click", ".edit-btn", function (e) {
    e.preventDefault();

    var dataListItemId = $(this).data("id");
    var dataListId = $(this).data("list-id");
    var dataListItemName = $(this).data("item-name");

    $("#DatalistItemId").val(dataListItemId);
    $("#DataListId").val(dataListId);
    $("#DataList").val(dataListId).trigger("change"); // Ensure dropdown updates
    $("#DataListName").val(dataListItemName);

    // Change button text to "Update"
    $("input[type=button]").val("Update");

    // Store the row being edited
    $("#tblDischarge").data("editingId", dataListItemId);
});


// Handle Save/Update
$("input[type=button]").on("click", function () {
    var dataListItemId = $("#DatalistItemId").val() || 0; // Ensure default 0 for insert
    var dataListId = $("#DataList").val();
    var dataListItemName = $("#DataListName").val();
    var isActive = true; // Set default value for isActive

    $.ajax({
        url: "/DischargeSummary/SaveOrUpdate",
        type: "POST",
        data: {
            dataListItemId: dataListItemId,
            dataListId: dataListId,
            dataListItemName: dataListItemName,
            isActive: isActive
        },
        success: function () {
            alert("Data saved successfully!");
            location.reload();
        },
        error: function () {
            alert("An error occurred. Please try again.");
        }
    });
});



// Handle Delete Click
$(document).on("click", ".delete-btn", function (e) {
    e.preventDefault();
    var dataListItemId = $(this).data("id");

    if (confirm("Are you sure you want to delete this record?")) {
        $.ajax({
            url: "/DischargeSummary/DeleteItem",
            type: "POST",
            data: { dataListItemId: dataListItemId },
            success: function (response) {
                alert(response.message);
                location.reload(); // Refresh the page after deletion
            },
            error: function () {
                alert("An error occurred. Please try again.");
            }
        });
    }
});

