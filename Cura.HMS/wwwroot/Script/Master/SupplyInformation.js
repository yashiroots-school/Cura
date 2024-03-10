
function LoadData() {
    $("#tblSupplyInfoReport").DataTable({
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
            url: url_SupplyInformationLoadTable,
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },
        columns: [

            { data: "supplyInformationId" },
            { data: "supplierCode" },
            { data: "supplierName" },
            //{ data: "Abbreviation" },
            { data: "address" },
            { data: "state" },
            { data: "city" },
            //{ data: "Pincode" },
            //{ data: "ContactPerson" },
            {
                data: "supplyInformationId",
                render: function (data, type, row) {
                    if (isAdmin == "true") {
                        var html = '';
                        html += `<a href="/SupplyInformation/Edit/${data}"><img src="/Cura/img/edit.png" alt="print" width="20px;"></a>`;
                        //html += `<a href="/Manufacture/View/${data}"><img src="/Cura/img/view.png" alt="print" width="20px;"></a>`;
                        html += `<span onclick="DeleteSupplyInfoDetsils(${data})"><img src="/Cura/img/delete.png" alt="print" width="20px;"></span>`;
                        return html;
                    }
                    else {
                        var html = '';
                        html += `<a href="/SupplyInformation/Edit/${data}"><img src="/Cura/img/edit.png" alt="print" width="20px;"></a>`;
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

    window.location.href = url_Create;

    //window.Location = "/Manufacture/Manufacture/";
}

function GoBack() {
    window.location.href = url_ManageSupplyInfo;
}

function SaveData() {
    if ($('#SupplierCode').val() == "") {
        alert("please enter SupplierCode");
        return;
    }
    else if ($('#SupplierName').val() == "") {
        alert("please enter SupplierName");
        return;
    }
    else if ($('#GSTNumber').val() == "") {
        alert("please enter GSTNumber");
        return;
    }
    else if ($('#AadharNumber').val() == "") {
        alert("please enter PAN Number");
        return;
    }
    else if ($('#SupplierCategoryCode').val() == "") {
        alert("please enter Phone Number");
        return;
    }
    else if ($('#Telephone').val() == "") {
        alert("please enter Telephone");
        return;
    }
    $.ajax({
        url: "/SupplyInformation/SaveData",
        data: {

            SupplyInformationId: $('#SupplyInformationId').val(),
            SupplierCode: $('#SupplierCode').val(),
            SupplierName: $('#SupplierName').val(),
            DealerType: $('#DealerTypeGS').val(),
            GSTNumber: $('#GSTNumber').val(),
            AadharNumber: $('#AadharNumber').val(),
            Abbreviation: $('#Abbreviation').val(),
            Address: $('#Address').val(),
            City: $('#City').val(),
            State: $('#State').val(),
            Pincode: $('#Pincode').val(),
            SupplierCategoryCode: $('#SupplierCategoryCode').val(),
            Transport: $('#Transport').val(),
            Telephone: $('#Telephone').val(),
            ReturnMode: $('#ReturnMode').val(),
            LessPercentage: $('#LessPercentage').val(),
            SupplierTolerance: $('#SupplierTolerance').val(),
            ReturnAdjustment: $('#ReturnAdjustment').val(),
            ExpiryDamageRateMode: $('#ExpiryDamageRateMode').val(),
            PurchaseLocationofExiseDuty: $('#PurchaseLocationofExiseDuty').val(),
            MrpToleranceAmt: $('#MrpToleranceAmt').val(),
            MarginwithCST: $('#MarginwithCST').val(),
            MrpNegativeToleranceAmt: $('#MrpNegativeToleranceAmt').val(),
            CSTComputation: $('#CSTComputation').val(),
            ProductDiscAffectsMargin: $('#ProductDiscAffectsMargin').val(),
            ContactPerson: $('#ContactPerson').val()

        },
        type: "POST",
        dataType: "json",
        success: function (result) {
            alert(result);
            //ClearDataListItem();
            if (result != "Error")
                window.location.href = url_ManageSupplyInfo;
            //window.Location = "../Manufacture/ManageManufacture";
        },
        error: function (errormessage) {

        }
    });
}


function DeleteSupplyInfoDetsils(id) {

    $.ajax({
        url: "/SupplyInformation/Delete",
        data: {
            SupplyInformationId: id,
        },
        type: "POST",
        dataType: "json",
        success: function (data) {
            //LoadData();
            alert(data);
            window.location.href = url_ManageSupplyInfo;
        },
        error: function (errormessage) {

        }
    });
}