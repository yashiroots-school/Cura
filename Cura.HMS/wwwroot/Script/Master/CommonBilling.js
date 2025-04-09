
function LoadDatacommanbilling() {

    $("#tblPOReport").DataTable({
        autoWidth: true,
        processing: true,
        serverSide: true,
        paging: true,
        retrieve: true,
        searching: { regex: true },
        ajax: {
            url: url_load,
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                data.startDate = $('#FromDate_').val() == '' ? null : $('#FromDate_').val();
                data.endDate = $('#ToDate_').val() == '' ? null : $('#ToDate_').val();
                data.deptId = $('#ddlDeptId_').val() == '' ? null : parseInt($('#ddlDeptId_').val());
                data.categoryId = $('#ddlPatientCategory').val() == '' ? null : parseInt($('#ddlPatientCategory').val());
                data.patientType = parseInt($('#ddlPatientType').val());
                data.bAayushman = $('#aayushman').val() == '' ? null: parseInt($('#aayushman').val());
                return JSON.stringify(data);
            }
        },
        columns: [

            { data: "srNo" },
            { data: "name" },
            { data: "cardNo" },
            { data: "patientType" },
            { data: "contactNumber" },
            { data: "lastBillDatestring" },
            {
                //data: "paitentId",
                render: function (data, type, row) {
                    var id = row.paitentId;
                    var cardNo = row.cardNo;
                    var html = `<div class="container" style="width:150px;">`;
                    html += `<div class="row">`;
                    html += `<div style="display:none"><input type="text" id="txtId" /></div>`;
                    if (isAdmin) {
                        html += `<span onclick="Edititems(${id},'${cardNo}')"><img src="/Cura/img/edit.png" alt="print" width="20px;"></span>&nbsp`;
                        //html += `<span class="print-icon" onclick="GetPrintCommonBill(${id})"><img src="/Cura/img/print.svg" alt="View Image" height="15px;"></a></span>&nbsp&nbsp`;
                    }
                    else {
                        var IsPremssion = permissions.filter(x => x.SubModuleName == 'CommonBilling' && x.ModuleName == 'Account');
                        var IsEdit = IsPremssion == undefined ? false : (IsPremssion[0].Edit ? true : false);
                        var IsView = IsPremssion == undefined ? false : (IsPremssion[0].View ? true : false);
                        if (IsEdit) {
                            html += `<span onclick="Edititems(${id},${cardNo})"><img src="/Cura/img/edit.png" alt="print" width="20px;"></span>&nbsp`;
                        }
                        if (IsView) {
                            html += `<span class="print-icon" onclick="GetPrintCommonBill(${id})"><img src="/Cura/img/print.svg" alt="View Image" height="15px;"></a></span>&nbsp&nbsp`;
                        }
                    }
                    return html;
                }
            }
        ]
    });
}
//var datepickers = [{
//    id: 'startdate',
//    coid: 'enddate',
//    value: null,
//    limiter: 'minDate'
//}, {
//    id: 'enddate',
//    coid: 'startdate',
//    value: null,
//    limiter: 'maxDate'
//}
//];
//Limit datepicker options to those valid for current dataset
//var dates = myDataTable.column(3).data().unique().sort();
//var minDate = dates[0];
//var maxDate = dates[dates.length - 1];
////datepicker objects definition
//$('.datepicker').datepicker({
//    dateFormat: 'yy/mm/dd',
//    changeMonth: true,
//    defaultDate: minDate,
//    changeYear: true,
//    yearRange: minDate.substr(0, 4) + ':' + maxDate.substr(0, 4),
//    onSelect: function (selectedDate) {
//        let datepicker = datepickers.find(entry => entry.id == $(this).attr('id'));
//        $(`#${datepicker.coid}`).datepicker('option', datepicker.limiter, selectedDate);
//        datepicker.value = yymmddUTC(selectedDate);
//        myDataTable.draw();
//    }
//}).on('change', function () {
//    datepickers[datepickers.findIndex(item => item.id == $(this).attr('id'))].value = yymmddUTC($(this).val());
//    myDataTable.draw();
//});
////External search function
//$.fn.DataTable.ext.search.push((settings, row) => {
//    let rowDate = yymmddUTC(row[3]);
//    return (rowDate >= datepickers[0].value || datepickers[0].value == null) && (rowDate <= datepickers[1].value || datepickers[1].value == null);
//});

function SearchCommonBilling() {
    $('#tblPOReport').DataTable().draw();
}
function ChangeOn() {

    $('#on').addClass('btn-primary');
    $('#off').removeClass('btn-primary');
    $('#aayushman').val(1);
    $('#ddlPatientCategory').prop('disabled', true);
    //$('#tblPOReport').DataTable().draw();
    SearchCommonBilling();
}
function ChangeOff() {

    $('#off').addClass('btn-primary');
    $('#on').removeClass('btn-primary');
    $('#aayushman').val(0);
    $('#ddlPatientCategory').prop('disabled', false);
    //$('#tblPOReport').DataTable().draw();
    SearchCommonBilling();
}

var permissions = [];
var obj = {};
function getPemissions() {
    $.ajax({
        url: "/CommonBilling/GetPermissions",
        type: "POST",
        success: function (result) {

            for (var i = 0; i < result.length; i++) {
                obj = {};
                obj.RoleId = result[i].roleId;
                obj.ModuleName = result[i].moduleName;
                obj.SubModuleName = result[i].subModuleName;
                obj.Create = result[i].create;
                obj.View = result[i].view;
                obj.Edit = result[i].edit;
                obj.Delete = result[i].edit;
                permissions.push(obj);
            }
        },
        error: function (errormessage) {
        }
    });
}
//function Edititems(id) {

//    $('#txtId').val(id);
//    window.location.href = '/CommonBilling/Edititems/' + id;
//}
function Edititems(id, cardNo) {
    console.log(id, cardNo)
    debugger
    $('#txtId').val(id);
    window.location.href = '/CommonBilling/Edititems?Id=' + id + '&CardNo=' + encodeURIComponent(cardNo);
}
function GetPrintCommonBill(id) {

    $('#txtId').val(id);
    //window.open('/CommonBilling/PrintCommonBillReport?PatientId=' + id);
    window.open('/CommonBilling/Edititems?Id=' + id + ' &CardNo=' + encodeURIComponent(cardNo));
}



