var CommonBill = {} || CommonBill;
CommonBill.TotalDue = 0;
CommonBill.BillData = [];
CommonBill.adavanceBalance = 0;
CommonBill.receivedBalance = 0;
CommonBill.discountBalance = 0;

CommonBill.GetBillDetails = function () {

    var patientRegistrationId = $("#patientRegistrationId").val();
    var visitId = $("#ddlVisitNumber").find(':selected').val();
    var ddlBillType = $("#ddlBillType").find(':selected').val();
    var ddlBillType = $("#ddlBillType").find(':selected').val();
    var cardNo = $("#cardNo").val();
    console.log(cardNo)
    $.ajax({
        url: "/CommonBilling/GetCommonBillingItems",
        data: { Id: patientRegistrationId, visitId: visitId, billType: ddlBillType, cardNo: cardNo },
        type: "POST",
        success: function (result) {
            $('#commonBillDetailsList').html(result);
            CommonBill.TotalDue = ($("#totalDue").val() != null && $("#totalDue").val() != undefined) ? $("#totalDue").val() : 0;
            CommonBill.attacheEvents();

            $('#tblPOEdit .itemSelect').each(function () {
                var item = {};
                var id = $(this).attr('id');
                item.id = id;
                item.rec = $("#rec_" + id).val() != null && $("#rec_" + id).val() != undefined ? parseFloat($("#rec_" + id).val()) : 0.00;
                item.total = $("#TotalAmount_" + id).val() != null && $("#TotalAmount_" + id).val() != undefined ? parseFloat($("#TotalAmount_" + id).val()) : 0.00;
                item.disc = $("#Discount_" + id).val() != null && $("#Discount_" + id).val() != undefined ? parseFloat($("#Discount_" + id).val()) : 0.00;
                item.due = $("#Due_" + id).val() != null && $("#Due_" + id).val() != undefined ? parseFloat($("#Due_" + id).val()) : 0.00;
                CommonBill.BillData.push(item);
            });
            CommonBill.adavanceBalance = $("#txtAdvance").val() != null && $("#txtAdvance").val() != undefined ? parseFloat($("#txtAdvance").val()) : 0.00;
            CommonBill.receivedBalance = $("#totalRecieved").val() != null && $("#totalRecieved").val() != undefined ? parseFloat($("#totalRecieved").val()) : 0.00;
        },
        error: function (errormessage) {
        }
    });
}

CommonBill.attacheEvents = function () {
    $("#ddlPaymentMode").select2();
    $(".check-all").click(function () {
        if ($(this).is(":checked")) {
            $('.itemSelect').prop('checked', 'checked');
            $('.itemSelect').parent().addClass("checked");
        }
        else {
            $('.itemSelect').prop('checked', false);
            $('.itemSelect').parent().removeClass("checked");
        }
        CommonBill.ResetBillAdvance();
        CommonBill.CheckAdavanceAddOrRemove();
    });

    $("#printAll").click(function () {
        debugger;
        var billNo = [];
        var cardNo = $("#cardNo").val();
        $('#tblPOEdit .itemSelect').each(function () {
            if ($(this).prop('checked')) {
                var id = $(this).attr('item-billNo');
                 //$(this).attr('item-cardNo');
                billNo.push(id);
            }
        });
        if (billNo.length > 0)
            $("#printAll").attr("href", "/CommonBilling/PrintCommonBillReportAll?PatientId=" + $("#patientRegistrationId").val() + "&billIds=" + billNo + "&cardNo=" + encodeURIComponent(cardNo))
        else
         //$("#printAll").attr("href", "/CommonBilling/PrintCommonBillReport?PatientId=" + $("#patientRegistrationId").val())
      
        $("#printAll").attr("href", '/CommonBilling/PrintCommonBillReport?PatientId=' + $("#patientRegistrationId").val() + '&CardNo=' + encodeURIComponent(cardNo));

        //$.ajax({
        //    url: '/CommonBilling/PrintCommonBillReportAll?PatientId='+ $("#patientRegistrationId").val(),
        //    data: {
        //        patientRegistrationId: $("#patientRegistrationId").val(),
        //        billIds: billNo
        //    },
        //    type: "post",
        //    datatype: "json",

        //});
    });


    $('body').off('click', '.itemSelect');
    $('body').on('click', '.itemSelect', function () {
        if (this.checked) {
            $(this).prop('checked', 'checked');
            $(this).parent().addClass("checked");
        }
        else {
            $(this).prop('checked', false);
            $(this).parent().removeClass("checked");
        }

        totalChecked = $(".checked input:checkbox:checked").length;
        totalCheckboxes = $(".itemSelect").length;
        if (totalCheckboxes != totalChecked) {
            $('.check-all').prop('checked', false);
            $('.check-all').parent().removeClass('checked');
        }
        else if (totalCheckboxes == totalChecked) {
            $('.check-all').prop('checked', 'checked');
            $('.check-all').parent().addClass('checked');
        }
        CommonBill.ResetBillAdvance();
        CommonBill.CheckAdavanceAddOrRemove();

    });


    $('body').off('change', '#ddlVisitNumber');
    $('body').on('change', '#ddlVisitNumber', function () {
        CommonBill.GetBillDetails();
    });
    $('body').off('change', '#ddlBillType');
    $('body').on('change', '#ddlBillType', function () {
        CommonBill.GetBillDetails();
    });

    $('body').off('click', '#isAdavance');
    $('body').on('click', '#isAdavance', function () {
        CommonBill.CheckAdavanceAddOrRemove();

    });

    $('body').off('click', '#btnSave');
    $('body').on('click', '#btnSave', function () {
        CommonBill.SaveBill();
    });

    $('body').off('click', '.billDiscount');
    $('body').on('click', '.billDiscount', function () {
        CommonBill.SaveBill();
    });

}

CommonBill.SetAdavanceonBill = function (id) {
    var advance = CommonBill.adavanceBalance;
    var index = CommonBill.BillData.findIndex(x => x.id == id);
    var billItem = CommonBill.BillData[index];
    var due = billItem.due;
    var recevied = $("#rec_" + id).val() != null && $("#rec_" + id).val() != undefined ? parseFloat($("#rec_" + id).val()) : 0.00;
    if (due > 0 && advance > 0) {
        if (due <= advance) {
            recevied = recevied + (due - recevied);
            advance = advance - (due - billItem.rec);
            $("#rec_" + id).val(recevied.toFixed(2));
            $("#Due_" + id).val((due - recevied).toFixed(2));
        }
        else {
            recevied = recevied + advance;
            $("#rec_" + id).val(recevied.toFixed(2));
            $("#Due_" + id).val((due - advance).toFixed(2));
            advance = advance - advance;
        }
    }
    CommonBill.adavanceBalance = advance;
}

CommonBill.ResetBillAdvance = function () {
    $('#tblPOEdit .itemSelect').each(function () {
        var id = $(this).attr('id');
        var index = CommonBill.BillData.findIndex(x => x.id == id);
        var billItem = CommonBill.BillData[index];
        $("#rec_" + id).val(billItem.rec.toFixed(2));
        $("#Discount_" + id).val(billItem.disc.toFixed(2));
        $("#Due_" + id).val(billItem.due.toFixed(2));
    });
    CommonBill.SettlementSum();
}

CommonBill.CheckAdavanceAddOrRemove = function () {
    var bAdanaceAmount = $("#isAdavance").prop('checked');
    if (bAdanaceAmount) {
        var advance = $("#txtAdvance").val() != null && $("#txtAdvance").val() != undefined ? parseFloat($("#txtAdvance").val()) : 0.00;
        CommonBill.adavanceBalance = advance;
        if (advance > 0) {
            totalChecked = $(".checked input:checkbox:checked").length;
            if (totalChecked > 0) {                                     //apply for selected item
                $('#tblPOEdit .itemSelect').each(function () {
                    if ($(this).prop('checked')) {
                        var id = $(this).attr('id');
                        CommonBill.SetAdavanceonBill(id);
                    }
                });
            }
            else {                                                      // apply for all
                $('#tblPOEdit .itemSelect').each(function () {
                    var id = $(this).attr('id');
                    CommonBill.SetAdavanceonBill(id);
                });
            }
        }
    }
    else {                                                              //reset
        CommonBill.ResetBillAdvance();
    }
    CommonBill.SettlementSum();
}

CommonBill.ReceivedAmountCheck = function () {

    var recieved = $("#totalRecieved").val() != null && $("#totalRecieved").val() != undefined && $("#totalRecieved").val() != '' ? parseFloat($("#totalRecieved").val()) : 0.00;
    CommonBill.receivedBalance = recieved;

    totalChecked = $(".checked input:checkbox:checked").length;
    if (totalChecked > 0) {                                     //apply for selected item
        $('#tblPOEdit .itemSelect').each(function () {
            if ($(this).prop('checked')) {
                var id = $(this).attr('id');
                CommonBill.SetReceivedonBill(id);
            }
        });
    }
    else {                                                      // apply for all
        $('#tblPOEdit .itemSelect').each(function () {
            var id = $(this).attr('id');
            CommonBill.SetReceivedonBill(id);
        });
    }
}
CommonBill.DiscountAmountCheck = function () {

    var recieved = $("#totalDiscount").val() != null && $("#totalDiscount").val() != undefined && $("#totalDiscount").val() != '' ? parseFloat($("#totalDiscount").val()) : 0.00;
    CommonBill.discountBalance = recieved;
    totalChecked = $(".checked input:checkbox:checked").length;
    if (totalChecked > 0) {                                     //apply for selected item
        $('#tblPOEdit .itemSelect').each(function () {
            if ($(this).prop('checked')) {
                var id = $(this).attr('id');
                CommonBill.SetDiscountOnBill(id);
            }
        });
    }
    else {                                                      // apply for all
        $('#tblPOEdit .itemSelect').each(function () {
            var id = $(this).attr('id');
            CommonBill.SetDiscountOnBill(id);
        });
    }

}

CommonBill.SetReceivedonBill = function (id) {

    var receiveTotal = CommonBill.receivedBalance;
    var index = CommonBill.BillData.findIndex(x => x.id == id);
    var billItem = CommonBill.BillData[index];
    var due = billItem.due; //- parseFloat($("#Discount_" + id).val());
    var recevied = billItem.rec;
    var ttl = billItem.total;
    var dis = parseFloat($("#Discount_" + id).val());
    if (due > 0) {
        if (due <= receiveTotal) {
            recevied = recevied + due;
            receiveTotal = receiveTotal - due;
            $("#rec_" + id).val(recevied.toFixed(2));
            $("#Due_" + id).val((ttl - (recevied + dis)).toFixed(2));
        }
        else {

            recevied = recevied + receiveTotal;
            $("#rec_" + id).val(recevied.toFixed(2));
            $("#Due_" + id).val((ttl - (recevied + dis)).toFixed(2));
            receiveTotal = receiveTotal - receiveTotal;
        }
    }
    CommonBill.receivedBalance = receiveTotal;
    debugger
    $("#TransactionAmount").val(recevied);
    calculateTotalDue();
}
CommonBill.SetDiscountOnBill = function (id) {

    var discountTotal = CommonBill.discountBalance;
    var index = CommonBill.BillData.findIndex(x => x.id == id);
    var billItem = CommonBill.BillData[index];
    var due = billItem.due;//- parseFloat($("#rec_" + id).val());
    var rcv = parseFloat($("#rec_" + id).val());
    var ttl = billItem.total;
    var discount = billItem.disc;
    if (due > 0) {
        if (due <= discountTotal) {
            discount = discount + due;
            discountTotal = discountTotal - discount;

            $("#Discount_" + id).val(discount.toFixed(2));
            $("#Due_" + id).val((ttl - (rcv + discount)).toFixed(2));
        }
        else {
            discount = discount + discountTotal;
            $("#Discount_" + id).val(discount.toFixed(2));
            $("#Due_" + id).val((ttl - (rcv + discount)).toFixed(2));
            discountTotal = discountTotal - discountTotal;
        }
    }
    CommonBill.discountBalance = discountTotal;
    calculateTotalDue();
}
function calculateTotalDue() {
    var totalDueForAll = 0;
    $('.due-input').each(function () {
        totalDueForAll += parseFloat($(this).val());
    });
    $("#totalDue").val(totalDueForAll.toFixed(2)); // Update the total due in the UI
}


CommonBill.ReceivedAmountTotal = function () {
    var recieved = $("#totalRecieved").val() != null && $("#totalRecieved").val() != undefined && $("#totalRecieved").val() != '' ? parseFloat($("#totalRecieved").val()) : 0.00;

}

CommonBill.SettlementSum = function () {

    var rec = 0.00;
    var disc = 0.00;
    var due = 0.00;
    var total = 0.00;
    var totalChecked = $(".checked input:checkbox:checked").length;
    $('#tblPOEdit .itemSelect').each(function () {
        var _rec = 0.00;
        var _disc = 0.00;
        var _due = 0.00;
        var _total = 0.00;

        if (totalChecked > 0) {
            if ($(this).prop('checked')) {
                var id = $(this).attr('id');
                _rec = $("#rec_" + id).val() != null && $("#rec_" + id).val() != undefined ? parseFloat($("#rec_" + id).val()) : 0.00;
                _disc = $("#Discount_" + id).val() != null && $("#Discount_" + id).val() != undefined ? parseFloat($("#Discount_" + id).val()) : 0.00;
                _due = $("#Due_" + id).val() != null && $("#Due_" + id).val() != undefined ? parseFloat($("#Due_" + id).val()) : 0.00;
                _total = $("#TotalAmount_" + id).val() != null && $("#TotalAmount_" + id).val() != undefined ? parseFloat($("#TotalAmount_" + id).val()) : 0.00;
            }
        }
        else {
            var id = $(this).attr('id');
            _rec = $("#rec_" + id).val() != null && $("#rec_" + id).val() != undefined ? parseFloat($("#rec_" + id).val()) : 0.00;
            _disc = $("#Discount_" + id).val() != null && $("#Discount_" + id).val() != undefined ? parseFloat($("#Discount_" + id).val()) : 0.00;
            _due = $("#Due_" + id).val() != null && $("#Due_" + id).val() != undefined ? parseFloat($("#Due_" + id).val()) : 0.00;
            _total = $("#TotalAmount_" + id).val() != null && $("#TotalAmount_" + id).val() != undefined ? parseFloat($("#TotalAmount_" + id).val()) : 0.00;
        }


        rec = rec + _rec;
        disc = disc + _disc;
        due = due + _due;
        total = total + _total;
    });
    $("#totalRecieved").val(rec.toFixed(2));
    $("#totalDiscount").val(disc.toFixed(2));
    $("#totalDue").val(due.toFixed(2));
    $("#totalAmount").val(total.toFixed(2));
}

CommonBill.SaveBill = function () {

    var billItem = [];
    var totalChecked = $(".checked input:checkbox:checked").length;
    $('#tblPOEdit .itemSelect').each(function () {
        var item = {};
        if (totalChecked > 0) {
            if ($(this).prop('checked')) {
                var ids = $(this).attr("item-id");
                if (ids != "" && ids != undefined) {
                    item.OrderId = $(this).attr('id');
                    item.ID = $(this).attr("item-id");
                    item.billType = $(this).attr("data-billingtype");
                    item.receiveAmount = $("#rec_" + item.OrderId).val();
                    item.totalAmount = $("#TotalAmount_" + item.OrderId).val();
                    item.discountAmount = $("#Discount_" + item.OrderId).val();
                    item.dueamount = $("#Due_" + item.OrderId).val();
                    item.PatinetRegistrationId = $("#patientRegistrationId").val();
                    billItem.push(item);
                }
            }
        }
        else {
            var ids = $(this).attr("item-id");
            if (ids != "" && ids != undefined) {
                item.OrderId = $(this).attr('id');
                item.ID = $(this).attr("item-id");
                item.billType = $(this).attr("data-billingtype");
                item.receiveAmount = $("#rec_" + item.OrderId).val();
                item.totalAmount = $("#TotalAmount_" + item.OrderId).val();
                item.discountAmount = $("#Discount_" + item.OrderId).val();
                item.dueamount = $("#Due_" + item.OrderId).val();
                item.PatinetRegistrationId = $("#patientRegistrationId").val();
                billItem.push(item);
            }
        }
    });

    if (billItem.length < 0) {
        alert("Please select a bill");
        return;
    }
    else {

        var PostCommonBillDTO = {
            billItem: billItem,
            isAdvanceCheck: $("#isAdavance").prop('checked'),
            advanceAmount: $("#txtAdvance").val(),
            patientRegistrationId: $("#patientRegistrationId").val(),
            visitId: $("#ddlVisitNumber").find(':selected').val(),
            paymentMode: $("#ddlPaymentMode").find(':selected').val(),
            TransactionNo: $("#TransactionNo").val(),
            TransactionDate: $("#TransactionDate").val(),
            BankName: $("#BankName").val(),
            TransactionAmount: $("#TransactionAmount").val(),
            PayeeName: $("#PayeeName").val()
        }

        $.ajax({
            url: "/CommonBilling/PostCommonBill",
            data: {
                postData: PostCommonBillDTO
            },
            type: "POST",
            dataType: "json",
            success: function (data) {
                if (data != null && data.isSuccess) {
                    alert(data.message);
                    window.location.href = "/CommonBilling/Index/";
                }
            },
            error: function (errormessage) {
            }
        });

    }
}
function setTodayTransactionDate() {
    const today = new Date();
    const year = today.getFullYear();
    const month = String(today.getMonth() + 1).padStart(2, '0'); // Months are 0-indexed
    const day = String(today.getDate()).padStart(2, '0');
    const formattedDate = `${year}-${month}-${day}`;
    $("#TransactionDate").val(formattedDate);
}
function toggleTransactionDiv() {
    debugger
    var selectedText1 = $("#ddlPaymentMode").select2('data');
   var  selectedText = selectedText1[0].text;
    if (selectedText == "Cash" ||selectedText== "") {
        $("#TransactionDiv").hide();
        $("#TransactionDiv input").removeAttr("required");
        $("#TransactionAmount").val(0);
        $("#TransactionDate").val();
    } else {
        $("#TransactionDiv").show();
        $("#TransactionDiv input").attr("required", "required");
        var Recieved = $("#totalRecieved").val();
        $("#TransactionAmount").val(Recieved);
        setTodayTransactionDate()
        //$("#TransactionDate").val();
    }
}
$("#ddlPaymentMode").on('change', function () {
    toggleTransactionDiv();
});
$(document).ready(function () {
    function PrintBill(billNo) {
        alert(billNo);
    }
    $("#ddlPaymentMode").on('change', function () {
        toggleTransactionDiv();
    });
        //toggleTransactionDiv();
    
});
getPemissions();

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

                var IsPremssion = permissions.filter(x => x.SubModuleName == 'CommonBilling' && x.ModuleName == 'Account');
                var IsEdit = IsPremssion == undefined ? false : (IsPremssion[0].Edit ? true : false);
                var IsView = IsPremssion == undefined ? false : (IsPremssion[0].View ? true : false);

                if (!IsEdit) {
                    $("#txtReceived").attr('disabled', 'disabled');
                    $("#Dis").attr('disabled', 'disabled');
                    $("#finalSettlementbtn").attr('disabled', 'disabled');
                    $("#btnSave").attr('disabled', 'disabled');
                }
            }
            //if (result.length == 0) {
            //    $("#txtReceived").attr('disabled', 'disabled');
            //    $("#Dis").attr('disabled', 'disabled');
            //    $("#finalSettlementbtn").attr('disabled', 'disabled');
            //    $("#btnSave").attr('disabled', 'disabled');
            //}
        },
        error: function (errormessage) {
        }
    });
}



function SaveFinal() {

    var HospitalVistId = $('#TokenNo').val();
    var Amt = $('#SettelmentAmt').val();
    var Dis = $('#Dis').val();
    var Id = $('#txtId').val();

    $.ajax({
        url: "/CommonBilling/SaveFinalSettelment",
        data: { HospitalVistId: HospitalVistId, Amt: Amt, Dis: Dis, Id: Id },
        type: "POST",
        dataType: "json",
        success: function (data) {
            alert(data);
        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });

}
function Applay() {

    var sett = parseFloat($('#SettelmentAmt').val());
    if ($('#Dis').val() == "") {
        $('#Amt').val(sett);
        return;
    }
    var dis = parseFloat($('#Dis').val());
    var amt = sett * dis / 100;
    $('#Amt').val(sett - amt);
}
function btnSearch() {
    var id = $('#txtId').val();
    var searchText = $('#txtSearch').val();
    $.ajax({
        url: "/CommonBilling/GetSearchDetails",
        data: { id: id, searchText: searchText },
        type: "POST",
        dataType: "json",
        success: function (item) {

            if (item != "") {
                $('#tblBiils').html('');
                for (var i = 0; i < item.length; i++) {
                    var htm = '';
                    htm += '<tr>'
                    htm += '<td style="padding:5px;">' + item[i].srNo + '</td>'
                    htm += '<td style="padding:5px;display:none;"><input type="text" id="Id_' + item[i].srNo + ' value="' + item[i].id + ' /></td>'
                    htm += '<td style="padding:5px;">' + item[i].name + '</td>'
                    htm += '<td style="padding:5px;">' + item[i].billNo + '</td>'
                    htm += '<td style="padding:5px;">' + item[i].billDate + '</td>'
                    htm += '<td style="padding:5px;"><input class="form-control" type="number" min="0" id="rec_' + item[i].srNo + ' class="form-control" onkeyup="updateAmount(' + item[i].srNo + ')" style="padding:5px;" /></td>'
                    htm += '<td style="padding:5px;"><input class="form-control" readonly type="text" id="TotalAmount_' + item[i].srNo + '" value="' + item[i].totalAmount + '" /></td>'
                    htm += '<td style="padding:5px;"><input class="form-control" readonly type="text" id="Discount_' + item[i].srNo + '" value="' + item[i].discountAmount + '" /></td>'
                    htm += '<td style="padding:5px;"><input class="form-control" readonly type="text" id="Due_' + item[i].srNo + '" value="' + item[i].dueAmount + '" /></htm +=td>'
                    htm += '<td style="padding:5px;display:none;"><input type="text" id="BillNO_' + item[i].srNo + '" value="' + item[i].billNo + '"></td>'
                    htm += '</tr>'
                    $('#tblBiils').append(htm);
                }
            }
        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });
}
function updateAmount(srno) {

    if ($('#rec_' + srno).val() == undefined || $('#rec_' + srno).val() == null || $('#rec_' + srno).val() == "") {
        $('#Due_' + srno).val($('#TotalAmount_' + srno).val());
        return;
    }
    var rec = $('#rec_' + srno).val() != null && $('#rec_' + srno).val() != undefined ? parseFloat($('#rec_' + srno).val()) : 0.00;
    var total = $('#TotalAmount_' + srno).val() != null && $('#TotalAmount_' + srno).val() != undefined ? parseFloat($('#TotalAmount_' + srno).val()) : 0.00;
    var due = parseFloat(total) - parseFloat(rec)
    $('#Due_' + srno).val(due.toFixed(2));

    CommonBill.SettlementSum();
}

function updateDiscount(srno) {

    var rec = $('#rec_' + srno).val() != null && $('#rec_' + srno).val() != undefined ? parseFloat($('#rec_' + srno).val()) : 0.00;
    var disc = $('#Discount_' + srno).val() != null && $('#Discount_' + srno).val() != undefined ? parseFloat($('#Discount_' + srno).val()) : 0.00;
    var total = $('#TotalAmount_' + srno).val() != null && $('#TotalAmount_' + srno).val() != undefined ? parseFloat($('#TotalAmount_' + srno).val()) : 0.00;

    if ($('#Discount_' + srno).val() == undefined || $('#Discount_' + srno).val() == null || $('#Discount_' + srno).val() == "") {
        $('#Due_' + srno).val((parseFloat(total) - parseFloat(rec)).toFixed(2));
        return;
    }

    var due = parseFloat(total) - (parseFloat(rec) + parseFloat(disc))
    $('#Due_' + srno).val(due.toFixed(2));

    CommonBill.SettlementSum();
}

function Save() {

    var rowcount = $('#RowCount').val();
    var IsEmpty = 0;
    for (var i = 1; i <= rowcount; i++) {
        if ($('#rec_' + i).val() != '') {
            IsEmpty = 1;
        }
    }
    if (IsEmpty == 0) {
        alert('At least one received amount entered');
        return;
    }

    var obj = {};
    var items = [];
    for (var i = 1; i <= rowcount; i++) {
        if ($('#rec_' + i).val() != '') {
            obj = {};
            obj.Id = $('#Id_' + i).val();
            obj.BillNo = $('#BillNO_' + i).val();
            obj.ReceivedAmount = $('#rec_' + i).val();
            items.push(obj);
        }
    }
    var model = {
        "CommonBillModel": items
    }
    $.ajax({
        url: "/CommonBilling/SaveData",
        data: model,
        type: "POST",
        dataType: "json",
        success: function (data) {
            alert(data);
            window.location.href = "CommonBilling/Index/";
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}






