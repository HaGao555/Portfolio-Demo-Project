//-------------------------------------------------------- โหลด -------------------------------------------------------------

$(document).ready(function () {

    $('#HmyLoader').hide();
    Load_User();

});

//--- load user ---

function Load_User() {



}

//--- Page ---

function go_Page(Page) {

    if (Page == 'Dashboard') {
        $('#HmyLoader').show();
        window.location.href = go_Dashboard;
    } else if (Page == 'Training_Form') {
        $('#HmyLoader').show();
        window.location.href = go_Training_Form;
    } else if (Page == 'Create_New_Training') {
        $('#HmyLoader').show();
        window.location.href = go_Create_New_Training;
    } else if (Page == 'Login') {
        $('#HmyLoader').show();
        window.location.href = go_Login;
    } else if (Page == 'T1') {
        $('#HmyLoader').show();
        window.location.href = go_T1;
    } else if (Page == 'T2') {
        $('#HmyLoader').show();
        window.location.href = go_T2;
    }

}