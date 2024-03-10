
function LoadData() {
    $("#tblManufactureReport").DataTable({
        preDrawCallback: function () {
            let el = $('div.dataTables_filter label');
            if (!el.parent('form').length) {
                el.wrapAll('<form action="javascript:void(0);"></form>').parent()
                    .attr('autocomplete', false)
                    .attr('autofill', false);
            }
        },
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        retrieve: true,
        searching: { regex: true },
        ajax: {
            url: "/Manufacture/LoadTable",
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },
        columns: [

            { data: "manufactureId" },
            { data: "mfrCode" },
            { data: "mfrName" },
            //{ data: "Abbreviation" },
            { data: "address" },
            { data: "state" },
            { data: "city" },
            //{ data: "Pincode" },
            //{ data: "ContactPerson" },
            {
                data: "manufactureId",
                render: function (data, type, row) {
                    if (isAdmin == "true") {
                        var html = '';
                        html += `<a href="/Manufacture/Edit/${data}"><img src="/Cura/img/edit.png" alt="print" width="20px;"></a>`;
                        //html += `<a href="/Manufacture/View/${data}"><img src="/Cura/img/view.png" alt="print" width="20px;"></a>`;
                        html += `<span onclick="DeleteManufactureDetsils(${data})"><img src="/Cura/img/delete.png" alt="print" width="20px;"></span>`;
                        return html;
                    }
                    else {
                        var html = '';
                        html += `<a href="/Manufacture/Edit/${data}"><img src="/Cura/img/edit.png" alt="print" width="20px;"></a>`;
                        //html += `<a href="/Manufacture/View/${data}"><img src="/Cura/img/view.png" alt="print" width="20px;"></a>`;
                        //html += `<span onclick="DeleteStaffDetsils(${data})"><img src="/Cura/img/delete.png" alt="print" width="20px;"></span>`;
                        return html;
                    }
                }
            }
        ]
    });
}

function CreateNew() {

    window.location.href = url_Manufacture;

    //window.Location = "/Manufacture/Manufacture/";
}

function GoBack() {
    window.location.href = url_ManageManufacture;
}

function SaveData() {
    if ($('#MfrCode').val() == "") {
        alert("please enter MfrCode");
        return;
    }
    else if ($('#MfrName').val() == "") {
        alert("please enter Mfr Name");
        return;
    }
    $.ajax({
        url: "/Manufacture/SaveData",
        data: {
            ManufactureId: $('#ManufactureId').val(),
            MfrCode: $('#MfrCode').val(),
            MfrName: $('#MfrName').val(),
            Abbreviation: $('#Abbreviation').val(),
            Address: $('#Address').val(),
            City: $('#City').val(),
            State: $('#State').val(),
            Pincode: $('#Pincode').val(),
            ContactPerson: $('#ContactPerson').val()
        },
        type: "POST",
        dataType: "json",
        success: function (result) {
            alert(result);
            //ClearDataListItem();
            window.location.href = url_ManageManufacture;
            //window.Location = "../Manufacture/ManageManufacture";
        },
        error: function (errormessage) {

        }
    });
}
function Edit(id) {

    $.ajax({
        url: "/Manufacture/GetEdit",
        data: {
            ManufactureId: id,
        },
        type: "POST",
        dataType: "json",
        success: function (data) {
            $('#ManufactureId').val(data.ManufactureId);
            $('#MfrCode').val(data.MfrCode);
            $('#MfrName').val(data.MfrName);
            $('#Abbreviation').val(data.Abbreviation);
            $('#Address').val(data.Address);
            $('#City').val(data.City);
            $('#State').val(data.State);
            $('#Pincode').val(data.Pincode);
            $('#ContactPerson').val(data.ContactPerson);
        },
        error: function (errormessage) {

        }
    });
}

function DeleteManufactureDetsils(id) {

    $.ajax({
        url: "/Manufacture/Delete",
        data: {
            ManufactureId: id,
        },
        type: "POST",
        dataType: "json",
        success: function (data) {
            //LoadData();
            alert(data);
            window.location.href = url_ManageManufacture;
        },
        error: function (errormessage) {

        }
    });
}