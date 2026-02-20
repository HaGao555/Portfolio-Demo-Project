
// หา div config
const config = document.getElementById("page-config");

// ดึง URL จาก attribute
const urlAuth = config.dataset.urlAuth;
const urlLogout = config.dataset.urlLogout;
const urlRedirect_Login = config.dataset.urlRedirectLogin;
const urlRedirect_Home = config.dataset.urlRedirectHome;
const urlRedirect_Report = config.dataset.urlRedirectReport;
const urlRedirect_Personal_Information = config.dataset.urlRedirectPersonal;

var Toast = Swal.mixin({
    toast: true,
    position: "top-end",
    showConfirmButton: false,
    timer: 2000,
    timerProgressBar: true,
    customClass: {
        popup: 'custom-toast'
    },
    didOpen: (toast) => {
        toast.style.marginTop = "60px";
        toast.onmouseenter = Swal.stopTimer;
        toast.onmouseleave = Swal.resumeTimer;
    },
});

let running = false;

function ValidateAuthTokenUser() {
    if (running) return;
    running = true;

    $.ajax({
        url: urlAuth,
        method: "GET",
        headers: {
            "Authorization": "Bearer " + localStorage.getItem("authToken")
        },
        success: function (response) {
            if (response.success) {
                running = false;
            } else {

                Swal.fire({
                    title: "แจ้งเตือน !",
                    text: "Sessions หมดอายุ กรุณาเข้าสู่ระบบใหม่อีกครั้ง",
                    icon: "warning",
                    showCancelButton: false,
                    confirmButtonText: "ตกลง"
                }).then((result) => {
                    if (result.isConfirmed) {

                        RedirectPage(urlRedirect_Login);

                    }

                }).finally(() => {
                    RedirectPage(urlRedirect_Login);
                });

                localStorage.removeItem("authToken");
                localStorage.removeItem("emp_name");
                running = false;
            }
        },
        error: function (xhr, status, error) {
            Toast.fire({
                icon: "error",
                title: result.message || 'เกิดข้อผิดพลาดในการตรวจสอบ Token'
            });

            localStorage.removeItem("authToken");
            localStorage.removeItem("emp_name");
            RedirectPage(urlRedirect_Login);
            running = false;   
        }
    });
}


window.addEventListener('load', ValidateAuthTokenUser);

$('#header_name').text(localStorage.emp_name);

window.addEventListener('popstate', ValidateAuthTokenUser);

window.addEventListener('pageshow', function (event) {
    if (event.persisted) {
        ValidateAuthTokenUser(); 
    }
});


function logout() {

    $.ajax({
        url: urlLogout,
        method: "POST",
        headers: {
            "Authorization": "Bearer " + localStorage.getItem("authToken")
        },
        success: function (response) {

            localStorage.removeItem("authToken");
            localStorage.removeItem("emp_name");
            RedirectPage(urlRedirect_Login);

        },
        error: function (xhr, status, error) {
            alert("เกิดข้อผิดพลาดในการออกจากระบบ");
        }
    });

}

