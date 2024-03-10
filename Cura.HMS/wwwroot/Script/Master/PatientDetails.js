//$(".test1").click(function (e) {  
$(document).on("click", ".test1", function () {
    
    var $row = $(this).closest("tr");
    // Finds the closest row <tr>
    var id = $row.find("td:nth-child(1)").text();
    var name = $row.find("td:nth-child(2)").text();
    var title = $row.find("td:nth-child(4)").text();
    var careOf = $row.find("td:nth-child(5)").text();
    var RegId = $row.find("td:nth-child(6)").text();
    var CardNo = $row.find("td:nth-child(6)").text();
    var address = $row.find("td:nth-child(7)").text();
    var contactNumber = $row.find("td:nth-child(8)").text();
    var sex = $row.find("td:nth-child(9)").text();
    var age = $row.find("td:nth-child(10)").text();
    var aadhaarNumber = $row.find("td:nth-child(11)").text();
    var patientType = $row.find("td:nth-child(11)").text();
    var patientCategory = $row.find("td:nth-child(12)").text();

    var Company = $row.find("td:nth-child(13)").text();
    var InsuranceProvider = $row.find("td:nth-child(14)").text();
    var txtPolicyNumber = $row.find("td:nth-child(15)").text();
    var advAmouont = $row.find("td:nth-child(16)").text();

    var Adamount = window.opener.document.getElementById("txtAdvanceAmount");
    if (Adamount != null) {
        Adamount.value = advAmouont;
    }

    var contNum = window.opener.document.getElementById("Company");
    if (contNum != null) {
        contNum.value = Company;
    }

    var addressEle = window.opener.document.getElementById("InsuranceProvider");
    if (addressEle != null) {
        addressEle.value = InsuranceProvider;
    }

    var CareOfEle = window.opener.document.getElementById("txtPolicyNumber");
    if (CareOfEle != null) {
        CareOfEle.value = txtPolicyNumber;
    }
    
    var contNum = window.opener.document.getElementById("ContNum");
    if (contNum != null) {
        contNum.value = contactNumber;
    }

    var addressEle = window.opener.document.getElementById("Address");
    if (addressEle != null) {
        addressEle.value = address;
    }

    var CareOfEle = window.opener.document.getElementById("CareOf");
    if (CareOfEle != null) {
        CareOfEle.value = careOf;
    }

    var aadhaarNumberEle = window.opener.document.getElementById("AadhaarNum");
    if (aadhaarNumberEle != null) {
        aadhaarNumberEle.value = aadhaarNumber;
    }

    var ddlPatientCalegoryEle = window.opener.document.getElementById("ddlPatientCalegory");
    if (ddlPatientCalegoryEle != null) {
        ddlPatientCalegoryEle.value = patientCategory;
    }

    var patientTypeEle = window.opener.document.getElementById("txtPatientType");
    if (patientTypeEle != null) {
        patientTypeEle.value = patientType;
    }

    $("#tblPatientReg").find(".nr");
    var staffId = window.opener.document.getElementById("staffId");
    if (staffId != null) {
        staffId.value = id;

    }
    if (sex.toLowerCase() == "male") {
        var male = window.opener.document.getElementById("Male");
        if (male != null) {
            male.checked = true;

        }
    }
    var Sex = window.opener.document.getElementById("Sex");
    if (Sex != null) {
        Sex.value = sex.toLowerCase();
    }
    if (sex.toLowerCase() == "female") {
        var female = window.opener.document.getElementById("Female");
        if (female != null) {
            female.checked = true;
        }
    }
    var cardNoId = window.opener.document.getElementById("CardNo");
    if (cardNoId != null) {
        cardNoId.value = CardNo;

    }
    var ageId = window.opener.document.getElementById("age");
    if (ageId != null) {
        ageId.value = age;
    }

    $.ajax({
        url: "/HospitalVisit/GetLastVisit",
        data: { id: id, name: name, RegId: RegId },
        type: "POST",
        dataType: "json",
        async: false,
        success: function (data) {
            debugger;
            if (data != null) {
                if (window.opener != null && !window.opener.closed) {
                    var txtName = window.opener.document.getElementById("txtPatientName");
                    var lastVisit = window.opener.document.getElementById("lastVisit");
                    var totalDue = window.opener.document.getElementById("totalDue");
                    var totalDays = window.opener.document.getElementById("totalDays");


                    var txtPreDue = window.opener.document.getElementById("txtPreDue");
                    if (txtPreDue != null) {
                        txtPreDue.value = data.totalDue;
                    }

                    txtName.value = name;

                    var txtPatientRegistrationId = window.opener.document.getElementById("txtPatientRegistrationId");
                    if (txtPatientRegistrationId != null) {
                        txtPatientRegistrationId.value = id;
                        $(window.opener.document).find("#btnDummy").click();
                    }


                    var patientCardNo = window.opener.document.getElementById("txtPatientCardNo");
                    if (patientCardNo != null) {
                        patientCardNo.value = CardNo;
                    }

                    var titleTextBox = window.opener.document.getElementById("Title");
                    if (titleTextBox != null) {
                        titleTextBox.value = title;
                    }

                    var department = window.opener.document.getElementById("txtDepartment");
                    if (department != null) {
                        department.textContent = data.department;
                    }

                    var status = window.opener.document.getElementById("txtstatus");
                    if (status != null) {
                        if (data.lastReturnAmt > 0) {
                            status.textContent = "False";
                        }
                        else {
                            status.textContent = "True";
                        }
                    }


                    if (window.opener.location.href.includes("RegisterationBilling/Index")) {

                        window.opener.CalculateTotalPayable();
                        window.opener.updateBillingDropdown(data.lastVisit, data.doctorId, data.departmentId);

                    }

                    lastVisit.textContent = data.lastVisit;
                    totalDue.textContent = data.totalDue;
                    totalDays.textContent = data.totalDays + " Days";

                    if (window.opener.location.href.includes("HospitalVisit/Index")) {
                        window.opener.GettblPatientVisits(CardNo);
                    }

                }
            }
        },
        error: function (errormessage) {

        }
    });

    window.close();
});