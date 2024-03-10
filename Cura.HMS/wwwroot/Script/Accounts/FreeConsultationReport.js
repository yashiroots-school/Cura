function GetReportData(fromDate, toDate) {
    $.ajax({
        url: "/Billing/GetFreeConsultationSummary",
        data: {
            fromdate: fromDate,
            todate: toDate
        },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != null) {
                if (data.length > 0) {
                    var html = '';
                    $.each(data, function (index, elem) {
                        html += '<tr>';
                        html += '<td>' + (index + 1) + '</td>';
                        html += '<td>' + elem.tokenNo + '</td>';
                        html += '<td>' + elem.patientName + '</td>';
                        html += '<td>' + elem.date + '</td>';
                        html += '<td>' + elem.department + '</td>';
                        html += '<td>' + elem.doctor + '</td>';
                        html += '<td>' + elem.user + '</td>';

                        html += '</tr>';
                    });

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
    window.open("/Billing/PrintFreeConsultationSummary?fromdate=" + fromDate + "&todate=" + toDate);
}