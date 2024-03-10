
function LoadData() {
    //alert("")

    $("#tblTaxDetailsReport").DataTable({
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        retrieve: true,
        searching: { regex: true },
        ajax: {
            url: url_TaxLoadTable,//"/TaxDetails/LoadTable",
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },
        columns: [

            { data: "taxDetailsId" },
            { data: "code" },
            { data: "name" },

            {
                data: "taxDetailsId",
                render: function (data, type, row) {

                    if (isAdmin == "true") {
                        var html = '';
                        html += `<span onclick="GetEdit(${data})"><img src="/Cura/img/edit.png" alt="print" width="20px;"></span>`;
                        html += `<span onclick="DeleteTaxDetailsDetsils(${data})"><img src="/Cura/img/delete.png" alt="print" width="20px;"></span>`;
                        return html;
                    }
                    else {
                        var html = '';
                        html += `<span onclick="GetEdit(${data})"><img src="/Cura/img/edit.png" alt="print" width="20px;"></span>`;
                        //html += `<a href="/TaxDetails/View/${data}"><img src="/Cura/img/view.png" alt="print" width="20px;"></a>`;
                        //html += `<span onclick="DeleteStaffDetsils(${data})"><img src="/Cura/img/delete.png" alt="print" width="20px;"></span>`;
                        return html;
                    }
                }
            }
        ]
    });
}


function GoBack() {
    window.location.href = url_ManageTaxDetails;
}

function SaveData() {
    if ($('#Code').val() == "") {
        alert("please enter code");
        return;
    }
    else if ($('#Name').val() == "") {
        alert("please enter name");
        return;
    }
    $.ajax({
        url: "/TaxDetails/SaveData",
        data: {
            TaxDetailsId: $('#TaxDetailsId').val(),
            Code: $('#Code').val(),
            Name: $('#Name').val()

        },
        type: "POST",
        dataType: "json",
        success: function (result) {
            alert(result);

            $('#TaxDetailsId').val('');
            $('#Code').val('');
            $('#Name').val('');
            window.location.href = url_ManageTaxDetails;

        },
        error: function (errormessage) {

        }
    });
}
function GetEdit(id) {

    $.ajax({
        url: "/TaxDetails/GetEdit",
        data: {
            id: id,
        },
        type: "POST",
        dataType: "json",
        success: function (data) {
            $('#TaxDetailsId').val(data.taxDetailsId);
            $('#Code').val(data.code);
            $('#Name').val(data.name);
        },
        error: function (errormessage) {

        }
    });
}

function DeleteTaxDetailsDetsils(id) {

    $.ajax({
        url: "/TaxDetails/Delete",
        data: {
            TaxDetailsId: id,
        },
        type: "POST",
        dataType: "json",
        success: function (data) {
            //LoadData();
            alert(data);
            window.location.href = url_ManageTaxDetails;
        },
        error: function (errormessage) {

        }
    });
}