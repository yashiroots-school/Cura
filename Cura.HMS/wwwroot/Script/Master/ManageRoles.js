function createRole() {
    var roleName = $('#txtCreateRole').val();

    if (roleName.length > 0) {
        $.ajax({
            url: "/Administration/CreateRole",
            data: {
                roleName: roleName
            },
            type: "POST",
            dataType: "json",
            success: function (result) {
                alert(result);
                location.reload();
            },
            error: function (errormessage) {
                alert('Error occured !');
            }
        });
    }
    else {
        alert("Please fill the mandatory fields");
    }
}

function editRoleName(id, name) {
    var result = {};

    result['roleId'] = id;
    result['roleName'] = name;

    var bodyHtml = $("<div />").append($('#modelEditRoleName').tmpl(result)).html();

    showModelDialogBox("Edit Role Name", bodyHtml, true, true, "Save", "Close", "SaveEditedRoleName('" + id + "')", "", "", "");
}

function SaveEditedRoleName(id) {

    $('#editRoleName').parent().find('span').remove();

    var editRoleName = $('#editRoleName').val();

    if (editRoleName.length <= 0)
        $('#editRoleName').parent().append('<span class="model-error">Please fill the mandatory fields.</span>');

    if (editRoleName.length > 0) {
        $.ajax({
            url: "/Administration/EditRole",
            data: { Id: id, RoleName: editRoleName },
            type: "POST",
            dataType: "json",
            success: function (result) {
                //closeModelDialogBox();
                //alert(result);
                location.reload();
            },
            error: function (errormessage) {

            }
        });
    }

}