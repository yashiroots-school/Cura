var countDischarge = 0; // Initialize global counter

function addDischargeRow(medicineName = "", timing = "", noOfDays = "", dose = "", route = "") {
    debugger
    countDischarge++;
    route = (route == null || route == "null") ? "" : route;
    var row = `
    <tr id="dischargeRow${countDischarge}">
        <td>${countDischarge}</td> <!-- Serial Number -->
        <td>${medicineName}</td>
         <td>${dose}</td>
         <td>${timing}</td>
          <td>${route}</td>
        <td>${noOfDays}</td>
        <td><i class="fa fa-pencil editRow"></i></td>
        <td><i class="fa fa-trash deleteRow" style="cursor: pointer; color: red;"></i></td>
    </tr>`;

    $("#MedicineTable tbody").append(row); // Append row to table
}


// Event delegation for removing discharge row
$(document).on("click", ".remove-discharge", function () {
    var rowId = $(this).data("id");
    $("#dischargeRow" + rowId).remove();
});



// Add new discharge row when clicking the button
$("#AddDischarge").click(function () {
    addDischargeRow()
    
});

// Remove a specific discharge row
$(document).on("click", ".remove-discharge", function () {
    var rowId = $(this).data("id");
    $("#MedicineTable" + rowId).remove();
});


//$("#AddDischarge").click(function () {
//    countDischarge++;
//    var myvar = '<div class="discharge-row" id="dischargeRow' + countDischarge + '">' +
//        '<div class="row">' + '<div class="col-md-4">' + '<div class="form-group">' + '<label>Medicine</label>' + '<div class="registrartinnotext">' +
//        '                                <input type="text" id="Medicine' + countDischarge + '" class="institutiontextbox form-control">' +
//        '                            </div>' +
//        '                        </div>' +
//        '                    </div>' +
//        '                    <div class="col-md-4">' +
//        '                        <div class="form-group">' +
//        '                            <label>Timing</label>' +
//        '                            <input type="text" id="Timing' + countDischarge + '" class="form-control">' +
//        '                        </div>' +
//        '                    </div>' +
//        '                    <div class="col-md-4">' +
//        '                        <div class="form-group">' +
//        '                            <label>No.of.Days</label>' +
//        '                            <input type="text" id="NoOfDays' + countDischarge + '" class="form-control">' +
//        '                        </div>' +
//        '                    </div>' +
//        '                </div>' +
//        '                <div class="row">' +
//        '                    <div class="col-md-4">' +
//        '                        <div class="form-group">' +
//        '                            <label>Dose</label>' +
//        '                            <div class="registrartinnotext">' +
//        '                                <input type="text" id="Dose' + countDischarge + '" class="institutiontextbox form-control">' +
//        '                            </div>' +
//        '                        </div>' +
//        '                    </div>' +
//        '                    <div class="col-md-4">' +
//        '                        <div class="form-group">' +
//        '                            <label>Route</label>' +
//        '                            <input type="text" id="Route' + countDischarge + '" class="form-control">' +
//        '                        </div>' +
//        '                    </div>' +
//        '                    <div class="col-md-4">' +
//        '                        <div class="form-group">' +
//        '                           <button class="btn btn-new" id="AddBtn' + countDischarge + '"  type="button" > Save</button > ' +
//        '                        </div>' +
//        '                    </div>' +
//        '' +
//        '                </div>';
//    $("#DischargeMedicine").append(myvar);

//});
//$("#RemoveDischarge").click(function () {
//    debugger
//    if (countDischarge > 0) {
//        $("#dischargeRow" + countDischarge
//        ).remove(); // Remove the latest added row
//        countDischarge--; // Decrement counter
//    }
//});

//$(document).ready(function () {
//    $('#PatientId').on('keypress', function (e) {
//        if (e.which === 13) { // 13 is the Enter key code
//            e.preventDefault();

//            var patientId = $(this).val(); 

//            if (patientId.trim() !== '') {
//                $.ajax({
//                    url: 'YourAPIorBackendURL', // API या Controller URL दें
//                    type: 'POST',
//                    data: { PatientId: patientId },
//                    success: function (response) {
//                        if (response.success) {
//                            $('#VisitId').val(response.visitid); 
//                        } else {
//                            alert('Some Error Occured!');
//                        }
//                    },
//                    error: function () {
//                        alert('Some Error Occured!');
//                    }
//                });
//            } else {
//                alert('Please Enter Patient Id !');
//            }
//        }
//    });
//});

function SaveData() {
    var DischargeDetails = new Array();
    var DischargeDetail = {};
    var DischargeId = $("#DischargeId").val();
    if (DischargeId == '')
        DischargeDetail.DischargeId = 0;
    else
        DischargeDetail.DischargeId = DischargeId;
    console.log($("#DischargeId").val())
    DischargeDetail.cardNo = $("#CardNo").val();
    DischargeDetail.PatientId = $("#PatientId").val();
    DischargeDetail.VisitNo = $("#VisitNo").val();
    DischargeDetail.AgeAndSex = $("#AgeAndSex").val();
    DischargeDetail.PatientName = $("#txtPatientName").val();
    DischargeDetail.AttenderName = $("#AttenderName").val();
    DischargeDetail.Address = $("#Address").val();
    DischargeDetail.ClinicalType = $("#ClinicalType").val();
    DischargeDetail.DischargeDate = $("#DischargeDate1").val();
    DischargeDetail.DischargeTime = $("#DischargeTime1").val();
    DischargeDetail.PhysicalFindings = $("#PhysicalFinding").val();
    DischargeDetail.PreparedBy = $("#PreparedBy").val();
    DischargeDetail.DischargeDate1 = $("#DischargeDate2").val();
    DischargeDetail.DischargeTime2 = $("#DischargeTime2").val();
    DischargeDetail.Treatement = $("#Treatement").val();
    DischargeDetail.FollowedUp = $("#FollowUp").val();
    DischargeDetail.Discussion = $("#Discussion").val();
    DischargeDetail.CaseHistory = $("#CaseHistory").val();
    DischargeDetail.Died = $("#Diet").val();
    DischargeDetail.Diagnosis = $("#Diagnosis").val();
    DischargeDetail.VerifiedBy = $("#VerifiedBy").val();
    DischargeDetail.Restriction = $("#Restriction").val();
    DischargeDetail.otherMedicine = $("#otherMedicine").val();
    DischargeDetails.push(DischargeDetail);

    var AdviceOnDischarges = new Array();
    //for (var i = 1; i <= countDischarge; i++) {
    //    var AdviceOnDischarge = {};
    //    AdviceOnDischarge.MedicineName = $('#Medicine' + i).val();
    //    AdviceOnDischarge.Timing = $('#Timing' + i).val();
    //    AdviceOnDischarge.NoOfDays = $('#NoOfDays' + i).val();
    //    AdviceOnDischarge.Does = $('#Dose' + i).val();
    //    AdviceOnDischarge.Route = $('#Route' + i).val();
    //    AdviceOnDischarges.push(AdviceOnDischarge);
    //}
    $("#MedicineTable tbody tr").each(function () {
        var AdviceOnDischarge = {};
        AdviceOnDischarge.MedicineName = $(this).find("td:eq(1)").text().trim();
        AdviceOnDischarge.Does = $(this).find("td:eq(2)").text().trim();
        AdviceOnDischarge.Timing = $(this).find("td:eq(3)").text().trim();
        AdviceOnDischarge.Route = $(this).find("td:eq(4)").text().trim();
        AdviceOnDischarge.NoOfDays = $(this).find("td:eq(5)").text().trim();

        AdviceOnDischarges.push(AdviceOnDischarge);
    });
    console.log(AdviceOnDischarges);
    console.log(DischargeDetail);
    var cardNo = $("#CardNo").val();
    $.post("/DischargeSummary/AddDischargeSummary?dischargeDetails=" + JSON.stringify(DischargeDetail) + "&AdviceMedicine=" + JSON.stringify(AdviceOnDischarges) + "&CardNo=" + cardNo, function (result) {
        console.log("Server response:", result); // Log the response

        // Optional: Do something with the response data
        if (result.success) {
            alert(result.message); console.log(result.id )
            window.location.href = '/DischargeSummary/DischargeSummary?id=' + result.id;
        } else {
            alert("Failed to save: " + result.message);
        }
       
    });
    
}



