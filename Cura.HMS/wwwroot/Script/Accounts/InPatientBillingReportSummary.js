function GetReportData(fromDate, toDate) {
    $.ajax({
        url: "/Billing/GetInPatientBillingReportSummary",
        data: {
            fromdate: fromDate,
            todate: toDate
        },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != null) {
                html = '';
                html += '<tr><td>In Patient Billing</td>';
                html += '<td>' + data.totalAdvanceReceived + '</td><td>' + data.totalAdvanceAdjusted + '</td><td>' + data.totalCharges + '</td><td>' + data.totalAmountPaid + '</td><td>' + data.totalAmountReturned + '</td><td>' + data.grandTotal + '</td></tr>';
                html += '<tr><td><span style="float: right;">Total</span></td><td>' + data.totalAdvanceReceived +
                    '</td><td>' + data.totalAdvanceAdjusted + '</td><td>' + data.totalCharges + '</td><td>' + data.totalAmountPaid + '</td><td>' + data.totalAmountReturned + '</td><td>' + data.grandTotal + '</td></tr>';
                $('#TblConsultancySummary > tbody').html(html);
            }
            else {
                html = '<tr><td colspan="5">No Data Found</td></tr>';
                $('#TblConsultancySummary > tbody').html(html);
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
    window.open("/Billing/PrintInPatientBillingReportSummary?fromdate=" + fromDate + "&todate=" + toDate);
}
document.addEventListener('keydown', function (event) {
    if (event.ctrlKey && event.keyCode == 80) { // CTRL+P
        GetPrint();
        event.preventDefault(); // Prevent the default browser behavior (e.g., printing the page)
    }
});