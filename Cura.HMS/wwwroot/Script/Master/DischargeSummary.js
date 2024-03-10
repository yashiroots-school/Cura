$("#AddDischarge").click(function () {
    countDischarge++;
    var myvar = '<div class="row">' + '<div class="col-md-4">' + '<div class="form-group">' + '<label>Medicine</label>' + '<div class="registrartinnotext">' +
        '                                <input type="text" id="Medicine' + countDischarge + '" class="institutiontextbox form-control">' +
        '                            </div>' +
        '                        </div>' +
        '                    </div>' +
        '                    <div class="col-md-4">' +
        '                        <div class="form-group">' +
        '                            <label>Timing</label>' +
        '                            <input type="text" id="Timing' + countDischarge + '" class="form-control">' +
        '                        </div>' +
        '                    </div>' +
        '                    <div class="col-md-4">' +
        '                        <div class="form-group">' +
        '                            <label>No.of.Days</label>' +
        '                            <input type="text" id="NoOfDays' + countDischarge + '" class="form-control">' +
        '                        </div>' +
        '                    </div>' +
        '                </div>' +
        '                <div class="row">' +
        '                    <div class="col-md-4">' +
        '                        <div class="form-group">' +
        '                            <label>Dose</label>' +
        '                            <div class="registrartinnotext">' +
        '                                <input type="text" id="Dose' + countDischarge + '" class="institutiontextbox form-control">' +
        '                            </div>' +
        '                        </div>' +
        '                    </div>' +
        '                    <div class="col-md-4">' +
        '                        <div class="form-group">' +
        '                            <label>Route</label>' +
        '                            <input type="text" id="Route' + countDischarge + '" class="form-control">' +
        '                        </div>' +
        '                    </div>' +
        '' +
        '                </div>';
    $("#DischargeMedicine").append(myvar);

});
$("#RemoveDischarge").click(function () {

});
function SaveData() {
    var DischargeDetails = new Array();
    var DischargeDetail = {};
    DischargeDetail.PatientId = $("#PatientId").val();
    DischargeDetail.VisitNo = $("#VisitNo").val();
    DischargeDetail.AgeAndSex = $("#AgeAndSex").val();
    DischargeDetail.PatientName = $("#txtPatientName").val();
    DischargeDetail.AttenderName = $("#AttenderName").val();
    DischargeDetail.Address = $("#Address").val();
    DischargeDetail.ClinicalType = $("#ClinicalType").val();
    DischargeDetail.DischargeDate = $("#DischargeDate1").val();
    DischargeDetail.DischargeTime1 = $("#DischargeTime1").val();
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
    for (var i = 1; i <= countDischarge; i++) {
        var AdviceOnDischarge = {};
        AdviceOnDischarge.MedicineName = $('#Medicine' + i).val();
        AdviceOnDischarge.Timing = $('#Timing' + i).val();
        AdviceOnDischarge.NoOfDays = $('#NoOfDays' + i).val();
        AdviceOnDischarge.Does = $('#Dose' + i).val();
        AdviceOnDischarge.Route = $('#Route' + i).val();
        AdviceOnDischarges.push(AdviceOnDischarge);
    }
    var cardNo = $("#CardNo").val();
    $.post("/DischargeSummary/AddDischargeSummary?dischargeDetails=" + JSON.stringify(DischargeDetail) + "&AdviceMedicine=" + JSON.stringify(AdviceOnDischarges) + "&CardNo=" + cardNo, function (result) {
        window.location.reload();
        alert("Data Saved Successfully");
    });
    
}