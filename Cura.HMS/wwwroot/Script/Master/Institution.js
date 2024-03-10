function SaveItem() {
    $('#Institute').val() 
     
    $.ajax({
        url: "/Institution/SaveItem",
        data: {
            InstitutionName: $('#Institute').val(),
            Institute: $('#InstitutionName').val(),
             Id: $('#Id').val(),
            PhoneNo: $('#PhoneNo').val(),
            EmailId: $('#EmailId').val(),
            Address: $('#Address').val(),

        },
        type: "POST",
        dataType: "json",
        success: function (result) {
            
            ClearDataItem();


        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}
function ClearDataItem() {
    $('#Institute,#InstitutionName,#Id,#PhoneNo,#EmailId,#Address').val('');
    $('#ItemSaveId').text("Save");
    //window.Location = "../DataListItem/DataListItem";
    window.location.reload();

}

function GetDataItem() {
      $.ajax({
        url: "/Institution/GetDataItem",
        data: { Institution: Institution },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != "") {
                $('#Institute').val(data.Institute);
                $('#InstitutionName').val(data.InstitutionName)
                $('#Id').val(data.Id);
                $('#PhoneNo').val(data.PhoneNo);
                $('#EmailId').val(data.EmailId);
                $('#Address').val(data.Address);
                $('#ItemSaveId').text("Update");
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}