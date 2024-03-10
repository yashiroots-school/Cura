function SaveItem() {
    $('#Insurance').val()

    $.ajax({
        url: "/Insurance/SaveItem",
        data: {
            InstitutionName: $('#InsuranceCompany').val(),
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
    $('#InsuranceCompany,#Id,#PhoneNo,#EmailId,#Address').val('');
    $('#ItemSaveId').text("Save");
    //window.Location = "../DataListItem/DataListItem";
    window.location.reload();

}