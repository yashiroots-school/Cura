function GetReportData(fromDate, toDate) {
    $.ajax({
        url: "/Billing/GetInPatientBillingReport",
        data: {
            fromdate: fromDate,
            todate: toDate
        },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != null) {
                if (data.billingSummary.length > 0) {
                    var html = '';
                    $.each(data.billingSummary, function (index, elem) {
                        html += '<tr>';
                        html += '<td>' + (index + 1) + '</td>';
                        html += '<td>' + elem.invoiceNo + '</td>';
                        html += '<td>' + elem.patientName + '</td>';
                        html += '<td>' + elem.billDate + '</td>';
                        html += '<td>' + elem.totalAdvanceReceived + '</td>';
                        html += '<td>' + elem.totalAdvanceAdjusted + '</td>';
                        html += '<td>' + elem.totalCharges + '</td>';
                        html += '<td>' + elem.totalAmountPaid + '</td>';
                        html += '<td>' + elem.totalAmountReturned + '</td>';
                        html += '<td>' + elem.createdBy + '</td>';

                        html += '</tr>';
                    });
                    if (data.summaryAll != null) {
                        var summary = data.summaryAll;
                        html += '<tr>';
                        html += '<td colspan = "4" style="text-align: right">Total</td>';
                        html += '<td>' + summary.totalAdvanceReceived + '</td>';
                        html += '<td>' + summary.totalAdvanceAdjusted + '</td>';
                        html += '<td>' + summary.totalCharges + '</td>';
                        html += '<td>' + summary.totalAmountPaid + '</td>';
                        html += '<td>' + summary.totalAmountReturned + '</td>';
                        html += '<td>Grand Total: ' + summary.grandTotal + '</td>';
                        html += '</tr>';
                    }
                    $('#TblCustomizedSummary > tbody').html(html);
                }
                else {
                    html = '<tr><td colspan="11" style="text-align:center">No data found</td></tr>';
                    $('#TblCustomizedSummary > tbody').html(html);
                }
            }
            else {
                html = '<tr><td colspan="10" style="text-align:center">No data found</td></tr>';
                $('#TblCustomizedSummary > tbody').html(html);
            }
        },
        error: function (errormessage) {

        }
    });
}

function GetReport() {
    var fromDate = $("#fromDate").val();
    var toDate = $("#toDate").val();
    GetReportData(fromDate, toDate);

}
function GetPrint() {
    var fromDate = $("#fromDate").val();
    var toDate = $("#toDate").val();
    window.open("/Billing/PrintInPatientBillingReport?fromdate=" + fromDate + "&todate=" + toDate);
}

document.addEventListener('keydown', function (event) {
    if (event.ctrlKey && event.keyCode == 80) { // CTRL+P
        GetPrint();
        event.preventDefault(); // Prevent the default browser behavior (e.g., printing the page)
    }
});