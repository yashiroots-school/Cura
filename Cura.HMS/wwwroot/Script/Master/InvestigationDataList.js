function LoadData() {
    $("#tblInvestigationDataReport").DataTable({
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



function ClickInvestigationDataName() {
    $('#InvestigationDataName').attr("readonly", false);
}
function SaveInvestigationList() {
   
    if ($('#InvestigationDataName').val() == "") {
        alert("Please enter the ListName");
        return;
    }
    $.ajax({
        url: "/InvestigationDataList/SaveInvestigationList", 
        data: { InvestigationDataId: $('#InvestigationDataId').val(), InvestigationDataName: $('#InvestigationDataName').val() },
        type: "POST",
        dataType: "json",
        success: function (result) {
            //clearCouncil();
            //var iscode = $.cookie("iscode");
            //if (iscode == "200") {
            $('#InvestigationDataName').val("").attr("readonly", true);
            alert(result);
            //    $("#mymessage").css("color", "green");
            //    $('#myalertbox').modal({
            //        backdrop: 'static'
            //    });
            //    $("#myalertbox").modal("show");
            //    $.cookie('iscode', null, { path: '/' })
            //}

        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}

function SaveInvestigationListItem() {
    if ($('#InvestigationListItem').val() == "") {
        alert("Please enter the ListName");
        return;
    }
 
    $.ajax({
        url: "/InvestigationDataList/SaveInvestigationListItem",
        data: { InvestigationListId: $('#InvestigationListId1').val(), InvestigationDataId: $('#InvestigationDataId').val(), InvestigationListItem: $('#InvestigationListItem').val() },
        type: "POST",
        dataType: "json",
        success: function (result) {
            alert(result);
            ClearDataListItem();
             
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}  
function ClearDataListItem() {
    $('#InvestigationDataId1,#InvestigationDataId,#InvestigationListItem').val('');
    $('#ItemSaveBtnId').text("Save");
    //window.Location = "../DataListItem/DataListItem";
    window.location.reload();

}  
function GetInvestigationListItem(InvestigationDataId) {
    
    $.ajax({
        url: "/InvestigationDataList/GetInvestigationListItem",
        data: { InvestigationDataId: InvestigationDataId },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != "") {
                $('#InvestigationListId1').val(data.InvestigationListId);
                $('#InvestigationDataId').val(data.InvestigationDataId);
                $('#InvestigationListItem').val(data.InvestigationListItem);
                $('#ItemSaveBtnId').text("Update");
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}


