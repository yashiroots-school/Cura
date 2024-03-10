function GetReportData(fromDate, toDate) {
    $.ajax({
        url: "/Billing/GetConsultancySummary",
        data: {
            fromdate: fromDate,
            todate: toDate
        },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != null) {
                html = '';
                html += '<tr><td>Consultancy</td>';
                html += '<td>' + data.totalRecieved + '</td><td>' + data.totalAmount + '</td><td>' + data.returnAmount + '</td><td>' + data.grandTotal + '</td></tr>';
                html += '<tr><td><span style="float: right;">Total</span></td><td>' + data.totalRecieved +
                    '</td><td>' + data.totalAmount + '</td><td>' + data.returnAmount + '</td><td>' + data.grandTotal + '</td></tr>';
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
    window.open("/Billing/PrintConsultancySummary?fromdate=" + fromDate + "&todate=" + toDate);
}
