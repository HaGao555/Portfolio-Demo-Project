
var value_flag;

//-------------------------------------------------------- โหลด -------------------------------------------------------------

$(window).on("pageshow", function () {

    if (localStorage.selectedLanguage == undefined) {
        localStorage.setItem("selectedLanguage", 'EN');
    }

    $('#HmyLoader').hide();
});

$(document).ready(function () {

    $('#HmyLoader').hide();
    load_Language_login()
    changeLanguage_text_login();

    if (localStorage.Employee_No_Login != undefined) {
        $('#exampleInputEmployeeNumber').val(localStorage.Employee_No_Login);
    } else {
        $('#exampleInputEmployeeNumber').val('');
    }
    if (localStorage.Password_Login != undefined) {
        $('#exampleInputPassword1').val(localStorage.Password_Login);
    } else {
        $('#exampleInputPassword1').val('');
    }


    //let Emp_No = getCookie('Employee_No');
    //let pass = getCookie('Password');

    //if (Emp_No != '' || pass != '') {
    //    if (Emp_No != '') {
    //        $('#exampleInputEmployeeNumber').val(Emp_No);
    //    }
    //    if (pass != '') {
    //        $('#exampleInputPassword1').val(pass);
    //    }
    //} else {
    //    if (localStorage.Employee_No_Login != undefined) {
    //        $('#exampleInputEmployeeNumber').val(localStorage.Employee_No_Login);
    //    }
    //    if (localStorage.Password_Login != undefined) {
    //        $('#exampleInputPassword1').val(localStorage.Password_Login);
    //    }
    //}


});



//------------- go page ---------------

function Go_Page_Login(pages) {

    $('#HmyLoader').show();

    if (pages == 'Register') {
        window.location.href = registerUrl;
    } else if (pages == 'Forgor_Password') {
        window.location.href = forgotUrl;
    }
}

//-------------------------------------------------------- Login -------------------------------------------------------------

$('#exampleInputEmployeeNumber').on('click', function () {
    $('#txt_emp_alert').hide();
    $('#txt_EP_alert').hide();
});
$('#exampleInputPassword1').on('click', function () {
    $('#txt_pass_alert').hide();
    $('#txt_EP_alert').hide();
}); 

$(function () {

    $("#exampleInputEmployeeNumber").keydown(function (e) {
        if (e.keyCode == 13) {
            e.preventDefault();
            $('#txt_Sign_In').click();
        }
    });

    $("#exampleInputPassword1").keydown(function (e) {
        if (e.keyCode == 13) {
            e.preventDefault();
            $('#txt_Sign_In').click();
        }
    });

    $('#txt_Sign_In').click(function () {

        $('#HmyLoader').show();  

        var rg_emp_no = $('#exampleInputEmployeeNumber').val().trim();
        var rg_password = $('#exampleInputPassword1').val().trim();
        var rg_create_by = $('#exampleInputEmployeeNumber').val().trim();

        var en_pass = rg_emp_no.trim() + rg_password.trim();
        var encode_sPassLogin = btoa(unescape(encodeURIComponent(en_pass.trim())));

        var data = {
            encode_sPassLogin: encode_sPassLogin,
            rg_emp_no: rg_emp_no,
            rg_password: rg_password,
            rg_create_by: rg_create_by
        };

        if (!rg_emp_no || !rg_password) {

            if (!rg_emp_no) {
                $('#txt_emp_alert').show();
            }
            if (!rg_password) {
                $('#txt_pass_alert').show();
            }

            $('#HmyLoader').hide();

        } else {

            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: apiUrl + CheckUser,
                /*url: '/cLogin/CheckUser',*/
                dataType: "json",
                data: "{ \"sUser\" : \"" + $('#exampleInputEmployeeNumber').val() + "\", \"sPass\" : \"" + $('#exampleInputPassword1').val() + "\"}",
                success: function (model) {

                    user_pass = model.CK_userss;
                    user_detail = model.CK_userDT;

                    if (user_pass.length != 0) {

                        if (user_pass[0].Password == encode_sPassLogin) {

                            if ($('#flexCheckChecked').prop('checked') == true) {
                                localStorage.setItem("Employee_No_Login", rg_emp_no);
                                localStorage.setItem("Password_Login", rg_password);
                            } else {
                                localStorage.removeItem("Employee_No_Login");
                                localStorage.removeItem("Password_Login");
                            }
                            
                            var user_pass_str = encodeURIComponent(JSON.stringify(user_pass));
                            var user_detail_str = encodeURIComponent(JSON.stringify(user_detail));


                            setCookie("User_Name", user_pass[0].User_Name, 5);

                            //setCookie("Password", localStorage.Password_Login,5);
                            //setCookie("Employee_No", localStorage.Employee_No_Login,5);
                            setCookie("Password", $('#exampleInputEmployeeNumber').val().trim(), 5);
                            setCookie("Employee_No", $('#exampleInputEmployeeNumber').val().trim(), 5);

                            setCookie("User_Name_Eng", user_pass[0].User_Name_Eng, 5);
                            setCookie("User_Name_Thai", user_pass[0].User_Name_Thai, 5);
                            setCookie("User_Name_Short", user_pass[0].User_Name_Short, 5);
                            setCookie("User_Position", user_pass[0].User_Position, 5);
                            setCookie("Department", user_pass[0].Department, 5);
                            setCookie("LastLogin_DateTime", user_pass[0].LastLogin_DateTime, 5);
                            setCookie("LastIPAddress", user_pass[0].LastIPAddress, 5);
                            setCookie("Create_Date", user_pass[0].Create_Date, 5);
                            setCookie("PwdChange_DateTime", user_pass[0].PwdChange_DateTime, 5);
                            setCookie("Pwd_Period", user_pass[0].Pwd_Period, 5);
                            setCookie("Lock_Status", user_pass[0].Lock_Status, 5);
                            setCookie("PwdMistake_Count", user_pass[0].PwdMistake_Count, 5);
                            setCookie("LastPwdMistake_DateTime", user_pass[0].LastPwdMistake_DateTime, 5);
                            setCookie("UnLock_Period", user_pass[0].UnLock_Period, 5);
                            setCookie("Email", user_pass[0].Email, 5);
                            setCookie("Priority", user_pass[0].Priority, 5);


                            window.location.href = go_T2;

                        } else {

                            if (localStorage.selectedLanguage == 'EN') {
                                $('#txt_EP_alert').text('Employee ID or password is incorrect. Please check again !').show();
                            } else if (localStorage.selectedLanguage == 'TH') {
                                $('#txt_EP_alert').text('รหัสพนักงานหรือรหัสผ่านไม่ถูกต้อง กรุณาตรวจสอบอีกครั้ง !').show();
                            } else if (localStorage.selectedLanguage == 'JP') {
                                $('#txt_EP_alert').text('社員IDまたはパスワードが間違っています。もう一度ご確認ください !').show();
                            }

                            $('#exampleInputEmployeeNumber').focus();
                            $('#HmyLoader').hide();
                        }
                    } else {

                        if (localStorage.selectedLanguage == 'EN') {
                            $('#txt_EP_alert').text('Employee ID or password is incorrect. Please check again !').show();
                        } else if (localStorage.selectedLanguage == 'TH') {
                            $('#txt_EP_alert').text('รหัสพนักงานหรือรหัสผ่านไม่ถูกต้อง กรุณาตรวจสอบอีกครั้ง !').show();
                        } else if (localStorage.selectedLanguage == 'JP') {
                            $('#txt_EP_alert').text('社員IDまたはパスワードが間違っています。もう一度ご確認ください !').show();
                        }

                        $('#exampleInputEmployeeNumber').focus();
                        $('#HmyLoader').hide();
                    }

                    //$('#HmyLoader').show();

                },
                error: function (xhr, status, error) {

                    swal({
                        title: "Error!",
                        text: "กรุณาตรวจสอบข้อมูลหรือติดต่อ SI!",
                        type: "error",
                        confirmButtonClass: "btn-danger",
                        confirmButtonText: "OK",
                        showCancelButton: false,
                        closeOnConfirm: false
                    });
                    $('#HmyLoader').hide();

                },
            });
        }
    });
});


//-------------------------------------------------------- เปลี่ยนภาษา -------------------------------------------------------------

function load_Language_login() {

    $('#HmyLoader').hide();
    var Current_Language = localStorage.selectedLanguage;

    if (Current_Language == 'EN' || Current_Language == '') {
        var flagSrc = $(".dropdown-item").find("span[value='EN']").closest(".dropdown-item").find("img").attr("src");
        $(".dropdown-menu .dropdown-item")
            .parents(".dropdown")
            .find(".btn")
            .html("<img style='margin-bottom: 5px;' src='" + flagSrc + "' width='20' alt='flag' class='me-1'> English ");
    } else if (Current_Language == 'TH') {
        var flagSrc = $(".dropdown-item").find("span[value='TH']").closest(".dropdown-item").find("img").attr("src");
        $(".dropdown-menu .dropdown-item")
            .parents(".dropdown")
            .find(".btn")
            .html("<img style='margin-bottom: 5px;' src='" + flagSrc + "' width='20' alt='flag' class='me-1'> Thai ");
    } else if (Current_Language == 'JP') {
        var flagSrc = $(".dropdown-item").find("span[value='JP']").closest(".dropdown-item").find("img").attr("src");
        $(".dropdown-menu .dropdown-item")
            .parents(".dropdown")
            .find(".btn")
            .html("<img style='margin-bottom: 5px;' src='" + flagSrc + "' width='20' alt='flag' class='me-1'> Japan ");
    }

}

function changeLanguage(element) {
    if (!$(element).hasClass("active")) {

        $(".dropdown-menu .dropdown-item").removeClass("active");
        $(element).addClass("active");

        var flagSrc = $(element).find("img").attr("src");
        var languageText = $(element).find("span").last().text();
        value_flag = $(element).find("span").attr("value");

        localStorage.setItem("selectedLanguage", value_flag);

        $(element)
            .parents(".dropdown")
            .find(".btn")
            .html("<img style='margin-bottom: 5px;' src='" + flagSrc + "' width='20' alt='flag' class='me-1'> " + languageText);
    }
}

if ($('#dropdownMenuButton1').length) {
    $(document).on("click", ".dropdown-menu .dropdown-item", function (e) {
        e.preventDefault();
        changeLanguage(this);
        changeLanguage_text_login();
    });
}

function changeLanguage_text_login() {

    if (localStorage.selectedLanguage == 'EN') {

        $('#sub_header').text('Welcome To Web Training');
        $('#txt_Emp_No').text('Emp No.');
        $('#txt_Password').text('Password');
        $('#txt_Sign_In').text('Sign In');
        $('#txt_Create_New_Acc').text('Create an account');
        $('#txt_Remember_Me').text('Remember me');
        $('#txt_Forgot_Pass').text('Forgot Password ?');
        $('#txt_New_M').text('New Member ?');

        $('#txt_pass_alert').text('Please enter your password !');
        $('#txt_emp_alert').text('Please enter your employee code !');
        $('#txt_EP_alert').text('Employee ID or password is incorrect. Please check again !');

    } else if (localStorage.selectedLanguage == 'TH') {

        $('#sub_header').text('ยินดีต้อนรับสู่การอบรมด้านสิ่งแวดล้อม');
        $('#txt_Emp_No').text('รหัสพนักงาน');
        $('#txt_Password').text('รหัสผ่าน');
        $('#txt_Sign_In').text('เข้าสู่ระบบ');
        $('#txt_Create_New_Acc').text('สร้างบัญชีใหม่');
        $('#txt_Remember_Me').text('จดจำฉัน');
        $('#txt_Forgot_Pass').text('ลืมรหัสผ่าน ?');
        $('#txt_New_M').text('สมาชิกใหม่ ?');

        $('#txt_emp_alert').text('กรุณาระบุ รหัสพนักงาน !');
        $('#txt_pass_alert').text('กรุณาระบุ รหัสผ่าน !');
        $('#txt_EP_alert').text('รหัสพนักงานหรือรหัสผ่านไม่ถูกต้อง กรุณาตรวจสอบอีกครั้ง !');

    } else if (localStorage.selectedLanguage == 'JP') {

        $('#sub_header').text('環境研修へようこそ。');
        $('#txt_Emp_No').text('従業員ID');
        $('#txt_Password').text('パスワード');
        $('#txt_Sign_In').text('ログイン');
        $('#txt_Create_New_Acc').text('新しいアカウントを作成する');
        $('#txt_Remember_Me').text('私を覚えてますか');
        $('#txt_Forgot_Pass').text('パスワードをお忘れですか ?');
        $('#txt_New_M').text('新メンバー ?');

        $('#txt_pass_alert').text('パスワードを入力してください !');
        $('#txt_emp_alert').text('従業員コードを入力してください !');
        $('#txt_EP_alert').text('社員IDまたはパスワードが間違っています。もう一度ご確認ください !');

    }


}