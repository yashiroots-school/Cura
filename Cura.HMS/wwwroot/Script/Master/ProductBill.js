
var cnt = 0;
var r = 0;
function addEchoBillItems() {
    var id = $('#ddlEchoDataId').val();
    $.ajax({
        url: urlbillecho,
        data: { id: id },
        type: "POST",
        dataType: "json",
        async: false,
        success: function (result) {
            if (result != null) {
                r++;
                var htm = "";
                htm += '<tr id=Row_' + r + '>';
                htm += '<td style="display:none;"><input type="textbox" readonly  id="removeid" value="' + r + '"/></td >';
                htm += '<td style="width:50px;text-align:center;">' + r + '</td >';
                htm += '<td style="width:200px;text-align:center;">' + result[0].name + '</td >';
                htm += '<td style="width:200px;text-align:center;">' + result[0].value + '</td >';
                htm += '<td style="width:200px;text-align:center;"> ' + result[0].value + '</td >';
                htm += '<td style="width:200px;text-align:center;"> <span id="del" class="delete-icon" style=""><a href="#"><img src="/Cura/img/delete.png" onclick="DeleteechRecords(' + r + ');" alt="Delete" style="height:15px;width:15px" /></a></span></td >';
                htm += '<td  style="display:none"> <input type="textbox" readonly  id="Name_' + r + '"  value=' + result[0].name + '  /></td >';
                htm += '<td  style="display:none"> <input type="textbox" readonly  id="Value_' + r + '"  value=' + result[0].value + '  /></td >';
                htm += '<td  style="display:none"> <input type="textbox" readonly id="TotalValue_' + r + '" value=' + result[0].value + ' /></td >';
                htm += '<td  style="display:none"> <input type="textbox" readonly id="Id_' + r + '" value=' + result[0].id + ' /></td >';
                htm += '</tr>';

                $('#tblEchoBill').append(htm);

                var totalAmount = (parseFloat($('#txtTAmount').val()) + parseFloat(result[0].value));
                $('#txtTAmount').val(totalAmount);

                var grndTotal = (totalAmount + parseFloat($('#txtDiscountAmount').val()) + parseFloat($('#txtAdvanceAmount1').val()));
                $('#txtGrandTotal').val(grndTotal);
            }

        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });
}

function DeleteechRecords(id) {
    var value = $('#Value_' + id).val();
    $('#Row_' + id).closest("tr").remove();

    if (value == undefined || value == "" || value == null) {
        value = 0;
    }
    var totalAmount = parseFloat($('#txtTAmount').val()) - parseFloat(value);
    $('#txtTAmount').val(totalAmount);

    var grndTotal = parseFloat($('#txtGrandTotal').val()) - parseFloat(value);
    $('#txtGrandTotal').val(grndTotal);

    //var htm = "";
    //var j = 0;
    //for (var i = 1; i < cnt; i++) {
    //    if (id != i) {
    //        htm += '<td style="width:50px;text-align:center;">' + i + '</td >';
    //        htm += '<td style="width:200px;text-align:center;">' + result[0].name + '</td >';
    //        htm += '<td style="width:200px;text-align:center;">' + result[0].value + '</td >';
    //        htm += '<td style="width:200px;text-align:center;"> ' + result[0].value + '</td >';
    //        htm += '<td style="width:200px;text-align:center;"> <span id="del" class="delete-icon" style=""><a href="#"><img src="/Cura/img/delete.png" onclick="DeleteechRecords(' + cnt + ');" alt="Delete" style="height:15px;width:15px" /></a></span></td >';
    //        htm += '</tr>';
    //        j = i;
    //    }
    //}
    //$('#tblEchoBill').append(htm);
    //cnt = j;
}

function CreateNewEchoBill() {

    window.location.href = url_CreateNew;
}
function DeleteRecords(id) {
    $.ajax({
        url: url_GetProductDetails,
        data: { id: id },
        //type: "POST",
        dataType: "json",
        async: false,
        success: function (result) {
            alert(result);
            window.location.reload();
        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });
}

function ClickEchoDataName() {
    $('#EchoDataName').attr("readonly", false);
}
function SaveProductList() {
    if ($('#EchoDataName').val() == "") {
        alert("Please enter the ListName");
        return;
    }
    $.ajax({
        url: "/ProductPosition/SaveProductList",
        data: {
            EchoDataId: $('#EchoDataId').val(),
            EchoDataName: $('#EchoDataName').val()
        },
        type: "POST",
        DataType: "json",
        success: function (result) {
            $('#EchoDataName').val("").attr("readonly", true);
            alert(result);
            window.location.reload();
            //$("#EchoDataId1").html("");
            //for (var i = 0; i < result.length; i++) {
            //    $("#EchoDataId1").append("<option value=" + result[i].echoDataId + ">" + result[i].echoDataName + "</option>");
            //}
        },
        error: function (errormessage) {

        }
    });
}

function SaveProductListItem() {
    if ($('#EchoDataId1').val() == "") {
        alert("Please enter the ListName");
        return;
    }

    $.ajax({
        url: "/ProductPosition/SaveProductListItem",
        //data: { EchoListId: $('#EchoDataId1').val(), EchoDataId: $('#EchoListId').val(), EchoListName: $('#EchoListName').val() },
        data: { ProductDataId: $('#EchoDataId1').val(), ProductListId: $('#EchoListId').val(), ProductListName: $('#ProductListName').val() },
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
    $('#EchoDataId1,#EchoListId,#EchoListName').val('');
    $('#ItemSaveBtnId').text("Save");
    //window.Location = "../DataListItem/DataListItem";
    window.location.reload();

}
function UpdateProductBillData() {
    debugger
    var listname = $("#datlstitem").val();
    var dataname = $("#dataname").val()
    var id = $('#EchoListId_').val();
    $.ajax({
        url: url_UpdateProductDetails,
        data: { EchoListId: id, EchoListName: listname, EchoDataName: dataname },
        type: "POST",
        dataType: "json",
        success: function (data) {
            alert(data);
            window.location.reload();
        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });
}
function UpdateEcoData(id) {

    $('#exampleModal').modal('show');
    var a = $('#ProductDataName_' + id).val();
    var b = $('#ProductListName_' + id).val();
    $('#EchoListId_').val(id);
    $('#datlstitem').val(a);
    $('#dataname').val(b);
}
function GetEchoListName(EchoListId) {
    $.ajax({
        url: "/EchoDataList/GetEchoListName",
        data: { EchoListId: EchoListId },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != "") {
                $('#EchoDataId1').val(data.EchoDataId);
                $('#EchoListId').val(data.EchoListId);
                $('#EchoListName').val(data.EchoListName);
                $('#ItemSaveBtnId').text("Update");
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}
function UpdateProductData(id) {

    $('#exampleModal').modal('show');
    var a = $('#ProductDataName_' + id).val();
    var b = $('#ProductListName_' + id).val();
    $('#EchoListId_').val(id);
    $('#datlstitem').val(a);
    $('#dataname').val(b);
}
function Showdata() {
    $('#exampleModal').modal('show');
    $.ajax({
        url: urlGetdata,
        data: { pageno: "1" },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != "") {

                var htm = "";
                $('#tbodyBilecho').html("");
                for (var i = 0; i < data.length; i++) {
                    cnt++;
                    if (cnt == 10000) {
                        return;
                    }
                    htm = '<tr id="Rid" data-dismiss="modal" onclick="SeletedRow(' + data[i].patientRegistrationId + ')">';
                    htm += '<td>' + cnt + '</td>';
                    htm += '<td>' + data[i].name + '</td>';
                    htm += '<td>' + data[i].surname + '</td>';
                    htm += '<td>' + data[i].title + '</td>';
                    htm += '<td>' + data[i].careOf + '</td>';
                    htm += '<td>' + data[i].cardNo + '</td>';
                    htm += '<td>' + data[i].address + '</td>';
                    htm += '<td>' + data[i].contactNumber + '</td>';
                    htm += '<td>' + data[i].sex + '</td>';
                    htm += '<td>' + data[i].age + '</td>';
                    htm += '</tr > ';
                    $('#tbodyBilecho').append(htm);
                }
            }
        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });
    $("#lblLoading").hide();
}
function AddAdvancePayment() {
    if ($('#chkAdvancePayment').is(":checked") == true) {
        $('#txtAdvanceAmount1').val($('#txtAdvanceAmount').val());
        var grnd = parseFloat($('#txtGrandTotal').val()) + parseFloat($('#txtAdvanceAmount').val());
        $('#txtGrandTotal').val(grnd);
        $('#txtReceivedAmount,#txtTotalDue').val('0');
    }
    else
        $('#txtAdvanceAmount1').val('0');

}

function SaveBilling() {
    let patientRegistrationId = $('#txtPatientRegistrationId').val();
    if (typeof patientRegistrationId == undefined || patientRegistrationId == '' || patientRegistrationId == '0') {
        alert("Please select a patient!");
    }
    else {
        var inPatient = $('#txtPatientType').val();
        var dept = $('#ddlDeptId').val();
        if (dept == 0) {
            alert("Please select department!!");
            return;
        }
        if (inPatient == 0) {
            alert("Please select patient type!");
            return;
        }
        var obj = {};
        var EchoBillItems = [];
        for (var i = 1; i <= r; i++) {
            obj = {};
            if ($('#Id_' + i).val() != undefined) {
                obj.EchoDataId = $('#Id_' + i).val();
                obj.Amount = $('#Value_' + i).val();
                EchoBillItems.push(obj);
            }
        }

        AdvanceSummary = {
            "AdvanceAmount": $('#txtAdvanceAmount1').val(),
            "PharmacyAmount": $('#txtGrandTotal').val(),
        }
        var model = {
            "PatientRegistrationId": patientRegistrationId,
            "PatientName": $('#txtPatientName').val(),
            "CardNo": $('#CardNo').val(),
            "Age": $('#txtAge').val(),
            "Sex": $('#txtSex').val(),
            "Address": $('#txtAddress').val(),
            "Company": $('#txtCompany').val(),
            "Insurance": $('#txtInsuranceProvider').val(),
            "PolicyNumber": $('#txtPolicyNumber').val(),
            //"BillNo": $('#txtBillNo').val(),
            "TotalAmount": $('#txtTAmount').val(),
            "DiscountAmount": $('#txtDiscountAmount').val(),
            "GrandTotal": $('#txtGrandTotal').val(),
            "ReceivedAmount": $('#txtReceivedAmount').val(),
            "DueAmount": $('#txtTotalDue').val(),
            "EchoBillItems": EchoBillItems,
            "AdvanceSummary": AdvanceSummary,
            "PharmacySaleId": $('#PharmacySaleId').val(),
            "InPatient": $('#txtPatientType').val() == 1 ? true : false,
            "DepartmentId": dept
        }

        $.ajax({
            url: "/EchoBillData/SaveData",
            data: model,
            type: "POST",
            dataType: "json",
            success: function (data) {
                alert(data);
                window.location.href = url_ManageEcho;
            },
            error: function (errormessage) {
                //alert(errormessage.responseText);
            }
        });
    }
}

function GetEditEchhoBill(id) {
    $("#exampleModal").modal("show");
    $.ajax({
        url: url_EditEchoBill,
        data: { id: id },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != null) {
                if (data.patientRegistration != null || data.patientRegistration != undefined) {
                    $("#EchoPatientName").val(data.patientRegistration.name);
                    $("#EchoCardNo").val(data.patientRegistration.cardNo);
                    $("#EchotxtAge").val(data.patientRegistration.age);
                    $("#EchotxtSex").val(data.patientRegistration.sex);
                    $("#EchotxtAddress").val(data.patientRegistration.address);
                    $("#EchotxtInsuranceProvider").val(data.patientRegistration.institution);
                    $("#EchotxtPolicyNumber").val(data.patientRegistration.policyNumber);
                    $("#EchotxtCompany").val(data.patientRegistration.company);

                    $("#EchotxtPatientType").val(data.patientRegistration.inPatient);
                    //$("#EchotxtDischargedOn")val(data.patientRegistration[0].cardNo);
                }
                if (data.department != null || data.department != undefined) {
                    $("#EchoddlDeptId").val(data.department.deptName);
                    $("#EchotxtDoctor").val(data.department.doctorName);
                }
                if (data.AdvanceSummary != null || data.AdvanceSummary != undefined) {
                    $("#EchotxtAdvanceAmount").val(data.AdvanceSummary.advanceAmount);
                    $("#EchochkAdvancePayment").val(data.patientRegistration.inPatient);
                    var chk = document.getElementsByName("EchochkAdvancePayment");
                    if (parse.parseFloat(data.AdvanceSummary[0].advanceAmount) != 0) {
                        chk.checked = true;
                    }
                }
                if (data.echoBill != null || data.echoBill != undefined) {
                    //$("#_txtTotalDue").val(data.echoBill.dueAmount);
                    $("#_txtTAmount").val(data.echoBill.totalAmount);
                    $("#_txtDiscountAmount").val(data.echoBill.discountAmount);
                    $("#_txtAdvanceAmount1").val(data.advanceSummary.advanceAmount);
                    //$("#_txtReceivedAmount").val(data.echoBill.receivedAmount);
                    $("#_txtGrandTotal").val(data.echoBill.grandTotalAmount)
                }
                if (data.echoBIllItem != null || data.echoBIllItem != undefined) {
                    r = 0;
                    $('#tblEchoBill1').html("");
                    for (var i = 0; i < data.echoBIllItem.length; i++) {
                        var EchoBillItemId = data.echoBIllItem[i].echoBillItemId;
                        var EchoBillId = data.echoBIllItem[i].echoBillId
                        var EchoDataId = data.echoBIllItem[i].echoDataId;
                        var Amount = data.echoBIllItem[i].amount;

                        r++;
                        var htm = "";
                        htm += '<tr id="Billing_ItemRow_' + r + '">';
                        htm += '<td style="display:none;"><input type="number" readonly id="EchoBillItemId_' + r + '"  value=' + EchoBillItemId + ' /></td>';
                        htm += '<td style="display:none;"><input type="number" readonly id="EchoBillId_"  value=' + EchoBillId + ' /></td>';
                        htm += '<td style="padding-left:5px;"><input class="form-control" readonly type="text" readonly id="EchoBillItemId_' + r + '"  value=' + r + ' /></td>';
                        htm += '<td style="padding-left:5px;"><select id="ddlEcho_' + r + '" class="form-control" onclick="UpdateFeids(' + r + ');" ></select></td>';
                        htm += '<td style="padding-left:5px;"><input class="form-control" type="text" readonly id="Values_' + r + '"  value=' + Amount + ' /></td>';
                        htm += '<td style="padding-left:5px;"><input class="form-control" type="text" readonly id="TotalAmount_' + r + '"  value=' + Amount + ' /></td>';
                        htm += '</tr>';
                        $('#tblEchoBill1').append(htm);

                        $.each(data.ddlCEcho, function (key, value) {
                            $("#ddlEcho_" + r).append($("<option></option>").val(value.echoDataId).html(value.echoDataName));
                        });

                        $("#ddlEcho_" + r + " option[value='" + EchoDataId + "']").prop("selected", true);

                    }

                }
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}
function UpdateFeids(r) {
    var EchoDataIt = $("#ddlEcho_" + r).val()
    var EchoBillId = $("#EchoBillId_").val();
    $.ajax({
        url: url_getvaluesformName,
        data: { id: EchoDataIt, Billid: EchoBillId },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != null) {
                var temp = data.split(',');
                //var ItemCount = temp[0];
                //var Value = temp[1];

                $("#Values_" + r).val(temp[1]);
                $("#TotalAmount_" + r).val(temp[1]);

                var total = 0;
                var dis = 0;
                var addAmount = 0;
                var receive = 0;
                var grndTotal = 0;

                for (var i = 1; i <= temp[0]; i++) {
                    total = total + parseFloat($("#Values_" + i).val())
                }

                $("#_txtTAmount").val(total);
                //$("#_txtDiscountAmount").val(data.echoBill.discountAmount);
                //$("#_txtAdvanceAmount1").val(data.advanceSummary.advanceAmount);
                //$("#_txtReceivedAmount").val(data.echoBill.receivedAmount);
                var a = total + parseFloat($("#_txtDiscountAmount").val()) + parseFloat($("#_txtAdvanceAmount1").val());
                $("#_txtGrandTotal").val(a);
            } else {

            }
        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });
}
function DueAmountCalculation() {
    var advAmt = parseFloat($('#txtAdvanceAmount1').val());
    var recAmt = parseFloat($('#txtReceivedAmount').val());

    if (advAmt >= recAmt) {
        alert("Advance amount available!");
        $('#txtReceivedAmount').val('0');
        return;
    }
    $('#txtTotalDue').val(parseFloat($('#txtGrandTotal').val()) - recAmt);
}

function SaveEditEchoBilling() {
    let ReceivedAmount = $('#_txtReceivedAmount').val();
    if (typeof ReceivedAmount == undefined || ReceivedAmount == '' || ReceivedAmount == '0') {
        alert("Please enter the received amount!");
    }
    else {
        var count = 0;
        var EchoDataIt = $("#ddlEcho_" + r).val()
        var EchoBillId = $("#EchoBillId_").val();
        $.ajax({
            url: url_getvaluesformName,
            data: { id: EchoDataIt, Billid: EchoBillId },
            type: "POST",
            dataType: "json",
            success: function (data) {
                if (data != null) {
                    count = parseFloat(data);
                }
            },
        });

        var obj = {};
        var EchoBillItems = [];
        for (var i = 1; i <= r; i++) {
            obj = {};
            obj.EchoBillItemId = $('#EchoBillItemId_' + i).val();
            obj.EchoBillId = $('#EchoBillId_').val();
            obj.EchoDataId = $('#ddlEcho_' + i).val();
            obj.Amount = $('#Values_' + i).val();
            EchoBillItems.push(obj);
        }

        AdvanceSummary = {
            //"AdvanceAmount": $('#txtAdvanceAmount1').val(),
            "PharmacyAmount": $('#_txtGrandTotal').val(),
        }
        var model = {
            "EchoBillId": $('#EchoBillId_').val(),
            "DueAmount": $('#_txtTotalDue').val(),
            "TotalAmount": $('#_txtTAmount').val(),
            "DiscountAmount": $('#_txtDiscountAmount').val(),
            "GrandTotal": $('#_txtGrandTotal').val(),
            "ReceivedAmount": $('#_txtReceivedAmount').val(),
            "EchoBillItems": EchoBillItems,
            "AdvanceSummary": AdvanceSummary,
        }

        $.ajax({
            url: "/EchoBillData/EditEchoBilling",
            data: model,
            type: "POST",
            dataType: "json",
            success: function (data) {
                alert(data);
                ClearFailds();
            },
            error: function (errormessage) {
                //alert(errormessage.responseText);
            }
        });
    }
}
function RedirectToIndex() {
    window.location.href = url_ManageEchoBill;
}
function ClearFailds() {
    $('#_txtTotalDue').val('');
    $('#_txtTAmount').val('');
    $('#_txtDiscountAmount').val('');
    $('#_txtGrandTotal').val('');
    $('#_txtReceivedAmount').val('');
}
function DueAmountCalculation_() {
    if ($('#_txtReceivedAmount').val() != "") {
        $('#_txtTotalDue').val(parseFloat($('#_txtGrandTotal').val()) - parseFloat($('#_txtReceivedAmount').val()));
    }
}
//function DueAmountCalculation() {
//    if ($("#txtReceivedAmount").val() != '') {
//        $("#txtTotalDue").val(parseFloat($("#txtGrandTotal").val()) - parseFloat($("#txtReceivedAmount").val()));
//    }
//}
function SeletedRow(id) {

    $.ajax({
        url: urlGetdata,
        data: { id: id },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != "") {
                $('#txtPatientName').val(data[0].name);
                $('#CardNo').val(data[0].cardNo);
                $('#txtAge').val(data[0].age);
                $('#txtSex').val(data[0].sex);
                $('#txtAddress').val(data[0].address);
                $('#txtInsuranceProvider').val("");
                $('#txtPolicyNumber').text(data[0].policyNumber);

                $('#txtCompany').val(data[0].companyName);
                $('#txtAdvanceAmount').val(data[0].advanceAmountBalance);
                let today = new Date().toLocaleDateString();
                $('#txtDischargedOn').val(today);
                $('#txtPatientRegistrationId').val(data[0].patientRegistrationId);
            }
        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });
    $('#exampleModal').model('toggle');
}
function page(id) {
    $("#lblLoading").show()
    $(".pagination").find("li.active").removeClass("active");
    $("#" + id).addClass("active");
    $.ajax({
        url: urlGetdata,
        data: { pageno: id },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != "") {
                var htm = "";
                $('#tbodyBilecho').html("");
                for (var i = 0; i < data.length; i++) {
                    htm = '<tr id="Rid" data-dismiss="modal" onclick="SeletedRow(' + data[i].patientRegistrationId + ')">';
                    htm += '<td>' + data[i].patientRegistrationId + '</td>';
                    htm += '<td>' + data[i].name + '</td>';
                    htm += '<td>' + data[i].surname + '</td>';
                    htm += '<td>' + data[i].title + '</td>';
                    htm += '<td>' + data[i].careOf + '</td>';
                    htm += '<td>' + data[i].cardNo + '</td>';
                    htm += '<td>' + data[i].address + '</td>';
                    htm += '<td>' + data[i].contactNumber + '</td>';
                    htm += '<td>' + data[i].sex + '</td>';
                    htm += '<td>' + data[i].age + '</td>';
                    htm += '</tr > ';
                    $('#tbodyBilecho').append(htm);
                }
            }
        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });
    $("#lblLoading").hide()
}
function getdoctorName() {
    var deptid = $('#ddlDeptId').val();
    $.ajax({
        url: url_GetDoctorNameByDept,
        data: { "deptid": deptid },
        type: "GET",
        async: false,
        success: function (data) {
            $('#txtDoctor').val(data);
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}
function Searchbyword() {
    var re = $("#txtSearch").val();
    $.ajax({
        url: urlGetdata,
        data: { name: re },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != "") {
                var htm = "";
                $('#tbodyBilecho').html("");
                for (var i = 0; i < data.length; i++) {
                    htm = '<tr id="Rid" data-dismiss="modal" onclick="SeletedRow(' + data[i].patientRegistrationId + ')">';
                    htm += '<td>' + data[i].patientRegistrationId + '</td>';
                    htm += '<td>' + data[i].name + '</td>';
                    htm += '<td>' + data[i].surname + '</td>';
                    htm += '<td>' + data[i].title + '</td>';
                    htm += '<td>' + data[i].careOf + '</td>';
                    htm += '<td>' + data[i].cardNo + '</td>';
                    htm += '<td>' + data[i].address + '</td>';
                    htm += '<td>' + data[i].contactNumber + '</td>';
                    htm += '<td>' + data[i].sex + '</td>';
                    htm += '<td>' + data[i].age + '</td>';
                    htm += '</tr > ';
                    $('#tbodyBilecho').append(htm);
                }
            }
        },
        error: function (errormessage) {
            alert(errormessage);
        }
    });
    $("#lblLoading").hide()
}
