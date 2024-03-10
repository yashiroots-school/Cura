function CalculateAge() {
    var birthDay = document.getElementById("DOB").value;
    var admissionDay = document.getElementById("AdmissionDate").value;


    var DOB = new Date(birthDay);
    var today = new Date(admissionDay);

    var a = moment(today);
    var b = moment(DOB);

    var years = a.diff(b, 'year');
    b.add(years, 'years');

    var month = a.diff(b, 'months');
    b.add(month, 'months');

    var day = a.diff(b, 'days');

    var output = '';

    if (years > 0) {
        output = + years + 'y ';
    }

    if (month > 0) {
        output = + month + 'm ';
    }

    if (day > 0) {
        output = + day + 'd ';
    }

    $('#textAgeValue').val(output);

}