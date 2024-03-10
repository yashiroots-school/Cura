function CreateUserPassword() {
    var staffid = $('#StaffId').val();
    if ($('#StaffId').text().trim() != "---Select---") {
        $('#StaffIdNo').val($('#StaffId').val());
        $('#UserName').val($('#StaffId option:selected').text().replace(/[^a-zA-Z0-9]/g, ''));
        $('#UserPassword').val($('#StaffId option:selected').text().replace(/[^a-zA-Z0-9]/g, '') + "@@123");
    }
}


//$("#btnLeft").click(function () {
//    var selectedItem = $("#rightValues option:selected");
//    $("#leftValues").append(selectedItem);
//});

//$("#btnRight").click(function () {
//    var selectedItem = $("#leftValues option:selected");
//    $("#rightValues").append(selectedItem);
//});

//$("#rightValues").change(function () {
//    //
//    var selectedItem = $("#rightValues option:selected");
//    var selectedItem1 = $("#rightValues option:selected").text();
//    var selectedItem2 = $("#rightValues").val();

//    $("#RollIds").val(selectedItem2.join(", "));
//    //$("#RollIds").val(selectedItem.text());
//});

function SaveLogInGeneratePassword() {
    $('#IsActive').val($('#IsActive1').is(":checked"));

    var loginDetail = {};
    var roleIds = [];

    loginDetail.userName = $('#UserName').val();
    loginDetail.password = $("#UserPassword").val();
    loginDetail.userPassword = $("#UserPassword").val();
    loginDetail.staffId = $('#StaffIdNo').val();
    loginDetail.departmentId = $("#DepartmentId option:selected").val();
    loginDetail.isActive = $('#IsActive').val();

    $('#roleId ').find(':selected').each(function () {
        roleIds.push(this.value);
    });

    if (loginDetail.userName.length > 0 && loginDetail.password.length > 0
        && loginDetail.userPassword.length > 0 && loginDetail.staffId.length > 0
        && loginDetail.departmentId.length > 0) {

        var userRole = JSON.stringify(roleIds);

        $.ajax({
            contentType: 'application/json; charset=utf-8',
            url: "/Account/SaveLogInGeneratePassword",
            data: {
                //users: userData,
                userName: $('#UserName').val(),
                password: $("#UserPassword").val(),
                userPassword: $("#UserPassword").val(),
                staffId: $('#StaffIdNo').val(),
                departmentId: $("#DepartmentId option:selected").val(),
                isActive: $('#IsActive').val(),
                roles: userRole
            },
            type: "GET",
            dataType: "json",
            success: function (result) {
                alert(result);
                //window.open("/Investigation/PrintLabReport/" + result.id, "_blank");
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