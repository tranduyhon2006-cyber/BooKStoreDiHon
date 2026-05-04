async function DangNhap() {
    const TenTk = document.getElementById("username").value;
    const MatKhau = document.getElementById("matkhau").value;

    const duLieu = {
        TaiKhoan: TenTk,
        MatKhau: MatKhau
    }
    try {
        let response = await fetch('/api/BookStore/dangnhap', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(duLieu)
        });

        // CHỈ ĐỌC JSON KHI SERVER TRẢ VỀ THÀNH CÔNG (Mã 200)
        if (response.ok) {
            let result = await response.json(); // Chuyển lệnh này vào trong if

            const chucVuNguoiDung = result.chucVu;
            if (chucVuNguoiDung === "admin") {
                alert("Đang chuyển hướng sang trang quản trị...");
                window.location.href = "/admin";
            } else {
                alert("Đăng nhập thành công!");
                window.location.href = "/Index";
            }
        } else {
            // Nếu server trả về 400, 401, 404, 405...
            alert("Đăng nhập không thành công. Mã lỗi server: " + response.status);
        }
    }
    catch (error) {
        // Khối này bây giờ sẽ chỉ chạy khi thực sự mất mạng hoặc server sập
        alert("Không kết nối được với máy chủ.");
        console.error(error);
    }
}
async function DangKy() {
    const taiKhoan = document.getElementById("username-dangky").value;
    const hoTen = document.getElementById("username-hoten").value;
    const matKhau = document.getElementById("matkhau-dangky").value;
    const sdt = document.getElementById("sdt-dangky").value;
    const email = document.getElementById("email-dangky").value;

    const duLieu = {
        TaiKhoanDK: taiKhoan,
        HoTenDK: hoTen,
        MatKhauDK: matKhau,
        SdtDK: sdt,
        EmailDK: email
    }
    try {
        let response = await fetch('/api/BookStore/dangky', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(duLieu)
        });
        if (response.ok) {
            alert("Đăng ký thành công! Token");
        } else {
            alert("Đăng ký Không thành công")
        }
    } catch (error) {
        console.log(error)
        alert("Không kết nối được")
    }
}