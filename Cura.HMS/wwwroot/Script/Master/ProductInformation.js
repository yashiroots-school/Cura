
function LoadData() {
    $("#tblProductInfoReport").DataTable({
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
            //url: "/ProductInformation/LoadTable",
            url: url_ProductLoadTable,
            type: "POST",
            contentType: "application/json",
            dataType: "json",
            data: function (data) {
                return JSON.stringify(data);
            }
        },
        columns: [

            { data: "productInformationId" },
            //{ data: "productCode" },
            { data: "productName" },
            { data: "hnsCode" },
            { data: "tax" },
            {
                data: "productInformationId",
                render: function (data, type, row) {
                    if (isAdmin == "true") {
                        var html = '';
                        html += `<a href="/ProductInformation/Edit/${data}"><img src="/Cura/img/edit.png" alt="print" width="20px;"></a>`;
                        //html += `<a href="/Manufacture/View/${data}"><img src="/Cura/img/view.png" alt="print" width="20px;"></a>`;
                        html += `<span onclick="DeleteProductInfoDetsils(${data})"><img src="/Cura/img/delete.png" alt="print" width="20px;"></span>`;
                        return html;
                    }
                    else {
                        var IsPremssion = permissions.filter(x => x.SubModuleName == 'PharmacyMaster' && x.ModuleName == 'Pharmacy');
                        var IsEdit = IsPremssion == undefined ? false : (IsPremssion[0].Edit ? true : false);
                        var IsDelete = IsPremssion == undefined ? false : (IsPremssion[0].Delete ? true : false);

                        var html = '';
                        if (IsEdit) {
                            html += `<a href="/ProductInformation/Edit/${data}"><img src="/Cura/img/edit.png" alt="print" width="20px;"></a>`;
                        }
                        if (IsDelete) {
                            html += `<span onclick="DeleteProductInfoDetsils(${data})"><img src="/Cura/img/delete.png" alt="print" width="20px;"></span>`;
                        }
                        //html += `<a href="/Manufacture/View/${data}"><img src="/Cura/img/view.png" alt="print" width="20px;"></a>`;
                        //html += `<span onclick="DeleteStaffDetsils(${data})"><img src="/Cura/img/delete.png" alt="print" width="20px;"></span>`;
                        return html;
                    }
                }
            }
        ]
    });
}

var permissions = [];
var obj = {};
function getPemissions() {
    $.ajax({
        url: "/DashboardReception/GetPermissions",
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
                permissions.push(obj);
            }


        },
        error: function (errormessage) {
        }
    });
}

function CreateNew() {
    window.location.href = url_Create;
}

function GoBack() {
    window.location.href = url_ManageProductInfo;
}

function SaveData() {
    
    if ($('#ProductCode').val() == "") {
        alert("please enter ProductCode");
        return;
    }
    else if ($('#ProductName').val() == "") {
        alert("please enter ProductName");
        return;
    }
    else if ($('#HNSCode').val() == "") {
        alert("please enter HNS Code");
        return;
    }
    else if ($('#Tax').val() == "") {
        alert("please enter GST");
        return;
    }
    else if ($('#Sgst').val() == "") {
        alert("please enter Sgst");
        return;
    }
    $.ajax({
        url: "/ProductInformation/SaveData",
        data: {

            ProductInformationId: $('#ProductInformationId').val(),
            ProductCode: $('#ProductCode').val(),
            ProductName: $('#ProductName').val(),
            HNSCode: $('#HNSCode').val(),
            Tax: $('#Tax').val(),
            Igst: $('#Igst').val(),
            Sgst: $('#Sgst').val(),
            Cgst: $('#Cgst').val(),
            IsTaxinclusive: $('#IsTaxinclusive').val(),
            FullName: $('#FullName').val(),
            Division: $('#Division').val(),
            Supplier: $('#Supplier').val(),
            UnitDesc: $('#UnitDesc').val(),
            Category: $('#Category').val(),
            SubCategory: $('#SubCategory').val(),
            ProductType: $('#ProductType').val(),
            ScheduleCode: $('#ScheduleCode').val(),
            ScheduleType: $('#ScheduleType').val(),
            HSNCode: $('#HSNCode').val(),
            BarCode: $('#BarCode').val(),
            CheckCostInReturn: $('#CheckCostInReturn').val(),
            IsTopProduct: $('#IsTopProduct').val(),
            LooseQtyAsNewBatch: $('#LooseQtyAsNewBatch').val(),
            ProductTpeforTheProduction: $('#ProductTpeforTheProduction').val(),
            AllowSlabBilling: $('#AllowSlabBilling').val(),
            BarCodeDesignDisplayCaption: $('#BarCodeDesignDisplayCaption').val(),
            IndentProductGroup: $('#IndentProductGroup').val(),
            IsMultiBatch: $('#IsMultiBatch').val(),
            MaintainSingleBatch: $('#MaintainSingleBatch').val(),
            MarkUpRate1: $('#MarkUpRate1').val(),
            MarkDownRate1: $('#MarkDownRate1').val(),
            MarkUpRate2: $('#MarkUpRate2').val(),
            SalepriceAndmrpCalcPercent: $('#SalepriceAndmrpCalcPercent').val(),
            MarketDownRate: $('#MarketDownRate').val(),
            TouchscreeName: $('#TouchscreeName').val(),
            AcceptRemarkbill: $('#AcceptRemarkbill').val(),
            IsGiftRemarksproducts: $('#IsGiftRemarksproducts').val(),
            AcceptRangeForSerialNumber: $('#AcceptRangeForSerialNumber').val(),
            OrderType: $('#OrderType').val(),
            ScheduleId:$('#ddlSchedule').val()
        },
        type: "POST",
        dataType: "json",
        success: function (result) {
            alert(result);
            //ClearDataListItem();
            if (result != "Error")
                window.location.href = url_ManageProductInfo;
            //window.Location = "../Manufacture/ManageManufacture";
        },
        error: function (errormessage) {

        }
    });
}


function DeleteProductInfoDetsils(id) {

    $.ajax({
        url: "/ProductInformation/Delete",
        data: {
            ProductInformationId: id,
        },
        type: "POST",
        dataType: "json",
        success: function (data) {
            //LoadData();
            alert(data);
            window.location.href = url_ManageProductInfo;
        },
        error: function (errormessage) {

        }
    });
}