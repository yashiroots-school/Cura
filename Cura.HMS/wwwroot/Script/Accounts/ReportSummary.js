function GetReportData(fromDate, toDate) {
    $.ajax({
        url: "/Billing/GetReportSummary",
        data: {
            fromdate: fromDate,
            todate: toDate
        },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != null) {
                if (data.consultancySummary.length > 0) {
                    var html = '';
                    $.each(data.consultancySummary, function (index, elem) {
                        html += '<tr>';
                        html += '<td>' + (index + 1) + '</td>';
                        html += '<td>' + elem.billNo + '</td>';
                        html += '<td>' + elem.name + '</td>';
                        html += '<td>' + elem.doctor + '</td>';
                        html += '<td>' + elem.department + '</td>';                    
                        html += '<td>' + elem.date + '</td>';
                        //html += '<td>' + elem.totalAmount + '</td>';
                        //html += '<td>' + elem.discount + '</td>';
                        html += '<td>' + elem.totalRecieved + '</td>';
                        //html += '<td>' + elem.dueAmount + '</td>';
                        html += '<td>' + elem.totalAmount + '</td>';
                        //html += '<td>' + elem.preDue + '</td>';
                        html += '<td>' + elem.returnAmount + '</td>';
                        html += '<td>' + elem.staffName + '</td>';
                        html += '<td>' + elem.returnStaffName + '</td>';

                        html += '</tr>';
                    });
                    if (data.summaryAll != null) {
                        var summary = data.summaryAll;
                        html += '<tr>';
                        html += '<td colspan = "6" style="text-align: right">Total</td>';
                        html += '<td>' + summary.totalAmount + '</td>';
                        //html += '<td>' + summary.discount + '</td>';
                        html += '<td>' + summary.totalRecieved + '</td>';
                        //html += '<td>' + summary.dueAmount + '</td>';
                        html += '<td>' + summary.totalAmount + '</td>';
                        //html += '<td>' + summary.preDue + '</td>';
                        html += '<td>' + summary.returnAmount + '</td>';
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
    //
   window.open("/Billing/PrintReportSummary?fromdate=" + fromDate + "&todate=" + toDate);
    // return '<a href="/Billing/PrintReportSummary?fromdate=' + fromDate + '&todate=' + toDate + '></a>';
    //$.ajax({
    //    url: "/Billing/PrintReportSummary",
    //    data: {
    //        fromdate: fromDate,
    //        todate: toDate
    //    },
    //    type: "POST",
    //    dataType: "json",
    //    success: function (data) {

    //    },
    //    error: function (errormessage) {

    //    }
    //});
}