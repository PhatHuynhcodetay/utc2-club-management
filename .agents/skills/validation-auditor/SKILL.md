---
name: validation-auditor
description: Rà soát, kiểm tra và audit toàn diện lỗi validate form, input đầu vào, DataAnnotations, Controller và ràng buộc SQL Server. Kích hoạt khi người dùng yêu cầu kiểm toán validate, chống dữ liệu rác hoặc kiểm tra bảo toàn dữ liệu 4 lớp.
---

# Validation Auditor (4-Layer Audit)

Khi kiểm toán hoặc vá lỗi validate cho bất kỳ phân hệ nào trong `BTL_SQL_LTWEB`, phải kiểm tra đầy đủ **4 lớp** sau:

1. **Lớp 1 — SQL Schema (`BTL_SQL_LTWEB/Database/*.sql`)**:
   - Đối chiếu độ dài cột (`NVARCHAR(N)`, `VARCHAR(N)`), `NOT NULL`, `CHECK` constraint, `UNIQUE`, `FK`.
2. **Lớp 2 — ViewModel & DataAnnotations (`Models/ViewModels/*.cs`)**:
   - Kiểm tra `[Required]`, `[StringLength]` (khớp chính xác độ dài cột SQL), `[Range]`, `[RegularExpression]`, và `IValidatableObject` cho ràng buộc nghiệp vụ chéo hoặc chặn dữ liệu rác (toàn số, không có chữ cái, thiếu SĐT/Email/URL).
3. **Lớp 3 — Controller (`Controllers/*.cs`)**:
   - Kiểm tra `.Trim()` chuỗi đầu vào, kiểm tra `ModelState.IsValid`, kiểm tra tồn tại khóa ngoại (`MaCLB`, `MaHD`, `MaSV`, `MaCB`) và kiểm tra file upload (phần mở rộng, dung lượng).
4. **Lớp 4 — Razor View & Client (`Views/**/*.cshtml`, `wwwroot/js/site.js`)**:
   - Kiểm tra đủ `<span asp-validation-for="...">`, thuộc tính `maxlength`, `required`, placeholder hướng dẫn định dạng và `@section Scripts { <partial name="_ValidationScriptsPartial" /> }`.

5. **Kiểm tra chất lượng văn bản (`TextValidationHelper`)**:
   - Sử dụng `TextValidationHelper.IsMeaningfulPhrase`, `IsValidLocation`, `IsValidContact` để chặn chuỗi gõ phím vô nghĩa (không có nguyên âm tiếng Việt/Latinh, lặp ký tự liên tiếp >= 4 lần, cụm phụ âm >= 5 ký tự) và đảm bảo thông tin liên hệ hợp lệ.
