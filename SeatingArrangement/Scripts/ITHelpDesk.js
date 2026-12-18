$.ajaxSetup({
    statusCode: {
        509: function () {
            window.location.reload();
        }
    }
});
$(document).ajaxStart(function () {
    $(".loader").show();
});
$(document).ajaxStop(function () {
    $(".loader").hide();
});
// forceNumeric() plug-in implementation
jQuery.fn.forceNumeric = function () {
    return this.each(function () {
        $(this).keydown(function (e) {
            var key = e.which || e.keyCode;

            if (!e.shiftKey && !e.altKey && !e.ctrlKey &&
                // numbers
                key >= 48 && key <= 57 ||
                // Numeric keypad
                key >= 96 && key <= 105 ||
                // Backspace and Tab and Enter
                key == 8 || key == 9 || key == 13 ||
                // Home and End
                key == 35 || key == 36 ||
                // left and right arrows
                key == 37 || key == 39 ||
                // Del and Ins
                key == 46 || key == 45)
                return true;

            return false;
        });
    });
}

////-------------Accept Only Interger and Float Values
function isNumber(evt, element) {
    var charCode = (evt.which) ? evt.which : event.keyCode;
    if ((charCode != 45 || $(element).val().indexOf('-') != -1) &&      // “-” CHECK MINUS, AND ONLY ONE.
        (charCode != 46 || $(element).val().indexOf('.') != -1) &&      // “.” CHECK DOT, AND ONLY ONE.
        (charCode < 48 || charCode > 57))
        return false;
    if ($(element).val().indexOf(".") > -1 && ($(element).val().split('.')[1].length > 1)) {
        return false;
    }
    return true;
}

function IsNuberThreeDigit(evt, element) {
    var charCode = (evt.which) ? evt.which : event.keyCode;
    if ((charCode != 45 || $(element).val().indexOf('-') != -1) &&      // “-” CHECK MINUS, AND ONLY ONE.
        (charCode != 46 || $(element).val().indexOf('.') != -1) &&      // “.” CHECK DOT, AND ONLY ONE.
        (charCode < 48 || charCode > 57))
        return false;
    if ($(element).val().indexOf(".") > -1 && ($(element).val().split('.')[1].length > 2)) {
        return false;
    }
    return true;
}

function IsNumberTwoDigit(evt, element) {
    var charCode = (evt.which) ? evt.which : event.keyCode;
    if ((charCode != 45 || $(element).val().indexOf('-') != -1) &&      // “-” CHECK MINUS, AND ONLY ONE.
        (charCode != 46 || $(element).val().indexOf('.') != -1) &&      // “.” CHECK DOT, AND ONLY ONE.
        (charCode < 48 || charCode > 57))
        return false;
    if ($(element).val().indexOf(".") > -1 && ($(element).val().split('.')[1].length > 1)) {
        return false;
    }
    return true;
}

function IsAlphaNumberic(evt, element) {
    var k = event.keyCode,
			$return = ((k > 64 && k < 91) || (k > 96 && k < 123) || k == 8 || (k >= 47 && k <= 57));
    if (!$return) {
        return false;
    }
    return true;
}

function IsAlphaNumbericWithForwardSlash(evt, element) {
    var k = e.keyCode,
			$return = ((k > 96 && k < 123) || (k >= 48 && k <= 57));
    if (!$return) { return false; }
}

function formatDate(date) {
    var monthNames = [
      "Jan", "Feb", "Mar",
      "Apr", "May", "Jun", "Jul",
      "Aug", "Sep", "Oct",
      "Nov", "Dec"
    ];

    var day = date.getDate();
    var monthIndex = date.getMonth();
    var year = date.getFullYear();

    return day + '-' + monthNames[monthIndex] + '-' + year;
}