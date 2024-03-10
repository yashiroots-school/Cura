function LoadCurrentDate() {
    //Load Date's in Page Load Time
    var outputDate = "";
    var currentMonth = "";
    var currentDate = "";

    var date = new Date();

    var intMonth = date.getMonth() + 1;
    var intDate = date.getDate();

    if (intMonth > 9) {
        currentMonth = intMonth;
    }
    else {
        currentMonth = "0" + intMonth;
    }

    if (intDate > 9) {
        currentDate = intDate;
    }
    else {
        currentDate = "0" + intDate;
    }

    outputDate = date.getFullYear() + "-" + currentMonth + "-" + currentDate;
    document.getElementById("Datecurrent").value = outputDate;
}
function LoadFromToDate() {
    //Load Date's in Page Load Time
    //var date = new Date();
    //var currentDate = "";
    //var fromDate = "";

    //if (date.getDate() > 9) {
    //    currentDate = date.getFullYear() + "-0" + (date.getMonth() + 1) + "-" + date.getDate();
    //}
    //else {
    //    currentDate = date.getFullYear() + "-0" + (date.getMonth() + 1) + "-0" + date.getDate();
    //}

    //if ((date.getDate() - 1) > 9) {
    //    fromDate = date.getFullYear() + "-0" + (date.getMonth() + 1) + "-" + (date.getDate() - 1)
    //}
    //else {
    //    fromDate = date.getFullYear() + "-0" + (date.getMonth() + 1) + "-0" + (date.getDate() - 1)
    //}

    //document.getElementById("fromDate").value = fromDate;
    //document.getElementById("toDate").value = currentDate;

    var today = new Date();
    let yyyy = today.getFullYear();
    let mm = today.getMonth() + 1; // Months start at 0!
    let dd = today.getDate();

    if (dd < 10) dd = '0' + dd;
    if (mm < 10) mm = '0' + mm;

    let formattedToday = yyyy + '-' + mm + '-' + dd;


    document.getElementById("fromDate").value = formattedToday;
    document.getElementById("toDate").value = formattedToday;
}
function isNumber(evt) {
    evt = (evt) ? evt : window.event;
    var charCode = (evt.which) ? evt.which : evt.keyCode;
    if (charCode > 31 && (charCode < 48 || charCode > 57)) {
        return false;
    }
    return true;
}

function showModelDialogBox(title, body,
    btnSuccessDisplay = true, btncloseDisplay = true,
    btnSuccessHtml = "", btncloseHtml = "",
    btnSuccessFn = "", btnCloseFn = "",
    btnSuccesshref = "", btnClosehref = "") {

    var modal = $('#modelDialogBox');

    if (title == "Change Doctor") {
        modal.removeAttr('tabindex');
    }
    else {
        modal.attr('tabindex', '-1');
    }
    modal.find('.modal-title').text(title);
    modal.find('#modelBody').html(body);

    //Display Button
    if (!btnSuccessDisplay) {
        modal.find('.btn-primary').css('display', 'none');
    }
    else {
        modal.find('.btn-primary').css('display', 'block');
    }

    if (!btncloseDisplay) {
        modal.find('.btn-secondary').css('display', 'none');
    }
    else {
        modal.find('.btn-secondary').css('display', 'block');
    }

    //button text
    modal.find('.btn-primary').html(btnSuccessHtml);
    modal.find('.btn-secondary').html(btncloseHtml);

    ////onclick
    modal.find('.btn-primary').attr("onclick", btnSuccessFn);
    modal.find('.btn-secondary').attr("onclick", btnCloseFn);

    //href
    //modal.find('.btn-primary').attr('href', btnSuccesshref);
    //modal.find('.btn-secondary').attr('href', btnClosehref);

    $('#modelDialogBox').modal('show');
}

//Search dropdown
$(document).ready(function () {
        $('select').select2();
   // $('select').multiselect();
});

//close model dialog box
function closeModelDialogBox() {
    var modal = $('#modelDialogBox');

    modal.find('.modal-title').text("");
    modal.find('#modelBody').html("");
    modal.find('.btn-primary').html("");
    modal.find('.btn-secondary').html("");
    modal.find('.btn-primary').attr("onclick", "");
    modal.find('.btn-secondary').attr("onclick", "");

    $('#modelDialogBox').modal('hide');
}
