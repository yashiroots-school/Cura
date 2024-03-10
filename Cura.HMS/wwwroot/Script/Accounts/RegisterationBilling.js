var availableAttributes = [
    "account_address",
    "account_address_city",
    "account_address_country",
    "account_address_state",
    "account_address_street1",
    "account_address_street2",
    "account_address_zip",
    "account_email",
    "account_login",
    "account_name",
    "account_number",
    "account_telephone"
];

var consultancyCnt = 0;

$("#ConsultancyType_1").on("change", function () {
    var id = $("#ConsultancyType_1 option:selected").val();
    if (id > 0) {
        GetPersionById(id);
    } else {
        //$("#sirName").val("");
        $("#memberId").val("");
    }
});
AddConsultancy();
function AddConsultancy() {
    //

    consultancyCnt++;
    var htm = "";
    htm += '<div id="RemoveDiv_' + consultancyCnt + '">';
    htm += '<div class="row">';
    htm += '<div class="col-md-1">';
    htm += '<div class="sexbox">';
    htm += '<input type="checkbox" id="CheckBox_' + consultancyCnt + '" onclick="SelectCheckBox(' + consultancyCnt + ');" class="form-control chkConsultancy" name="defaultExampleRadios" style=" margin-left: 17px;">';

    htm += '</div>';
    htm += '</div>';
    htm += '<div class="col-md-5">';
    htm += '<div class="form-group">';
    //<input type="text" id="ConsultancyType_0" class="form-control2 ui-autocomplete-input" autocomplete="off">
    htm += '<select id="ConsultancyType_' + consultancyCnt + '" name="ConsultancyType_' + consultancyCnt + '" onchange="loadConsultancyCharges(' + consultancyCnt + ')" class="form-control select2">';
    htm += '<option value=' + 0 + '>--Select ConsultancyType--</option>';
    $.each(consultancyType, function (index, elem) {
        htm += '<option value=' + elem.consultancyDataId + '>' + elem.consultancyDataName + '</option>';
    });
    htm += '</select>'
    // htm += '<input type="text" id="ConsultancyType_' + consultancyCnt + '">';
    htm += '</div>';
    htm += '</div>';
    htm += '<div class="col-md-3">';
    htm += '<div class="form-group">';
    htm += '<input type="text" id="ConsultancyType1_' + consultancyCnt + '" name="ConsultancyType1_' + consultancyCnt + '" class="form-control">';
    htm += '</div>';
    htm += '</div>';
    htm += '</div>';
    htm += '</div>';
    //SetConsultancy(consultancyCnt);
    $('#ConsultancyDiv').append(htm);
    // $(htm).appendTo('#ConsultancyDiv');
    // SetConsultancy(consultancyCnt);
    $('select').select2();
}
var SelectedCheckBox = [];
function SelectCheckBox(i) {
    if ($('#CheckBox_' + i).is(":checked") == true)
        SelectedCheckBox.push(i);
    else {
        SelectedCheckBox = jQuery.grep(SelectedCheckBox, function (value) {
            return value != i;
        });
    }
    //  alert($('#CheckBox_' + i).is(":checked"));
}
function loadConsultancyCharges(id) {
    var chargeId = $("#ConsultancyType_" + id + " option:selected").val();

    $.ajax({
        url: "/Billing/GetConsultancyCharge",
        data: { id: chargeId },
        type: "POST",
        dataType: "json",
        success: function (data) {
            if (data != null) {
                $("#ConsultancyType1_" + id).val(data);
                var totalBill = 0;
                for (var i = 1; i <= id; i++) {
                    totalBill += parseInt($("#ConsultancyType1_" + i).val());
                }
                $("#txtTotalBill").val(totalBill);
                $("#txtRecievedAmt").val(totalBill);

                TotalBill = totalBill;
                CalculateTotalPayable();
            }
        },
        error: function (errormessage) {
            //alert(errormessage.responseText);
        }
    });
}

function RemoveConsultancy() {
    for (var i = 0; i < SelectedCheckBox.length; i++) {
        $('#RemoveDiv_' + SelectedCheckBox[i]).remove();
    }

}

//SetConsultancy(0);

//function SetConsultancy(cnt) {

//    //$('input[id="ConsultancyType_' + cnt + '"').autocomplete({
//    //    source: availableAttributes
//    //});
//    //return;
//    //  $(document).ready(function () {
//    // $('#ConsultancyType_' + cnt).autocomplete({
//    //$("input[id=" + x + "]")
//    $('input[id="ConsultancyType_' + cnt + '"').autocomplete({
//        // $('#ConsultancyType_' + cnt).autocomplete({
//        source: function (request, response) {
//            // 
//            $.ajax({
//                url: '/Billing/AutoComplete1',
//                data: "{ 'prefix': '" + request.term + "'}",
//                // data: { prefix: request.term },
//                // data: { prefix: request.term, Province: $('#GenProvinceInst').val() },
//                dataType: "json",
//                type: "POST",
//                contentType: "application/json; charset=utf-8",
//                success: function (data) {
//                    response($.map(data, function (item) {

//                        return item;
//                    }))
//                },
//                error: function (response) {
//                    alert(response.responseText);
//                },
//                failure: function (response) {
//                    alert(response.responseText);
//                }
//            });
//        },
//        select: function (e, ui) {
//            //$('.MemberName_' + currentRowCnt).val(ui.item.label);
//            //$('.ProvinceId_' + currentRowCnt).val(ui.item.val);
//        },
//        minLength: 1
//    });
//    // });
//}

function saveBilling() {
    var departmentId = $("#Department option:selected").val();
    var doctorId = $("#sltDoctor option:selected").val();
    var totalBill = $("#txtTotalBill").val();
    var recievedAmount = $("#txtRecievedAmt").val();
    var returnAmount = $("#returnAmount").val();
    var hospitalVisitId = $("#hospitalVisitId").val();

    var consultancyBillData = {};
    consultancyBillData.billDate = $("#Datecurrent").val();
    consultancyBillData.patientRegistrationId = $("#patientRegistrationId").val();
    consultancyBillData.hospitalVisitId = (hospitalVisitId != "") ? hospitalVisitId : "0";
    consultancyBillData.consultancyBillDataId = $("#ConsultancyType_1 option:selected").val();
    consultancyBillData.totalAmount = totalBill;
    consultancyBillData.receivedAmount = (recievedAmount != "") ? recievedAmount : "0";
    consultancyBillData.returnAmount = (returnAmount != "") ? returnAmount : "0";    
    
    var data = JSON.stringify(consultancyBillData);

    if (($("#returnAmountDiv").is(":hidden")) || (!$("#returnAmountDiv").is(":hidden") && returnAmount > 0)) {
        $.ajax({
            contentType: 'application/json; charset=utf-8',
            url: '/RegisterationBilling/AddConsultancyBill',
            type: 'GET',
            dataType: "json",
            data: { consultancyBillData: data, doctorId: doctorId, departmentId: departmentId },
            success: function (response) {
                alert(response);
                if (response.includes("Saved")) {
                    $('#btnSave').css('display', 'none');
                    if ($('#returnAmountDiv').css('display') == "none") {
                        $('#btnTokenPrint').css('display', 'inline-block');
                    }
                }
                else {
                    location.reload();
                }

            }
        });
    }
    else {
        alert("Please fill Return Amount")
    }
}

//$(document).ready(function () {
//    var max_fields = 10; //maximum input boxes allowed
//    var wrapper = $(".input_fields_wrap"); //Fields wrapper
//    var add_button = $(".add_field_button"); //Add button ID

//    var x = 1; //initlal text box count
//    var availableAttributes = [
//        "account_address",
//        "account_address_city",
//        "account_address_country",
//        "account_address_state",
//        "account_address_street1",
//        "account_address_street2",
//        "account_address_zip",
//        "account_email",
//        "account_login",
//        "account_name",
//        "account_number",
//        "account_telephone"
//    ];



//    $(add_button).click(function (e) { //on add input button click
//        e.preventDefault();
//        if (x < max_fields) { //max input box allowed
//            x++; //text box increment
//            $(wrapper).append('<div><input type="text" name="mytext[]"/><a href="#" class="remove_field">Remove</a></div>');

//            $(wrapper).find('input[type=text]:last').autocomplete({
//                source: availableAttributes
//            });
//            //add input box
//        }
//    });

//    $(wrapper).on("click", ".remove_field", function (e) { //user click on remove text
//        e.preventDefault(); $(this).parent('div').remove(); x--;
//    })

//    $("input[name^='mytext']").autocomplete({
//        source: availableAttributes
//    });

//});

//// autocomplete enablement

//$(".test1").click(function () {
//    alert(id)

//    $("#tblPatientReg").find(".nr").each(function (i, nrElt) {
//        var id = nrElt.text();
//        // $("#resultas").append("<p>" + id + "</p>"); // Testing: append the contents of the td to a div
//    });
//});


//$(".test1").click(function (e) {
    $(document).on("click", ".test1", function (e) {
       
        $("#tblPatientReg").find(".nr");
    var textName = $("#txtName");
    textName.val(e.target.innerHTML);
    $("#modelName").modal('hide');
    //var $row = $(this).closest("tr");    // Find the row
    //var $tds = $row.find("td");
    //var data = $tds[4];
    ////var data1 = $tds[3].val();
    //var rtr = $tds[3];
    var $row = $(this).closest("tr"),        // Finds the closest row <tr> 
        pationRegistrationId1 = $row.find("td:nth-child(4)").text();
    pationRegistrationId = pationRegistrationId1;
    var tyty = $row.find(".nr").text();
});
//$("#tblPatientReg tr").each(function () {
//    var currentRow = $(this);

//    var col1_value = currentRow.find("td:eq(0)").text();
//    var col2_value = currentRow.find("td:eq(1)").text();
//    var col3_value = currentRow.find("td:eq(2)").text();

//    var obj = {};
//    obj.col1 = col1_value;
//    obj.col2 = col2_value;
//    obj.col3 = col3_value;

//    arrData.push(obj);
//    
//});

$("#tblPatientReg").on("click", "tr.rows td", function (e) {
    alert(e.target.innerHTML);
});
$("#txtDiscount").keyup(function () {
    var discount = parseFloat($("#txtDiscount").val());
    if (isNaN(discount)) discount = 0;
    //var totalBill = parseFloat($("#txtTotalBill").val());
    var result = TotalBill - discount;
    $("#txtTotalBill").val(result);
    CalculateTotalPayable();
})
$("#txtRecievedAmt").keyup(function () {
    var totalAmount = parseFloat($("#txtTotalBill").val());
    var recievedAmount = parseFloat($("#txtRecievedAmt").val());
    var txtPreDue = parseFloat($("#txtPreDue").val());

    if (isNaN(totalAmount)) totalAmount = 0;
    if (isNaN(recievedAmount)) recievedAmount = 0;
    if (isNaN(txtPreDue)) txtPreDue = 0;


    var result = (totalAmount + txtPreDue) - recievedAmount;
    $("#txtTotalDue").val(result);
});

function returnAmount() {
    $("#returnAmountDiv").toggle();
    $("#divAmountReceived").toggle();
    $("#txtRecievedAmt").val(0);
    $("#returnAmount").val(0);
}

$("#returnAmount").keyup(function () {
    var returnAmount = parseFloat($("#returnAmount").val());
    if (isNaN(returnAmount)) returnAmount = 0;

    //var totalBill = parseFloat($("#txtTotalBill").val());
    //if (isNaN(totalBill)) totalBill = 0;

    if (TotalBill < returnAmount) {
        alert("Please check Return amount !");
        $("#returnAmount").val(0);
        $("#txtTotalBill").val(TotalBill);
        CalculateTotalPayable();
    }
    //else {
    //    var result = TotalBill - returnAmount;
    //    $("#txtTotalBill").val(result);txtTotalBill
    //}
})

//$('#txtTotalBill, #txtPreDue').on('input', function (e) {
//    CalculateTotalPayable();
//});

function CalculateTotalPayable(){
    var totalAmount = parseFloat($("#txtTotalBill").val());
    var txtPreDue = parseFloat($("#txtPreDue").val());

    if (isNaN(totalAmount)) totalAmount = 0;
    if (isNaN(txtPreDue)) txtPreDue = 0;

    var result = totalAmount + txtPreDue;
    $("#txtTotalPayable").val(result);
}

function btnTokenPrint() {
    if (window.location.href.includes("RegisterationBilling/Index")) {
        var patientId = $("#txtPatientRegistrationId").val();
        window.open("/HospitalVisit/PrintHospitalVisit/" + patientId, "_blank");
    }
    else {
        window.open("PrintHospitalVisit", "_blank");
    }
    window.location = "/DashboardReception/index";
}

$("#ConsultancyType1_1").keyup(function () {
    var consultancyAmt = parseFloat($("#ConsultancyType1_1").val());
    $("#txtTotalBill").val(consultancyAmt);
    $("#txtRecievedAmt").val(consultancyAmt);

});