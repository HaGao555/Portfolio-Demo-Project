
function showLoader() {
    $('#LayoutLoader').fadeIn(200);
}

function hideLoader() {
    $('#LayoutLoader').fadeOut(200);
}


function go_Home() {
    RedirectPage(urlRedirect_Home);
}

function go_Report() {
    RedirectPage(urlRedirect_Report);
}

function go_Upload() {
    RedirectPage(urlRedirect_Upload);
}

function go_Loing() {
    RedirectPage(urlRedirect_Login);
}

function go_Personal_Information() {
    RedirectPage(urlRedirect_Personal_Information);
}

function go_Report_Page(url) {
    RedirectPage(url);
}

function RedirectPage(targetUrl) {

    window.location.href = targetUrl;

}

//function RedirectPage(targetUrl) {

//    const token = localStorage.getItem("authToken");

//    if (!token) {
//        Swal.fire("Session หมดอายุ", "กรุณาเข้าสู่ระบบใหม่", "warning")
//            .then(() => {
//                window.location.href = "/Page/Redirect_Login";
//            });
//        return;
//    }

//    showLoader();

//    fetch("/Auth/ValidateToken", {
//        method: "GET",
//        headers: {
//            "Authorization": "Bearer " + token
//        }
//    })
//        .then(res => {
//            hideLoader();
//            return res.json(); // ต้อง parse ก่อน
//        })
//        .then(data => {
//            console.log(data);
//            if (data.success) {
//                // window.location.href = targetUrl;
//            } else {
//                throw new Error(data.message || "Unauthorized");
//            }
//        })
//        .catch(err => {
//            hideLoader();
//            Swal.fire("Session หมดอายุ", "กรุณาเข้าสู่ระบบใหม่", "warning")
//                .then(() => {
//                    window.location.href = "/Page/Redirect_Login";
//                });
//        });

//}

