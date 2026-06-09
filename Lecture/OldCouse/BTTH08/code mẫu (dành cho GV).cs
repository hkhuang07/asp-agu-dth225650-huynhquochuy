//=======================================
// Controllers \ CustomerController.cs

        // Các phương thức xử lý giỏ hàng
        // Đọc danh sách CartItem từ session
        List<CartItem> GetCartItems()
        {
            var session = HttpContext.Session;
            string? jsoncart = session.GetString("shopcart");
            if (jsoncart != null)
            {
                //return JsonConvert.DeserializeObject<List<CartItem>>(jsoncart);
                var cartItems = JsonConvert.DeserializeObject<List<CartItem>>(jsoncart);
                return cartItems ?? new List<CartItem>();
            }
            return new List<CartItem>();
        }

        // Lưu danh sách CartItem trong giỏ hàng vào session
        void SaveCartSession(List<CartItem> list)
        {
            var session = HttpContext.Session;
            string jsoncart = JsonConvert.SerializeObject(list);
            session.SetString("shopcart", jsoncart);
        }

        // Xóa session giỏ hàng
        void ClearCart()
        {
            var session = HttpContext.Session;
            session.Remove("shopcart");
        }

        // Cho hàng vào giỏ
        public async Task<IActionResult> AddToCart(int id)
        {
            var mathang = await _context.Mathangs
                .FirstOrDefaultAsync(m => m.MaMh == id);
            if (mathang == null)
            {
                return NotFound("Sản phẩm không tồn tại");
            }
            var cart = GetCartItems();
            var item = cart.Find(p => p.MatHang.MaMh == id);
            if (item != null)
            {
                item.SoLuong++;
            }
            else
            {
                cart.Add(new CartItem() { MatHang = mathang, SoLuong = 1 });
            }
            SaveCartSession(cart);
            return RedirectToAction(nameof(ViewCart));
        }

        // Chuyển đến view xem giỏ hàng
        public IActionResult ViewCart()
        {
            return View(GetCartItems());
        }

        // Xóa một mặt hàng khỏi giỏ
        public IActionResult RemoveItem(int id)
        {
            var cart = GetCartItems();
            var item = cart.Find(p => p.MatHang.MaMh == id);
            if (item != null)
            {
                cart.Remove(item);
            }
            SaveCartSession(cart);
            return RedirectToAction(nameof(ViewCart));
        }

        // Cập nhật số lượng một mặt hàng trong giỏ
        public IActionResult UpdateItem(int id, int quantity)
        {
            var cart = GetCartItems();
            var item = cart.Find(p => p.MatHang.MaMh == id);
            if (item != null)
            {
                item.SoLuong = quantity;
            }
            SaveCartSession(cart);
            return RedirectToAction(nameof(ViewCart));
        }

        // Chuyển đến view thanh toán
        public IActionResult CheckOut()
        {
            return View(GetCartItems());
        }
        
        // Lập hóa đơn: lưu hóa đơn, lưu chi tiết hóa đơn
        [HttpPost, ActionName("CreateBill")]
        public async Task<IActionResult> CreateBill(string email, string hoten, string dienthoai, string diachi)
        {
            // Xử lý thông tin khách hàng (trường hợp khách mới)
            var kh = new Khachhang();
            kh.Email = email;
            kh.Ten = hoten;
            kh.DienThoai = dienthoai;
            _context.Add(kh);
            await _context.SaveChangesAsync();

            var hd = new Hoadon();
            hd.Ngay = DateTime.Now;
            hd.MaKh = kh.MaKh;

            _context.Add(hd);
            await _context.SaveChangesAsync();


            // thêm chi tiết hóa đơn
            var cart = GetCartItems();

            int thanhtien = 0;
            int tongtien = 0;
            foreach (var i in cart)
            {
                var ct = new Cthoadon();
                ct.MaHd = hd.MaHd;
                ct.MaMh = i.MatHang.MaMh;
                thanhtien = i.MatHang.GiaBan * i.SoLuong??1;
                tongtien += thanhtien;
                ct.DonGia = i.MatHang.GiaBan;
                ct.SoLuong = (short)i.SoLuong;
                ct.ThanhTien = thanhtien;
                _context.Add(ct);
            }
            await _context.SaveChangesAsync();

            // cập nhật tổng tiền hóa đơn
            hd.TongTien = tongtien;
            _context.Update(hd);
            await _context.SaveChangesAsync();

            // xóa giỏ hàng
            ClearCart();

            return View(hd);
        }
		
//=======================================
// Các view trong View \ Customer
// Lưu ý khi phát sinh view: Từ controller, click phải vào phương thức có return view tương ứng, add view cùng tên với phương thức đó

// ViewCart.cshtml
@model List<shop.Models.CartItem>
<br />
<h3>Giỏ hàng của bạn</h3>

@if (Model.Count > 0)
{
    int stt = 1;        // số thứ tự
    int thanhtien = 0;     // thành tiền
    int tongtien = 0;      // tổng tiền

    <table class="table">
        <tr>
            <th>STT</th>
            <th>Sản phẩm</th>
            <th>Giá</th>
            <th>Số lượng</th>
            <th>Thành tiền</th>
            <th></th>
        </tr>
        @foreach (var i in Model)
        {
            thanhtien = i.MatHang.GiaBan * i.SoLuong ?? 1;
            tongtien += thanhtien;
            <tr class="align-middle">
                <td>@(stt++)</td>
                <td>
                    <img src="~/images/products/@(i.MatHang.HinhAnh)" class="img-thumbnail" width="50" />
                    @(i.MatHang.Ten)
                </td>
                <td>@(i.MatHang.GiaBan?.ToString("N0")) đ</td>
                <td>
                    <form asp-action="UpdateItem" method="post">
                        <div class="row">
                            <div class="col">
                                <input name="id" type="hidden" asp-for="@(i.MatHang.MaMh)" />
                                <input name="quantity" type="number" asp-for="@(i.SoLuong)" class="form-control" />
                            </div>
                            <div class="col">
                                <input class="btn btn-warning" type="submit" value="Cập nhật" />
                            </div>
                        </div>
                    </form>
                </td>
                <td>@(thanhtien.ToString("N0")) đ</td>
                <td><a asp-action="RemoveItem" asp-route-id="@i.MatHang.MaMh" class="text-danger">Xóa</a></td>
            </tr>
        }
        <tr>
            <td colspan="4" class="text-end">Thành tiền</td>
            <td colspan="2"><strong class="text-danger">@(tongtien.ToString("N0")) đ</strong></td>
        </tr>
    </table>
    <div class="text-end">
        <a class="btn btn-info" asp-action="CheckOut">Thanh toán</a>
    </div>
}
else
{
    <p class="alert alert-danger">Giỏ hàng rỗng!</p>
}

// CheckOut.cshtml
@model List<shop.Models.CartItem>
@{
    ViewData["Title"] = "Thanh toán";    
}
<p>Vui lòng kiểm tra đầy đủ thông tin trước khi hoàn tất đơn hàng</p>
<div class="row">
    <div class="col">
        <h4 class="text-info">Thông tin khách hàng</h4>
        <form asp-action="CreateBill">
            <div class="mb-3">
                <label>Email</label>
                <input name="email" class="form-control" type="text" />
            </div>
            <div class="mb-3">
                <label>Họ tên</label>
                <input name="hoten" class="form-control" type="text" />
            </div>
            <div class="mb-3">
                <label>Điện thoại</label>
                <input name="dienthoai" class="form-control" type="text" />
            </div>
            <div class="mb-3">
                <label>Địa chỉ</label>
                <textarea name="diachi" class="form-control"></textarea>
            </div>
            <div class="mb-3">
                <input type="submit" class="btn btn-primary" value="Xác nhận đơn hàng" />
            </div>
        </form>

    </div>
    <div class="col">
        <h4 class="text-info">Thông tin đơn hàng</h4>
        @if (Model.Count > 0)
        {
            int stt = 1;        // số thứ tự
            int thanhtien = 0;     // thành tiền
            int tongtien = 0;      // tổng tiền

            <table class="table">
                <tr class="table-info">
                    <th>STT</th>
                    <th>Sản phẩm</th>
                    <th>Giá</th>
                    <th>Số lượng</th>
                    <th>Thành tiền</th>

                </tr>
                @foreach (var i in Model)
                {
                    thanhtien = i.MatHang.GiaBan * i.SoLuong??1;
                    tongtien += thanhtien;
                    <tr class="align-middle">
                        <td>@(stt++)</td>
                        <td>
                            <img src="~/images/products/@(i.MatHang.HinhAnh)" class="img-thumbnail" width="50" />
                            @(i.MatHang.Ten)
                        </td>
                        <td>@(i.MatHang.GiaBan?.ToString("n0")) đ</td>
                        <td>@(i.SoLuong)</td>
                        <td>@(thanhtien.ToString("n0")) đ</td>

                    </tr>
                }
                <tr>
                    <td colspan="4" class="text-end fw-bold">Thành tiền</td>
                    <td><strong class="text-danger">@(tongtien.ToString("n0")) đ</strong></td>
                </tr>
            </table>

        }
    </div>
</div>

// CreateBill.cshtml
@model shop.Models.Hoadon
@{
    ViewData["Title"] = "Đặt hàng thành công";
}
<h3>Đặt hàng thành công</h3>
<p>Đơn hàng mã số @Model.MaHd trị giá @(Model.TongTien)đ đã được hệ thống ghi nhận. Chúng tôi sẽ sớm liên hệ bạn để xác nhận...</p>

		