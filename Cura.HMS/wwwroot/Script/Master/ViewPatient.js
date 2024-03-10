function GetPersionById(id) {
    $.ajax({
        url: "/ViewPatient/GetViewById?id=" + id,
        type: "GET",
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        success: function (PersonData) {
            $("#PersonName").text(PersonData.Name);
            $("PersonSurName").text(PersonData.Surname);
        },
        error: function (er) {
            //alert(er);
        }
    });
}