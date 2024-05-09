function GetDataDateWise() {
    var fromDate = $("#fromDate").val();
    var toDate = $("#toDate").val();
    $('#tblBillingReport').DataTable().destroy();
   // $('#tblBillingReport').DataTable().ajax.reload();
    LoadData(fromDate, toDate);
}

function LoadData(fromDate, toDate) {
    $("#tblBillingReport").DataTable({
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        retrieve: true,
        searching: { regex: true },
        ajax: {
            url: "/Billing/LoadTable?fromdate=" + fromDate + "&todate=" + toDate + "",
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },
        columns: [
            { data: "tb_PatientRegistration.name" },
            { data: "billDate" },
            { data: "consultancyBillId" },
            { data: "createdBy" },
            { data: "editedBy" },
            {
                data: "consultancyBillId",
                render: function (data, type, dataToSet) {
                    if (loginUserRoll === 'Registration') {
                        return `<span class="print-icon"><a href="/Billing/PrintReport/${dataToSet.consultancyBillId}"><img src="/Cura/img/print.svg" alt="Edit Image" height="15px;" width="15px"></a></span>`;
                    } else {
                        return `<span class="edit-icon" onclick="editBill(${dataToSet.consultancyBillId})"><img src="/Cura/img/edit.png" alt="Edit Image" height="15px;" width="15px"></span><span class="print-icon"><a href="/Billing/PrintReport?id=${dataToSet.consultancyBillId}&createdBy=${dataToSet.createdBy}"><img src="/Cura/img/print.svg" alt="Edit Image" height="15px;" width="15px"></a></span>`;
                    }
                }
            }
        ]
    });
}

function editBill(billNo) {

    $.ajax({
        url: "/Billing/GetBillDetails",
        data: { billNo: billNo },
        type: "POST",
        dataType: "json",
        success: function (result) {
            var bodyHtml = $("<div />").append($('#modelEditBilling').tmpl(result)).html();
            showModelDialogBox("Edit Bill: " + billNo, bodyHtml, true, true, "Save", "Close", "saveEditBill(" + billNo + ")", "", "", "");
        },
        error: function (errormessage) {

        }
    });

}

function saveEditBill(billNo) {

    $('#editBillreturnAmount').parent().find('span').remove();

    var returnAmount = parseFloat($('#editBillreturnAmount').val());
    var totalBill = parseFloat($('#editBillTotalBill').val());

    if (returnAmount == 0)
        $('#editBillreturnAmount').parent().append('<span class="model-error">Please enter return amount.</span>');

    if (returnAmount > totalBill)
        $('#editBillreturnAmount').parent().append('<span class="model-error">Return amount is greater than Total bill.</span>');

    if (returnAmount != 0 && returnAmount <= totalBill) {
        $.ajax({
            url: "/Billing/SaveEditBill",
            data: { billNo: billNo, returnAmount: returnAmount },
            type: "POST",
            dataType: "json",
            success: function (result) {
                closeModelDialogBox();
                alert(result);
            },
            error: function (errormessage) {

            }
        });
    }

}