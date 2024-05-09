
$(document).ready(function () {
    $("#tblDayChargeConfig").DataTable({
        autoWidth: true,
        paging: true,
        retrieve: true,
        searching: { regex: true }
    });

    $('.hideControl').each(function () {
        $(this).next(".select2-container").hide();
    });

    $('#dayChargeConfigForm').submit(function () {
        HideErrorMsgs();
        let chargeTypeVal = $('#ChargeName').val();
        let chargeType = [];
        $('.typeOfChargeCls').each(function () {
            chargeType.push($(this)[0].innerText);
        })

        if (chargeTypeVal == "" || chargeTypeVal.trim() == "") {
            $('#errorChargeName').show();
            event.preventDefault();
        }
        else if ($.inArray(chargeTypeVal, chargeType) > -1) {
            $('#errorChargeNameExists').show();
            event.preventDefault();
        }

      // let ratePercentage = $('#RatePercentage').val();
        //if (ratePercentage == '' || ratePercentage == '0') {
        //    $('#errorRate').show();
        //    event.preventDefault();
        //}

        let fromTime = $('#FromTime').val();
        if (ValidateDropdownSelection(fromTime, $('#errorFromTime')) == false)
            event.preventDefault();

        let toTime = $('#ToTime').val();
        if (ValidateDropdownSelection(toTime, $('#errorToTime')) == false)
            event.preventDefault();
    });

    $('#FromTime').on('change', function () {
        let fromTime = $(this).val();
        if (ValidateDropdownSelection(fromTime, $('#errorFromTime')) == false)
            return false;

        //if (fromTime == '' || fromTime == 'Select') {
        //    $('#errorFromTime').show();
        //    return false;
        //}
        //else {
        //    $('#errorFromTime').hide();
        //}

        let hourComponent = parseInt(fromTime);
        let toTimeHTML = '';
        let beginsWith30 = false;

        if (fromTime.split(':')[1] == "00")
            beginsWith30 = false;
        else
            beginsWith30 = true;

        let formattedString = '';

        for (let i = hourComponent; i < hourComponent + 24; i++) {
            if (beginsWith30) {
                if (i + 1 > 23) {
                    formattedString = (i + 1 - 24).toLocaleString('en-US', { minimumIntegerDigits: 2, useGrouping: false });
                    toTimeHTML += "<option value='" + formattedString + ":00'>" + formattedString + ":00 (Next Day)" + "</option>";
                    //toTimeHTML += "<option value='" + formattedString + ":30'>" + formattedString + ":30 (Next Day)" + "</option>";
                }
                else {
                    formattedString = (i + 1).toLocaleString('en-US', { minimumIntegerDigits: 2, useGrouping: false });
                    toTimeHTML += "<option value='" + formattedString + ":00'>" + formattedString + ":00" + "</option>";
                    //toTimeHTML += "<option value='" + formattedString + ":30'>" + formattedString + ":30" + "</option>";
                }
            }
            else {
                if (i > 23) {
                    formattedString = (i - 24).toLocaleString('en-US', { minimumIntegerDigits: 2, useGrouping: false });
                    //toTimeHTML += "<option value='" + formattedString + ":30'>" + formattedString + ":30 (Next Day)" + "</option>";

                    formattedString = (i + 1 - 24).toLocaleString('en-US', { minimumIntegerDigits: 2, useGrouping: false });
                    toTimeHTML += "<option value='" + formattedString + ":00'>" + formattedString + ":00 (Next Day)" + "</option>";
                }
                else {
                    formattedString = (i).toLocaleString('en-US', { minimumIntegerDigits: 2, useGrouping: false });
                    //toTimeHTML += "<option value='" + formattedString + ":30'>" + formattedString + ":30" + "</option>";

                    if (i + 1 > 23) {
                        formattedString = (i + 1 - 24).toLocaleString('en-US', { minimumIntegerDigits: 2, useGrouping: false });
                        toTimeHTML += "<option value='" + formattedString + ":00'>" + formattedString + ":00 (Next Day)" + "</option>";
                    }
                    else {
                        formattedString = (i + 1).toLocaleString('en-US', { minimumIntegerDigits: 2, useGrouping: false });
                        toTimeHTML += "<option value='" + formattedString + ":00'>" + formattedString + ":00" + "</option>";
                    }
                }
            }   
        }

        $('#ToTime').html(toTimeHTML);
        $('#ToTime').select2();
        $('#ToTime').trigger('change');
    });

    $('#ToTime').on('change', function () {
        let fromTime = $('#FromTime').val();
        let toTime = $(this).val();

        if (ValidateDropdownSelection(toTime, $('#errorToTime')) == false)
            return false;

        //if (toTime == '' || toTime == 'Select') {
        //    $('#errorToTime').show();
        //    return false;
        //}
        //else {
        //    $('#errorToTime').hide();
        //}

        let nextDay = $(this).text().indexOf('Next') > -1;

        let fromTimeHourComponent = parseInt(fromTime);
        let toTimeHourComponent = parseInt(toTime);

        let fromTimeMinuteComponent = parseInt(fromTime.split(':')[1]);
        let toTimeMinuteComponent = parseInt(toTime.split(':')[1]);

        let noOfHours = '';
        let hours = toTimeHourComponent - fromTimeHourComponent;
        if ((hours == 0 && nextDay == true) || hours < 0)
            hours = hours + 24;

        if (fromTimeMinuteComponent > toTimeMinuteComponent) {
            //noOfHours = (hours - 1).toLocaleString('en-US', { minimumIntegerDigits: 2, useGrouping: false }) + ":30";
        }
        else if (toTimeMinuteComponent > fromTimeMinuteComponent) {
            //noOfHours = (hours).toLocaleString('en-US', { minimumIntegerDigits: 2, useGrouping: false }) + ":30";
        }
        else {
            noOfHours = (hours).toLocaleString('en-US', { minimumIntegerDigits: 2, useGrouping: false }) + ":00";
        }

        $('#Hours').val(noOfHours);
    })

    $('.fromTime').on('change', function () {
        let fromTime = $(this).val();
        let fromErrorTimeControl = $(this).parent('td').find('.fromErrorMsg');
        if (ValidateDropdownSelection(fromTime, fromErrorTimeControl) == false)
            return false;

        let hourComponent = parseInt(fromTime);
        let toTimeHTML = '';
        let beginsWith30 = false;

        if (fromTime.split(':')[1] == "00")
            beginsWith30 = false;
        else
            beginsWith30 = true;

        let formattedString = '';

        for (let i = hourComponent; i < hourComponent + 24; i++) {
            if (beginsWith30) {
                if (i + 1 > 23) {
                    formattedString = (i + 1 - 24).toLocaleString('en-US', { minimumIntegerDigits: 2, useGrouping: false });
                    toTimeHTML += "<option value='" + formattedString + ":00'>" + formattedString + ":00 (Next Day)" + "</option>";
                    //toTimeHTML += "<option value='" + formattedString + ":30'>" + formattedString + ":30 (Next Day)" + "</option>";
                }
                else {
                    formattedString = (i + 1).toLocaleString('en-US', { minimumIntegerDigits: 2, useGrouping: false });
                    toTimeHTML += "<option value='" + formattedString + ":00'>" + formattedString + ":00" + "</option>";
                    //toTimeHTML += "<option value='" + formattedString + ":30'>" + formattedString + ":30" + "</option>";
                }
            }
            else {
                if (i > 23) {
                    formattedString = (i - 24).toLocaleString('en-US', { minimumIntegerDigits: 2, useGrouping: false });
                    //toTimeHTML += "<option value='" + formattedString + ":30'>" + formattedString + ":30 (Next Day)" + "</option>";

                    formattedString = (i + 1 - 24).toLocaleString('en-US', { minimumIntegerDigits: 2, useGrouping: false });
                    toTimeHTML += "<option value='" + formattedString + ":00'>" + formattedString + ":00 (Next Day)" + "</option>";
                }
                else {
                    formattedString = (i).toLocaleString('en-US', { minimumIntegerDigits: 2, useGrouping: false });
                    //toTimeHTML += "<option value='" + formattedString + ":30'>" + formattedString + ":30" + "</option>";

                    if (i + 1 > 23) {
                        formattedString = (i + 1 - 24).toLocaleString('en-US', { minimumIntegerDigits: 2, useGrouping: false });
                        toTimeHTML += "<option value='" + formattedString + ":00'>" + formattedString + ":00 (Next Day)" + "</option>";
                    }
                    else {
                        formattedString = (i + 1).toLocaleString('en-US', { minimumIntegerDigits: 2, useGrouping: false });
                        toTimeHTML += "<option value='" + formattedString + ":00'>" + formattedString + ":00" + "</option>";
                    }
                }
            }
        }

        let toTimeControl = $(this).parent('td').next('td').find('.toTime');
        toTimeControl.html(toTimeHTML);
        toTimeControl.select2();
        toTimeControl.next(".select2-container").css("width", "100%");
        toTimeControl.trigger('change');
    });

    $('.toTime').on('change', function () {
        let toErrorTimeControl = $(this).parent('td').find('.toErrorMsg');

        let fromTime = $(this).parent('td').prev().find('.fromTime').val();
        let toTime = $(this).val();

        if (ValidateDropdownSelection(toTime, toErrorTimeControl) == false)
            return false;

        let nextDay = false;
        nextDay = ($(this).select2('data') != null && $(this).select2('data')[0] != null && $(this).select2('data')[0].text.indexOf('Next') > -1);

        let fromTimeHourComponent = parseInt(fromTime);
        let toTimeHourComponent = parseInt(toTime);

        let fromTimeMinuteComponent = parseInt(fromTime.split(':')[1]);
        let toTimeMinuteComponent = parseInt(toTime.split(':')[1]);

        let noOfHours = '';
        let hours = toTimeHourComponent - fromTimeHourComponent;
        if ((hours == 0 && nextDay == true) || hours < 0)
            hours = hours + 24;

        if (fromTimeMinuteComponent > toTimeMinuteComponent) {
            noOfHours = (hours - 1).toLocaleString('en-US', { minimumIntegerDigits: 2, useGrouping: false }) + ":30";
        }
        else if (toTimeMinuteComponent > fromTimeMinuteComponent) {
            noOfHours = (hours).toLocaleString('en-US', { minimumIntegerDigits: 2, useGrouping: false }) + ":30";
        }
        else {
            noOfHours = (hours).toLocaleString('en-US', { minimumIntegerDigits: 2, useGrouping: false }) + ":00";
        }

        $(this).parent('td').next('td').find('.lblHours').text(noOfHours);
    })
});

function HideErrorMsgs() {
    $('#errorChargeName').hide();
    $('#errorChargeNameExists').hide();
    $('#errorRate').hide();
    $('#errorFromTime').hide();
    $('#errorToTime').hide();
}

function ValidateDropdownSelection(selectedVal, element) {
    if (selectedVal == '' || selectedVal == 'Select') {
        element.show();
        return false;
    }
    else {
        element.hide();
        return true;
    }
}

function EditDayChargeConfig(id) {
    $('#txtRate_' + id).show();

    $('#ddlFromTime_' + id).next(".select2-container").show().css("width", "100%");
    $('#ddlToTime_' + id).next(".select2-container").show().css("width", "100%");

    $('#updateDayChargeConfig_' + id).show();
    $('#cancelDayChargeConfig_' + id).show();

    $('#lblRate_' + id).hide();
    $('#lblFromTime_' + id).hide();
    $('#lblToTime_' + id).hide();
    $('#editDayChargeConfig_' + id).hide();
    $('#deleteDayChargeConfig_' + id).hide();
}

function CancelEditDayChargeConfig(id) {
    $('#txtRate_' + id).hide();

    $('#ddlFromTime_' + id).next(".select2-container").hide();
    $('#ddlToTime_' + id).next(".select2-container").hide();

    $('#updateDayChargeConfig_' + id).hide();
    $('#cancelDayChargeConfig_' + id).hide();

    $('#lblRate_' + id).show();
    $('#lblFromTime_' + id).show();
    $('#lblToTime_' + id).show();
    $('#editDayChargeConfig_' + id).show();
    $('#deleteDayChargeConfig_' + id).show();
    $('.fromErrorMsg').hide();
    $('.toErrorMsg').hide();
}

function UpdateDayChargeConfig(id) {
    let rate = $('#txtRate_' + id).val();
    let fromTime = $('#ddlFromTime_' + id).val();
    let toTime = $('#ddlToTime_' + id).val();
    let hours = $('#lblHours_' + id).text();

    if (rate <= 0 || rate > 100) {
        $('#errorRate_' + id).show();
        return false;
    }
    else {
        $('#errorRate_' + id).hide();
    }

    if (fromTime == '' || fromTime == 'Select') {
        $('#errorFromTime_' + id).show();
        return false;
    }
    else {
        $('#errorFromTime_' + id).hide();
    }

    if (toTime == '' || toTime == 'Select') {
        $('#errorToTime_' + id).show();
        return false;
    }
    else {
        $('#errorToTime_' + id).hide();
    }

    $.ajax({
        url: '/HospitalBed/UpdateDayCharge',
        data: {
            ID: id, rate: rate, fromTime: fromTime, toTime: toTime, hours: hours
        },
        type: "POST",
        dataType: "json",
        success: function (result) {
            if (result != null && result != '') {
                alert("Unable to update data as an error occurred. The error is: " + result);
            }
            else {
                alert("Data updated successfully");
                CancelEditDayChargeConfig(id);
                $('#lblRate_' + id).text(rate);
                $('#lblFromTime_' + id).text(fromTime);
                $('#lblToTime_' + id).text(toTime);
                $('#lblHours_' + id).text(hours);
            }
        },
        error: function (errormessage) {
            alert("Unable to update data as an error occurred. The error is: " + errormessage);
        }
    });
}

function DeleteDayChargeConfig(id) {
    if (window.confirm("Are you sure you want to delete this record?")) {
        $.ajax({
            url: '/HospitalBed/DeleteDayCharge',
            data: {
                id: id
            },
            type: "POST",
            dataType: "json",
            success: function (result) {
                if (result != null && result != 'true' && result != true) {
                    alert("Unable to delete data as an error occurred");
                }
                else {
                    $('#row_' + id).remove();
                    alert("Data deleted successfully");
                }
            },
            error: function (errormessage) {
                alert("Unable to delete data as an error occurred. The error is: " + errormessage);
            }
        });
    }
}