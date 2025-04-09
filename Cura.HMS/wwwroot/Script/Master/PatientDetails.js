$(document).on("click", ".test1", function () {
    var $row = $(this).closest("tr");

    // Extract data from the row
    var data = {
        id: $row.find("td:nth-child(1)").text(),
        name: $row.find("td:nth-child(2)").text(),
        title: $row.find("td:nth-child(4)").text(),
        careOf: $row.find("td:nth-child(5)").text(),
        RegId: $row.find("td:nth-child(6)").text(),
        CardNo: $row.find("td:nth-child(7)").text(),
        address: $row.find("td:nth-child(8)").text(),
        contactNumber: $row.find("td:nth-child(9)").text(),
        sex: $row.find("td:nth-child(10)").text(),
        age: $row.find("td:nth-child(11)").text(),
        aadhaarNumber: $row.find("td:nth-child(12)").text(),
        patientType: $row.find("td:nth-child(13)").text(),
        patientCategory: $row.find("td:nth-child(14)").text(),
        company: $row.find("td:nth-child(15)").text(),
        insuranceProvider: $row.find("td:nth-child(16)").text(),
        policyNumber: $row.find("td:nth-child(17)").text(),
        advAmount: $row.find("td:nth-child(18)").text()
    };

    // Handle data in the opener window
    var openerDoc = window.opener ? window.opener.document : null;

    if (openerDoc) {
        // Update values in the opener document
        $("#txtAdvanceAmount").val(data.advAmount);
        $("#Company").val(data.company);
        $("#InsuranceProvider").val(data.insuranceProvider);
        $("#txtPolicyNumber").val(data.policyNumber);
        $("#ContNum").val(data.contactNumber);
        $("#Address").val(data.address);
        $("#CareOf").val(data.careOf);
        $("#AadhaarNum").val(data.aadhaarNumber);
        $("#ddlPatientCalegory").val(data.patientCategory);
        $("#txtPatientType").val(data.patientType);
        $("#staffId").val(data.id);
        $("#Sex").val(data.sex.toLowerCase());

        // Handle gender radio buttons
        $("input[name='gender'][value='" + data.sex.toLowerCase() + "']").prop("checked", true);

        $("#CardNo").val(data.CardNo);
        $("#age").val(data.age);

        // AJAX call to get last visit details
        $.ajax({
            url: "/HospitalVisit/GetLastVisit",
            data: { id: data.id, name: data.name, RegId: data.RegId },
            type: "POST",
            dataType: "json",
            success: function (response) {
                if (response) {
                    $("#txtPatientName").val(data.name);
                    $("#lastVisit").text(response.lastVisit);
                    $("#totalDue").text(response.totalDue);
                    $("#totalDays").text(response.totalDays + " Days");
                    $("#txtPreDue").val(response.totalDue);
                    $("#txtPatientRegistrationId").val(data.id);
                    $("#txtPatientCardNo").val(data.CardNo);
                    $("#Title").val(data.title);
                    $("#txtDepartment").text(response.department);
                    $("#txtstatus").text(response.lastReturnAmt > 0 ? "False" : "True");

                    if (window.opener.location.href.includes("RegisterationBilling/Index")) {
                        window.opener.CalculateTotalPayable();
                        window.opener.updateBillingDropdown(response.lastVisit, response.doctorId, response.departmentId);
                    }
                    if (window.opener.location.href.includes("HospitalVisit/Index")) {
                        window.opener.GettblPatientVisits(data.CardNo);
                    }
                }
            },
            error: function (xhr, status, error) {
                console.error("AJAX error:", error);
                alert("Failed to retrieve last visit details.");
            }
        });

        window.close();
    } else {
        console.warn("Opener window not found.");
    }
});
