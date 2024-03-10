$("#loginCheckBtn").on("click", function () {
    var username = $("#UserName").val();
    var password = $("#UserPassword").val();
    if (username == "" || password == "") {
        alert("All Fields are required");
        return false;
    }

    
    $.ajax({
        url: "/Home/CheckLogin?username=" + username + "&password=" + password,
        type: "GET",
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        success: function (result) {
            //
            if (result == "200") {
                $('#fileuploadmodelpopup').modal('show');
            } else if (result == "201") {
                $('#fileuploadmodelpopup').modal('hide');
                alert("Invalid login credentials, Please try again");
            }
        },
        error: function (errormessage) {
            alert(errormessage.responseText);
        }
    });

});


// login code
$("#loginBtn").on("click", function () {
    
    // Checking whether FormData is available in browser
    if (window.FormData !== undefined) {

        var fileUpload = $("#encryptedFile").get(0);
        var files = fileUpload.files;
        if (files.length <= 0) {
            alert("Please select key file");
            return false;
        }
        // Create FormData object
        var fileData = new FormData();

        // Looping over all files and add it to FormData object
        for (var i = 0; i < files.length; i++) {
            fileData.append(files[i].name, files[i]);
        }

        var username = $("#UserName").val();
        var password = $("#UserPassword").val();
        var language = $("input[name='Spare3']:checked").val();

        fileData.append("UserName", username);
        fileData.append("UserPassword", password);
        fileData.append("Spare3", language);

        // Adding one more key to FormData object
        //fileData.append('username', ‘Manas’);

        $.ajax({
            url: '/Home/Login',
            type: "POST",
            contentType: false, // Not to set any content header
            processData: false, // Not to process data
            data: fileData,
            success: function (result) {
                // 
                if (result == "200") {
                    window.location.href = '/Home/Admin';
                } else {
                    alert(result);
                }
            },
            error: function (err) {
                alert(err.statusText);
            }
        });
    } else {
        alert("FormData is not supported.");
    }
});