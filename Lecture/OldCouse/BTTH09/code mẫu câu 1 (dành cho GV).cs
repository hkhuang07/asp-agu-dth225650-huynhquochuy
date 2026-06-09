//	CÂU 1
// ========================
// CustomerController

		// Hàm này được gọi trong tất cả các phương thức có return view
		void GetData()
		{
			// số lượng hàng trong giỏ
			ViewData["cartcount"] = GetCartItems().Count;

			// danh mục từ db
			ViewBag.danhmuc = _context.Danhmucs.ToList();
		}
		
		
        public async Task<IActionResult> List(int id)
        {
            
            var applicationDbContext = _context.Mathangs.Where(m => m.MaDm == id).Include(m => m.MaDmNavigation);
            GetData();
            ViewData["tendanhmuc"] = _context.Danhmucs.FirstOrDefault(d => d.MaDm == id).Ten;
            return View(await applicationDbContext.ToListAsync());
        }
// ========================
// View \ Customer \ _LayoutCustomer

<li class="nav-item dropdown">
    <a class="nav-link dropdown-toggle" id="navbarDropdown" href="#" role="button" data-bs-toggle="dropdown" aria-expanded="false">Danh mục sản phẩm</a>
    <ul class="dropdown-menu" aria-labelledby="navbarDropdown">
        @foreach(var d in (List<Danhmuc>)ViewBag.danhmuc)
        {
            <li><a class="dropdown-item" asp-action="List" asp-route-id="@d.MaDm">@d.Ten</a></li>
        }
        
    </ul>
</li>
// tương tự cho phần footer

// =========================
// View \ Customer \ List
@model IEnumerable<shop.Models.Mathang>

@{
    ViewData["Title"] = "List";
}
<h3 class="text-info">Các mặt hàng thuộc @ViewData["tendanhmuc"]</h3>
<div class="row gx-4 gx-lg-5 row-cols-2 row-cols-md-3 row-cols-xl-4 justify-content-center">
    @foreach (var item in Model)
    {
        // xuất mặt hàng giống Index
    }
</div>

