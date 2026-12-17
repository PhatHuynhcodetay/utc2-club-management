/**
 * UTC2 Club Management System - Global Script (site.js)
 * Toàn bộ logic tương tác phía client được tập trung tại đây.
 * Không nhúng script inline trực tiếp vào các file .cshtml.
 */

document.addEventListener('DOMContentLoaded', function () {
    // 1. Quản lý trạng thái và tương tác Sidebar Responsive
    const sidebar = document.getElementById('sidebar');
    const toggleBtn = document.getElementById('sidebarToggle');
    const overlay = document.getElementById('sidebarOverlay');

    // Khôi phục trạng thái thu gọn trên Desktop từ lần truy cập trước
    if (window.innerWidth >= 992 && localStorage.getItem('utc-sidebar-collapsed') === 'true') {
        document.body.classList.add('sidebar-collapsed');
    }

    function closeMobileSidebar() {
        if (sidebar) sidebar.classList.remove('sidebar-open', 'show');
        if (overlay) overlay.classList.remove('sidebar-open', 'show');
    }

    // Xử lý sự kiện click vào nút 3 gạch (Sidebar Toggle)
    if (toggleBtn && sidebar) {
        toggleBtn.addEventListener('click', function (e) {
            e.preventDefault();
            if (window.innerWidth < 992) {
                // Trên Mobile & Tablet: Bật/Tắt sidebar trượt qua lại kèm lớp phủ
                const willOpen = !sidebar.classList.contains('sidebar-open');
                sidebar.classList.toggle('sidebar-open', willOpen);
                sidebar.classList.toggle('show', willOpen);
                if (overlay) {
                    overlay.classList.toggle('sidebar-open', willOpen);
                    overlay.classList.toggle('show', willOpen);
                }
            } else {
                // Trên Desktop (PC/Laptop): Ẩn/Hiện sidebar và co giãn toàn bộ nội dung
                document.body.classList.toggle('sidebar-collapsed');
                const isCollapsed = document.body.classList.contains('sidebar-collapsed');
                localStorage.setItem('utc-sidebar-collapsed', isCollapsed);
            }
        });
    }

    // Đóng sidebar khi người dùng chạm vào lớp phủ mờ trên Mobile
    if (overlay && sidebar) {
        overlay.addEventListener('click', closeMobileSidebar);
    }

    // Dọn dẹp trạng thái overlay khi thay đổi kích thước màn hình
    window.addEventListener('resize', function () {
        if (window.innerWidth >= 992) {
            closeMobileSidebar();
            if (localStorage.getItem('utc-sidebar-collapsed') === 'true') {
                document.body.classList.add('sidebar-collapsed');
            }
        } else {
            document.body.classList.remove('sidebar-collapsed');
        }
    });

    // 2. Tự động ẩn thông báo Alert sau 6 giây
    setTimeout(function () {
        const alerts = document.querySelectorAll('.utc-alert');
        alerts.forEach(function (alert) {
            const bsAlert = bootstrap.Alert.getOrCreateInstance(alert);
            if (bsAlert) bsAlert.close();
        });
    }, 6000);

    // 3. Xử lý Modal Xác nhận Xóa Lịch sinh hoạt định kỳ
    const deleteScheduleModal = document.getElementById('deleteScheduleModal');
    if (deleteScheduleModal) {
        deleteScheduleModal.addEventListener('show.bs.modal', function (event) {
            const button = event.relatedTarget;
            if (!button) return;

            const maclb = button.getAttribute('data-maclb') || '';
            const tenclb = button.getAttribute('data-tenclb') || '';
            const thu = button.getAttribute('data-thu') || '';
            const batdau = button.getAttribute('data-batdau') || '';
            const khunggio = button.getAttribute('data-khunggio') || '';
            const diadiem = button.getAttribute('data-diadiem') || '';

            // Đổ dữ liệu hiển thị vào modal
            const elTenClb = document.getElementById('delModalTenClb');
            const elThoiGian = document.getElementById('delModalThoiGian');
            const elDiaDiem = document.getElementById('delModalDiaDiem');

            if (elTenClb) elTenClb.textContent = tenclb ? `${tenclb} (${maclb})` : maclb;
            if (elThoiGian) elThoiGian.textContent = `${thu}, ${khunggio || batdau}`;
            if (elDiaDiem) elDiaDiem.textContent = diadiem;

            // Đổ giá trị vào các hidden input để submit form
            const inputMaclb = document.getElementById('delModalInputMaClb');
            const inputThu = document.getElementById('delModalInputThu');
            const inputBatdau = document.getElementById('delModalInputBatDau');

            if (inputMaclb) inputMaclb.value = maclb;
            if (inputThu) inputThu.value = thu;
            if (inputBatdau) inputBatdau.value = batdau;
        });
    }

    // 4. Xử lý Modal Xác nhận Cho thành viên Rời CLB (Tự nguyện / Buộc thôi sinh hoạt)
    const leaveClubModal = document.getElementById('leaveClubModal');
    if (leaveClubModal) {
        const elHoTen = document.getElementById('leaveModalHoTen');
        const elMaSvText = document.getElementById('leaveModalMaSvText');
        const elTenClb = document.getElementById('leaveModalTenClb');
        const elNgayGiaNhap = document.getElementById('leaveModalNgayGiaNhap');

        const inputMasv = document.getElementById('leaveModalInputMaSv');
        const inputMaclb = document.getElementById('leaveModalInputMaClb');
        const inputHoTen = document.getElementById('leaveModalInputHoTen');
        const inputTenClb = document.getElementById('leaveModalInputTenClb');

        const radioVoluntary = document.getElementById('leaveTypeVoluntary');
        const radioForced = document.getElementById('leaveTypeForced');
        const quickTagsVoluntary = document.getElementById('quickTagsVoluntary');
        const quickTagsForced = document.getElementById('quickTagsForced');
        const textareaLyDo = document.getElementById('leaveModalLyDoRoi');
        const inputNguoiQuyetDinh = document.getElementById('leaveModalNguoiQuyetDinh');
        const quickTagButtons = leaveClubModal.querySelectorAll('.quick-tag-btn');

        function toggleLeaveQuickTags() {
            const isForced = radioForced && radioForced.checked;
            if (quickTagsVoluntary) {
                quickTagsVoluntary.classList.toggle('d-none', isForced);
            }
            if (quickTagsForced) {
                quickTagsForced.classList.toggle('d-none', !isForced);
            }
            quickTagButtons.forEach(function (btn) {
                btn.classList.remove('active');
            });
        }

        if (radioVoluntary) {
            radioVoluntary.addEventListener('change', toggleLeaveQuickTags);
        }
        if (radioForced) {
            radioForced.addEventListener('change', toggleLeaveQuickTags);
        }

        quickTagButtons.forEach(function (btn) {
            btn.addEventListener('click', function () {
                const reasonText = this.getAttribute('data-reason') || this.textContent.trim();
                quickTagButtons.forEach(function (b) {
                    b.classList.remove('active');
                });
                this.classList.add('active');

                if (textareaLyDo) {
                    textareaLyDo.value = reasonText;
                    textareaLyDo.focus();
                }
            });
        });

        if (textareaLyDo) {
            textareaLyDo.addEventListener('input', function () {
                const currentValue = this.value.trim();
                quickTagButtons.forEach(function (btn) {
                    const reasonText = btn.getAttribute('data-reason') || '';
                    btn.classList.toggle('active', currentValue === reasonText);
                });
            });
        }

        leaveClubModal.addEventListener('show.bs.modal', function (event) {
            const button = event.relatedTarget;
            if (!button) return;

            const masv = button.getAttribute('data-masv') || '';
            const hoten = button.getAttribute('data-hoten') || '';
            const maclb = button.getAttribute('data-maclb') || '';
            const tenclb = button.getAttribute('data-tenclb') || '';
            const ngaygianhap = button.getAttribute('data-ngaygianhap') || '';

            if (elHoTen) elHoTen.textContent = hoten;
            if (elMaSvText) elMaSvText.textContent = masv;
            if (elTenClb) elTenClb.textContent = tenclb ? `${tenclb} (${maclb})` : maclb;
            if (elNgayGiaNhap) elNgayGiaNhap.textContent = ngaygianhap || '--/--/----';

            if (inputMasv) inputMasv.value = masv;
            if (inputMaclb) inputMaclb.value = maclb;
            if (inputHoTen) inputHoTen.value = hoten;
            if (inputTenClb) inputTenClb.value = tenclb;

            // Reset biểu mẫu về mặc định mỗi lần mở modal
            if (radioVoluntary) radioVoluntary.checked = true;
            if (textareaLyDo) textareaLyDo.value = '';
            if (inputNguoiQuyetDinh) inputNguoiQuyetDinh.value = 'Ban Chủ Nhiệm CLB';
            toggleLeaveQuickTags();
        });
    }

    // 4b. Xử lý Modal Xem Giới thiệu CLB (dành cho Sinh viên / Khách)
    const clubIntroModal = document.getElementById('clubIntroModal');
    if (clubIntroModal) {
        clubIntroModal.addEventListener('show.bs.modal', function (event) {
            const button = event.relatedTarget;
            if (!button) return;

            const setTxt = function (id, val) {
                const el = document.getElementById(id);
                if (el) el.textContent = val || '';
            };

            setTxt('clubIntroTitle', button.getAttribute('data-tenclb') || 'Giới thiệu Tổ chức');
            setTxt('clubIntroPhanLoai', button.getAttribute('data-phanloai'));
            setTxt('clubIntroMaClb', button.getAttribute('data-maclb'));
            setTxt('clubIntroTrangThai', button.getAttribute('data-trangthai'));
            setTxt('clubIntroMucDich', button.getAttribute('data-mucdich'));
            setTxt('clubIntroThanhVien', button.getAttribute('data-thanhvien') || '0');
            setTxt('clubIntroSuKien', button.getAttribute('data-sukien') || '0');
            setTxt('clubIntroNgayThanhLap', button.getAttribute('data-ngaythanhlap'));
            setTxt('clubIntroCanBo', button.getAttribute('data-canbo'));
        });
    }

    // 4c. Kích hoạt Bootstrap Tooltips trên toàn trang
    if (typeof window.jQuery !== 'undefined' && typeof window.jQuery.fn.tooltip === 'function') {
        window.jQuery('[data-bs-toggle="tooltip"]').tooltip();
    } else if (typeof bootstrap !== 'undefined' && typeof bootstrap.Tooltip === 'function') {
        document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(function (el) {
            new bootstrap.Tooltip(el);
        });
    }

    // 5. Xử lý thao tác trang Điểm danh Sự kiện (Attendance)
    const btnSetAllPresent = document.getElementById('btnSetAllPresent');
    if (btnSetAllPresent) {
        btnSetAllPresent.addEventListener('click', function () {
            const presentRadios = document.querySelectorAll('input[type="radio"][value="Có mặt"]');
            presentRadios.forEach(function (radio) {
                radio.checked = true;
                // Kích hoạt sự kiện change để cập nhật trạng thái giao diện nếu có
                radio.dispatchEvent(new Event('change', { bubbles: true }));
            });
            document.querySelectorAll('.badge-chua-ghi-nhan').forEach(function (b) {
                b.style.display = 'none';
            });
        });
    }

    const btnSetAllAbsent = document.getElementById('btnSetAllAbsent');
    if (btnSetAllAbsent) {
        btnSetAllAbsent.addEventListener('click', function () {
            const absentRadios = document.querySelectorAll('input[type="radio"][value="Vắng mặt"]');
            absentRadios.forEach(function (radio) {
                radio.checked = true;
                radio.dispatchEvent(new Event('change', { bubbles: true }));
            });
            document.querySelectorAll('.badge-chua-ghi-nhan').forEach(function (b) {
                b.style.display = 'none';
            });
        });
    }

    // Lắng nghe sự kiện change trên các radio điểm danh để ẩn badge chưa ghi nhận của dòng đó
    document.querySelectorAll('input[type="radio"][name*="TrangThaiDiemDanh"]').forEach(function (radio) {
        radio.addEventListener('change', function () {
            const tr = this.closest('tr');
            if (tr) {
                const badge = tr.querySelector('.badge-chua-ghi-nhan');
                if (badge) badge.style.display = 'none';
            }
        });
    });

    // Tự động submit bộ lọc khi thay đổi dropdown Sự kiện hoặc Ngày điểm danh
    const selectActivity = document.getElementById('selectAttendanceActivity');
    const selectAttendanceDate = document.getElementById('selectAttendanceDate') || document.getElementById('inputAttendanceDate');
    const filterForm = document.getElementById('attendanceFilterForm');

    if (selectActivity && filterForm) {
        selectActivity.addEventListener('change', function () {
            filterForm.submit();
        });
    }
    if (selectAttendanceDate && filterForm) {
        selectAttendanceDate.addEventListener('change', function () {
            filterForm.submit();
        });
    }

    // 6. Xử lý Toggle Đối tượng Thụ hưởng (Cá nhân / Tập thể) trong Form Khen thưởng - Kỷ luật
    const radioTargetCaNhan = document.getElementById('radioTargetCaNhan');
    const radioTargetTapThe = document.getElementById('radioTargetTapThe');
    const radioTypeReward = document.getElementById('typeReward');
    const radioTypeDiscipline = document.getElementById('typeDiscipline');
    const groupTargetStudent = document.getElementById('groupTargetStudent');
    const groupTargetClub = document.getElementById('groupTargetClub');
    const groupDisciplineClub = document.getElementById('groupDisciplineClub');
    const selectRewardStudent = document.getElementById('selectRewardStudent');
    const selectRewardClub = document.getElementById('selectRewardClub');
    const selectDisciplineClub = document.getElementById('selectDisciplineClub');

    function updateRewardDisciplineTarget() {
        if (!radioTargetCaNhan || !radioTargetTapThe) return;

        if (radioTargetCaNhan.checked) {
            if (groupTargetStudent) groupTargetStudent.style.display = 'block';
            if (groupTargetClub) groupTargetClub.style.display = 'none';
            if (selectRewardClub) selectRewardClub.value = '';
        } else if (radioTargetTapThe.checked) {
            if (groupTargetStudent) groupTargetStudent.style.display = 'none';
            if (groupTargetClub) groupTargetClub.style.display = 'block';
            if (selectRewardStudent) selectRewardStudent.value = '';
        }

        if (groupDisciplineClub) {
            const isPersonalDiscipline = radioTargetCaNhan.checked && radioTypeDiscipline && radioTypeDiscipline.checked;
            groupDisciplineClub.classList.toggle('d-none', !isPersonalDiscipline);
            if (!isPersonalDiscipline && selectDisciplineClub) {
                selectDisciplineClub.value = '';
            }
        }
    }

    if (radioTargetCaNhan && radioTargetTapThe) {
        radioTargetCaNhan.addEventListener('change', updateRewardDisciplineTarget);
        radioTargetTapThe.addEventListener('change', updateRewardDisciplineTarget);
        if (radioTypeReward) radioTypeReward.addEventListener('change', updateRewardDisciplineTarget);
        if (radioTypeDiscipline) radioTypeDiscipline.addEventListener('change', updateRewardDisciplineTarget);
        // Đồng bộ trạng thái khi tải trang
        updateRewardDisciplineTarget();
    }

    const disciplineClubEmptyNotice = document.getElementById('disciplineClubEmptyNotice');
    const disciplineClubAllWarning = document.getElementById('disciplineClubAllWarning');

    function updateDisciplineAllWarning() {
        if (!disciplineClubAllWarning || !selectDisciplineClub) return;
        disciplineClubAllWarning.classList.toggle('d-none', selectDisciplineClub.value !== 'ALL');
    }

    async function loadDisciplineClubsForStudent(maSv) {
        if (!selectDisciplineClub) return;
        const previousVal = selectDisciplineClub.value;
        if (disciplineClubEmptyNotice) disciplineClubEmptyNotice.classList.add('d-none');
        if (disciplineClubAllWarning) disciplineClubAllWarning.classList.add('d-none');

        if (!maSv) {
            selectDisciplineClub.innerHTML = '<option value="">-- Vui lòng chọn sinh viên trước để tải danh sách CLB --</option>';
            selectDisciplineClub.disabled = true;
            return;
        }

        selectDisciplineClub.disabled = true;
        selectDisciplineClub.innerHTML = '<option value="">Đang tải danh sách CLB...</option>';

        try {
            const resp = await fetch(`/RewardDiscipline/GetStudentClubs?maSV=${encodeURIComponent(maSv)}`);
            if (!resp.ok) throw new Error('HTTP ' + resp.status);
            const clubs = await resp.json();

            selectDisciplineClub.innerHTML = '<option value="">-- Không áp dụng vào CLB cụ thể --</option>';
            selectDisciplineClub.disabled = false;

            if (!Array.isArray(clubs) || clubs.length === 0) {
                if (disciplineClubEmptyNotice) disciplineClubEmptyNotice.classList.remove('d-none');
                return;
            }

            if (clubs.length >= 2) {
                const allOpt = document.createElement('option');
                allOpt.value = 'ALL';
                allOpt.textContent = `-- Tất cả CLB sinh viên đang tham gia (${clubs.length} CLB) --`;
                selectDisciplineClub.appendChild(allOpt);
            }

            clubs.forEach(function (c) {
                const opt = document.createElement('option');
                opt.value = c.maCLB || '';
                opt.textContent = `[${c.maCLB}] ${c.tenCLB} (${c.chucVu || 'Thành viên'})`;
                selectDisciplineClub.appendChild(opt);
            });

            if (previousVal && Array.from(selectDisciplineClub.options).some(o => o.value === previousVal)) {
                selectDisciplineClub.value = previousVal;
            }
            updateDisciplineAllWarning();
        } catch {
            selectDisciplineClub.innerHTML = '<option value="">-- Không áp dụng vào CLB cụ thể --</option>';
            selectDisciplineClub.disabled = false;
        }
    }

    if (selectRewardStudent && selectDisciplineClub) {
        selectRewardStudent.addEventListener('change', function () {
            loadDisciplineClubsForStudent(this.value);
        });
        selectDisciplineClub.addEventListener('change', updateDisciplineAllWarning);
        if (!radioTargetCaNhan || radioTargetCaNhan.checked) {
            loadDisciplineClubsForStudent(selectRewardStudent.value);
        }
    }

    // Hàm trợ giúp giải mã JSON an toàn từ thuộc tính HTML
    function safeJsonParse(str, fallback) {
        if (!str) return fallback;
        try {
            return JSON.parse(str);
        } catch {
            try {
                const parser = new DOMParser();
                const decoded = parser.parseFromString(str, 'text/html').body.textContent;
                return JSON.parse(decoded || '[]');
            } catch {
                return fallback;
            }
        }
    }

    // 7. Khởi tạo Biểu đồ Dashboard Thống kê (Chart.js)
    const elCategoryChart = document.getElementById('chartClubCategory');
    if (elCategoryChart && typeof Chart !== 'undefined') {
        try {
            const labels = safeJsonParse(elCategoryChart.getAttribute('data-labels'), []);
            const values = safeJsonParse(elCategoryChart.getAttribute('data-values'), []);

            const colorPalette = [
                '#211747', // Tím than UTC2
                '#0072BC', // Xanh dương UTC2
                '#F7B928', // Vàng UTC2
                '#10B981', // Xanh lá
                '#8B5CF6'  // Tím nhạt
            ];

            new Chart(elCategoryChart, {
                type: 'doughnut',
                data: {
                    labels: labels,
                    datasets: [{
                        data: values,
                        backgroundColor: colorPalette.slice(0, labels.length),
                        borderWidth: 2,
                        borderColor: '#FFFFFF',
                        hoverOffset: 6
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    layout: {
                        padding: {
                            top: 6,
                            bottom: 6
                        }
                    },
                    plugins: {
                        legend: {
                            position: 'bottom',
                            labels: {
                                usePointStyle: true,
                                pointStyle: 'circle',
                                font: {
                                    family: "'Be Vietnam Pro', sans-serif",
                                    size: 12,
                                    weight: '500'
                                },
                                boxWidth: 10,
                                padding: 16
                            }
                        },
                        tooltip: {
                            callbacks: {
                                label: function (context) {
                                    const total = context.dataset.data.reduce((a, b) => a + b, 0);
                                    const count = context.parsed;
                                    const percentage = total > 0 ? ((count / total) * 100).toFixed(1) : 0;
                                    return ` ${context.label}: ${count} tổ chức (${percentage}%)`;
                                }
                            }
                        }
                    },
                    cutout: '62%'
                }
            });
        } catch (e) {
            console.error('Lỗi khi vẽ biểu đồ cơ cấu CLB:', e);
        }
    }

    const elTopClubChart = document.getElementById('chartTopClubs');
    if (elTopClubChart && typeof Chart !== 'undefined') {
        try {
            const labels = safeJsonParse(elTopClubChart.getAttribute('data-labels'), []);
            const members = safeJsonParse(elTopClubChart.getAttribute('data-members'), []);
            const budgets = safeJsonParse(elTopClubChart.getAttribute('data-budgets'), []);
            const showBudget = elTopClubChart.getAttribute('data-show-budget') !== 'false' && budgets.length > 0;

            const datasets = [
                {
                    label: 'Thành viên (người)',
                    data: members,
                    backgroundColor: 'rgba(0, 114, 188, 0.85)',
                    borderColor: '#0072BC',
                    borderWidth: 1,
                    borderRadius: 6,
                    yAxisID: 'y'
                }
            ];

            const chartScales = {
                x: {
                    grid: {
                        display: false
                    },
                    ticks: {
                        autoSkip: false,
                        maxRotation: 18,
                        minRotation: 0,
                        padding: 6,
                        font: {
                            family: "'Be Vietnam Pro', sans-serif",
                            size: 11
                        },
                        callback: function (value) {
                            const raw = this.getLabelForValue(value) || '';
                            const compact = raw.replace(/^Câu lạc bộ\s+/i, 'CLB ');
                            return compact.length > 18 ? compact.slice(0, 17) + '…' : compact;
                        }
                    }
                },
                y: {
                    type: 'linear',
                    display: true,
                    position: 'left',
                    beginAtZero: true,
                    title: {
                        display: true,
                        text: 'Thành viên',
                        font: { size: 12, weight: 'bold' }
                    },
                    ticks: {
                        precision: 0
                    }
                }
            };

            if (showBudget) {
                datasets.push({
                    label: 'Kinh phí thực tế (VNĐ)',
                    data: budgets,
                    backgroundColor: 'rgba(247, 185, 40, 0.85)',
                    borderColor: '#F7B928',
                    borderWidth: 1,
                    borderRadius: 6,
                    yAxisID: 'y1'
                });

                chartScales.y1 = {
                    type: 'linear',
                    display: true,
                    position: 'right',
                    beginAtZero: true,
                    grid: {
                        drawOnChartArea: false
                    },
                    title: {
                        display: true,
                        text: 'Kinh phí (VNĐ)',
                        font: { size: 12, weight: 'bold' }
                    },
                    ticks: {
                        callback: function (value) {
                            if (value >= 1000000) {
                                return (value / 1000000).toFixed(1) + ' tr';
                            }
                            return new Intl.NumberFormat('vi-VN').format(value);
                        }
                    }
                };
            }

            new Chart(elTopClubChart, {
                type: 'bar',
                data: {
                    labels: labels,
                    datasets: datasets
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    interaction: {
                        mode: 'index',
                        intersect: false
                    },
                    plugins: {
                        legend: {
                            position: 'bottom',
                            labels: {
                                font: {
                                    family: "'Be Vietnam Pro', sans-serif",
                                    size: 12
                                },
                                boxWidth: 14,
                                padding: 14
                            }
                        },
                        tooltip: {
                            callbacks: {
                                label: function (context) {
                                    if (context.dataset.yAxisID === 'y1') {
                                        return ` ${context.dataset.label}: ${new Intl.NumberFormat('vi-VN').format(context.parsed.y)} đ`;
                                    }
                                    return ` ${context.dataset.label}: ${context.parsed.y} sinh viên`;
                                }
                            }
                        }
                    },
                    scales: chartScales
                }
            });
        } catch (e) {
            console.error('Lỗi khi vẽ biểu đồ Top CLB:', e);
        }
    }

    // 7.1. Khởi tạo Biểu đồ Portal Ban Chủ Nhiệm: Xếp loại thành viên (Doughnut Chart)
    const elBcnXepLoaiChart = document.getElementById('bcnXepLoaiChart');
    if (elBcnXepLoaiChart && typeof Chart !== 'undefined') {
        try {
            const labels = safeJsonParse(elBcnXepLoaiChart.getAttribute('data-labels'), []);
            const values = safeJsonParse(elBcnXepLoaiChart.getAttribute('data-values'), []);

            const rankColors = [
                '#10B981', // Xanh lá - Xuất sắc
                '#0072BC', // Xanh dương - Tích cực
                '#F7B928', // Vàng cam - Bình thường
                '#8B5CF6', // Tím
                '#94A3B8'  // Xám - Chưa xếp loại
            ];

            new Chart(elBcnXepLoaiChart, {
                type: 'doughnut',
                data: {
                    labels: labels,
                    datasets: [{
                        data: values,
                        backgroundColor: rankColors.slice(0, labels.length),
                        borderWidth: 2,
                        borderColor: '#FFFFFF',
                        hoverOffset: 6
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            position: 'bottom',
                            labels: {
                                font: {
                                    family: "'Be Vietnam Pro', sans-serif",
                                    size: 12
                                },
                                boxWidth: 14,
                                padding: 12
                            }
                        },
                        tooltip: {
                            callbacks: {
                                label: function (context) {
                                    const total = context.dataset.data.reduce((a, b) => a + b, 0);
                                    const count = context.parsed;
                                    const percentage = total > 0 ? ((count / total) * 100).toFixed(1) : 0;
                                    return ` ${context.label}: ${count} thành viên (${percentage}%)`;
                                }
                            }
                        }
                    },
                    cutout: '60%'
                }
            });
        } catch (e) {
            console.error('Lỗi khi vẽ biểu đồ xếp loại BCN:', e);
        }
    }

    // 7.2. Khởi tạo Biểu đồ Portal Ban Chủ Nhiệm: Chuyên cần các sự kiện gần nhất (Bar Chart)
    const elBcnDiemDanhChart = document.getElementById('bcnDiemDanhChart');
    if (elBcnDiemDanhChart && typeof Chart !== 'undefined') {
        try {
            const labels = safeJsonParse(elBcnDiemDanhChart.getAttribute('data-labels'), []);
            const coMat = safeJsonParse(elBcnDiemDanhChart.getAttribute('data-comat'), []);
            const coPhep = safeJsonParse(elBcnDiemDanhChart.getAttribute('data-cophep'), []);
            const vang = safeJsonParse(elBcnDiemDanhChart.getAttribute('data-vang'), []);

            new Chart(elBcnDiemDanhChart, {
                type: 'bar',
                data: {
                    labels: labels,
                    datasets: [
                        {
                            label: 'Có mặt',
                            data: coMat,
                            backgroundColor: '#10B981',
                            borderRadius: 4
                        },
                        {
                            label: 'Có phép',
                            data: coPhep,
                            backgroundColor: '#F7B928',
                            borderRadius: 4
                        },
                        {
                            label: 'Vắng mặt',
                            data: vang,
                            backgroundColor: '#EF4444',
                            borderRadius: 4
                        }
                    ]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            position: 'top',
                            labels: {
                                font: {
                                    family: "'Be Vietnam Pro', sans-serif",
                                    size: 12
                                },
                                boxWidth: 12,
                                padding: 12
                            }
                        },
                        tooltip: {
                            callbacks: {
                                label: function (context) {
                                    return ` ${context.dataset.label}: ${context.parsed.y} lượt`;
                                }
                            }
                        }
                    },
                    scales: {
                        x: {
                            grid: {
                                display: false
                            },
                            ticks: {
                                font: {
                                    family: "'Be Vietnam Pro', sans-serif",
                                    size: 11
                                },
                                callback: function (val, index) {
                                    const text = this.getLabelForValue(val);
                                    return text.length > 18 ? text.substr(0, 16) + '...' : text;
                                }
                            }
                        },
                        y: {
                            beginAtZero: true,
                            ticks: {
                                precision: 0,
                                font: {
                                    family: "'Be Vietnam Pro', sans-serif",
                                    size: 11
                                }
                            },
                            grid: {
                                color: 'rgba(0, 0, 0, 0.05)'
                            }
                        }
                    }
                }
            });
        } catch (e) {
            console.error('Lỗi khi vẽ biểu đồ điểm danh BCN:', e);
        }
    }

    // 8. Xử lý nút In Báo Cáo Tổng Kết CLB (Khổ in A4)
    const btnPrintReport = document.getElementById('btnPrintReport');
    if (btnPrintReport) {
        btnPrintReport.addEventListener('click', function (e) {
            e.preventDefault();
            window.print();
        });
    }

    // 9. Xử lý Modal Phê duyệt nhanh Hoạt động (#approveModal)
    const approveModal = document.getElementById('approveModal');
    if (approveModal) {
        approveModal.addEventListener('show.bs.modal', function (event) {
            const button = event.relatedTarget;
            if (!button) return;

            const maHd = button.getAttribute('data-mahd') || '';
            const tenHd = button.getAttribute('data-tenhd') || '';
            const kinhPhi = button.getAttribute('data-kinhphi') || '0';

            const inputMaHd = document.getElementById('modalMaHD');
            const inputTenHd = document.getElementById('modalTenHoatDong');
            const elTenHd = document.getElementById('modalTenHD');
            const inputKinhPhi = document.getElementById('modalKinhPhiDuyet');
            const selectTrangThai = document.getElementById('modalTrangThai');
            const txtGhiChu = document.getElementById('modalGhiChuDuyet');

            if (inputMaHd) inputMaHd.value = maHd;
            if (inputTenHd) inputTenHd.value = tenHd;
            if (elTenHd) elTenHd.textContent = tenHd ? `${tenHd} (${maHd})` : maHd;
            if (inputKinhPhi) inputKinhPhi.value = kinhPhi;
            if (selectTrangThai) selectTrangThai.value = 'Đã duyệt';
            if (txtGhiChu) txtGhiChu.value = '';
        });
    }

    // 9b. Xử lý Modal Xóa Khen thưởng - Kỷ luật (#deleteRewardModal)
    const deleteRewardModal = document.getElementById('deleteRewardModal');
    if (deleteRewardModal) {
        deleteRewardModal.addEventListener('show.bs.modal', function (event) {
            const button = event.relatedTarget;
            if (!button) return;
            const soQd = button.getAttribute('data-soqd') || '';
            const doiTuong = button.getAttribute('data-doituong') || '';
            const inputSoQd = document.getElementById('deleteRewardSoQD');
            const textSoQd = document.getElementById('deleteRewardSoQDText');
            const textDoiTuong = document.getElementById('deleteRewardDoiTuongText');
            if (inputSoQd) inputSoQd.value = soQd;
            if (textSoQd) textSoQd.textContent = soQd;
            if (textDoiTuong) textDoiTuong.textContent = doiTuong;
        });
    }

    // 9c. Xử lý Modal Xóa Hoạt động (#deleteActivityModal)
    const deleteActivityModal = document.getElementById('deleteActivityModal');
    if (deleteActivityModal) {
        deleteActivityModal.addEventListener('show.bs.modal', function (event) {
            const button = event.relatedTarget;
            if (!button) return;
            const maHd = button.getAttribute('data-mahd') || '';
            const tenHd = button.getAttribute('data-tenhd') || '';
            const inputMaHd = document.getElementById('deleteActivityMaHD');
            const textMaHd = document.getElementById('deleteActivityMaHDText');
            const textTenHd = document.getElementById('deleteActivityTenHDText');
            if (inputMaHd) inputMaHd.value = maHd;
            if (textMaHd) textMaHd.textContent = maHd;
            if (textTenHd) textTenHd.textContent = tenHd;
        });
    }

    // 9d. Xử lý Modal Đặt lại mật khẩu Tài khoản (#resetPasswordModal) & focus lỗi xác thực Admin
    const adminPasswordInput = document.getElementById('adminPasswordInput');
    if (adminPasswordInput && adminPasswordInput.getAttribute('data-has-auth-error') === 'true') {
        adminPasswordInput.focus();
    }

    const resetPasswordModal = document.getElementById('resetPasswordModal');
    if (resetPasswordModal) {
        resetPasswordModal.addEventListener('show.bs.modal', function (event) {
            const button = event.relatedTarget;
            if (!button) return;
            const username = button.getAttribute('data-username') || '';
            const hoTen = button.getAttribute('data-hoten') || '';
            const tempPass = button.getAttribute('data-temppass') || '';
            const inputUsername = document.getElementById('resetPwUsernameInput');
            const textUsername = document.getElementById('resetPwUsernameText');
            const textHoTen = document.getElementById('resetPwHoTenText');
            const textTempPass = document.getElementById('resetPwTempPassText');
            if (inputUsername) inputUsername.value = username;
            if (textUsername) textUsername.textContent = username;
            if (textHoTen) textHoTen.textContent = hoTen;
            if (textTempPass) textTempPass.textContent = tempPass;
        });
    }

    // 10. Xử lý Dropdown chọn nhanh tài khoản Demo trên trang Đăng nhập (/Account/Login)
    const demoAccountSelect = document.getElementById('demoAccountSelect');
    const btnAutoFillLogin = document.getElementById('btnAutoFillLogin');
    const loginForm = document.getElementById('loginForm');
    const inputUsername = document.getElementById('TenDangNhap');
    const inputPassword = document.getElementById('MatKhau');

    if (demoAccountSelect && inputUsername && inputPassword) {
        demoAccountSelect.addEventListener('change', function () {
            const selectedUser = this.value;
            if (selectedUser) {
                inputUsername.value = selectedUser;
                inputPassword.value = '123456';
            }
        });
    }

    if (btnAutoFillLogin && demoAccountSelect && loginForm && inputUsername && inputPassword) {
        btnAutoFillLogin.addEventListener('click', function () {
            let selectedUser = demoAccountSelect.value;
            if (!selectedUser) {
                const firstOption = demoAccountSelect.querySelector('optgroup option');
                if (firstOption) {
                    selectedUser = firstOption.value;
                    demoAccountSelect.value = selectedUser;
                }
            }

            if (selectedUser) {
                inputUsername.value = selectedUser;
                inputPassword.value = '123456';
                loginForm.submit();
            }
        });
    }

    // 11. Biểu đồ Phân tích Kinh phí & Hoạt động Tương tác (Dashboard ADMIN & CHU_NHIEM)
    const analyticsSection = document.getElementById('budgetAnalyticsSection');
    if (analyticsSection && typeof Chart !== 'undefined') {
        const presetButtons = analyticsSection.querySelectorAll('.btn-analytics-preset');
        const fromDateInput = document.getElementById('analyticsFromDate');
        const toDateInput = document.getElementById('analyticsToDate');
        const clubFilter = document.getElementById('analyticsClubFilter');
        const typeFilter = document.getElementById('analyticsTypeFilter');
        const statusFilter = document.getElementById('analyticsStatusFilter');
        const loadingOverlay = document.getElementById('analyticsChartLoading');
        const emptyBox = document.getElementById('analyticsChartEmpty');
        const canvas = document.getElementById('budgetAnalyticsCanvas');
        const btnPng = document.getElementById('btnAnalyticsPng');
        const btnExcel = document.getElementById('btnAnalyticsExcel');
        const btnReset = document.getElementById('btnAnalyticsReset');

        const elActual = document.getElementById('kpiActualBudget');
        const elActualDelta = document.getElementById('kpiActualBudgetDelta');
        const elPlanned = document.getElementById('kpiPlannedBudget');
        const elDiff = document.getElementById('kpiBudgetDiff');
        const elPending = document.getElementById('kpiPendingBudget');
        const elCancelled = document.getElementById('kpiCancelledBudget');
        const elEvents = document.getElementById('kpiEventCount');
        const elAvg = document.getElementById('kpiAvgPerEvent');

        const drilldownModalEl = document.getElementById('budgetDrilldownModal');
        const drilldownTitle = document.getElementById('drilldownModalTitle');
        const drilldownBody = document.getElementById('drilldownModalBody');

        let currentPreset = 'year2026';
        let analyticsChart = null;
        let currentSeries = [];
        let currentTotalActual = 0;

        function formatVnd(value) {
            const num = Math.round(Number(value) || 0);
            return num.toLocaleString('vi-VN') + ' đ';
        }

        function formatShortVnd(value) {
            const num = Number(value) || 0;
            if (num === 0) return '0 đ';
            const abs = Math.abs(num);
            if (abs >= 1e9) return (num / 1e9).toFixed(1).replace('.0', '') + ' Tỷ';
            if (abs >= 1e6) return (num / 1e6).toFixed(1).replace('.0', '') + ' Tr';
            if (abs >= 1e3) return Math.round(num / 1e3) + ' K';
            return num.toLocaleString('vi-VN') + ' đ';
        }

        function escapeHtml(str) {
            return String(str ?? '')
                .replace(/&/g, '&amp;')
                .replace(/</g, '&lt;')
                .replace(/>/g, '&gt;')
                .replace(/"/g, '&quot;');
        }

        function buildAnalyticsQuery() {
            const params = new URLSearchParams();
            params.set('preset', currentPreset);
            if (currentPreset === 'custom') {
                if (fromDateInput && fromDateInput.value) params.set('fromDate', fromDateInput.value);
                if (toDateInput && toDateInput.value) params.set('toDate', toDateInput.value);
            }
            if (clubFilter && !clubFilter.disabled && clubFilter.value) {
                params.set('maCLB', clubFilter.value);
            }
            if (typeFilter && typeFilter.value) {
                params.set('loaiHoatDong', typeFilter.value);
            }
            if (statusFilter && statusFilter.value) {
                params.set('trangThai', statusFilter.value);
            }
            return params;
        }

        function updateKpiCards(summary) {
            if (!summary) return;
            if (elActual) elActual.textContent = formatVnd(summary.nganSachThucTe);
            if (elActualDelta) {
                if (summary.percentChangeBudget === null || summary.percentChangeBudget === undefined) {
                    elActualDelta.textContent = 'Chưa có dữ liệu kỳ trước để so sánh';
                    elActualDelta.className = 'small text-muted';
                } else {
                    const sign = summary.percentChangeBudget >= 0 ? '+' : '';
                    const badgeClass = summary.percentChangeBudget >= 0 ? 'text-success fw-semibold' : 'text-danger fw-semibold';
                    elActualDelta.innerHTML = `<span class="${badgeClass}">${sign}${summary.percentChangeBudget}%</span> so với kỳ trước (${formatVnd(summary.prevNganSachThucTe)})`;
                }
            }

            if (elPlanned) elPlanned.textContent = formatVnd(summary.nganSachDuKien);
            if (elDiff) {
                const diff = Number(summary.chenhLech) || 0;
                const sign = diff > 0 ? '+' : '';
                elDiff.textContent = `Chênh lệch thực/dự: ${sign}${formatVnd(diff)}`;
            }

            if (elPending) elPending.textContent = formatVnd(summary.kinhPhiChoQuyetToan);
            if (elCancelled) elCancelled.textContent = `Đã hủy: ${formatVnd(summary.kinhPhiDaHuy)}`;
            if (elEvents) elEvents.textContent = `${summary.soSuKien} sự kiện (${summary.luotDiemDanh} lượt ĐD)`;
            if (elAvg) elAvg.textContent = `TB giải ngân: ${formatVnd(summary.trungBinhMoiSuKien)}/SK`;
        }

        async function openDrilldown(bucket) {
            if (!bucket || !drilldownModalEl || !drilldownBody) return;
            if (drilldownTitle) {
                drilldownTitle.innerHTML = `<i class="bi bi-calendar2-week me-2"></i>Chi tiết sự kiện mốc ${escapeHtml(bucket.label)}`;
            }
            drilldownBody.innerHTML = '<div class="p-4 text-center text-muted"><div class="spinner-border spinner-border-sm text-primary me-2"></div>Đang tải danh sách sự kiện...</div>';

            const modal = bootstrap.Modal.getOrCreateInstance(drilldownModalEl);
            modal.show();

            try {
                const params = buildAnalyticsQuery();
                params.set('bucketKey', bucket.bucketKey);
                const resp = await fetch(`/Home/GetBudgetDrilldown?${params.toString()}`);
                if (!resp.ok) throw new Error('HTTP ' + resp.status);
                const data = await resp.json();
                const items = Array.isArray(data.items) ? data.items : [];

                if (items.length === 0) {
                    drilldownBody.innerHTML = '<div class="p-4 text-center text-muted">Không có sự kiện nào trong mốc thời gian này.</div>';
                    return;
                }

                const rowsHtml = items.map(item => `
                    <tr>
                        <td class="ps-3 fw-bold text-primary">${escapeHtml(item.maHD)}</td>
                        <td>
                            <div class="fw-semibold text-dark">${escapeHtml(item.tenHD)}</div>
                            <div class="small text-muted">${escapeHtml(item.loaiHoatDong)} &bull; ${escapeHtml(item.donViToChuc)}</div>
                        </td>
                        <td class="small">${escapeHtml(item.ngayBatDau)} - ${escapeHtml(item.ngayKetThuc)}</td>
                        <td class="text-end">${formatVnd(item.nganSachDuKien)}</td>
                        <td class="text-end fw-semibold text-success">${item.nganSachThucTe !== null ? formatVnd(item.nganSachThucTe) : '<span class="text-muted">Chưa quyết toán</span>'}</td>
                        <td><span class="badge bg-light text-dark border">${escapeHtml(item.trangThai)}</span></td>
                        <td class="text-center">${item.soLuotDiemDanh}</td>
                        <td class="text-end pe-3">
                            <a href="/Activity/Details/${encodeURIComponent(item.maHD)}" class="btn btn-outline-primary btn-sm">
                                <i class="bi bi-eye me-1"></i>Chi tiết
                            </a>
                        </td>
                    </tr>`).join('');

                drilldownBody.innerHTML = `
                    <table class="table table-hover align-middle mb-0">
                        <thead class="table-light text-secondary text-uppercase small">
                            <tr>
                                <th class="ps-3">Mã HĐ</th>
                                <th>Tên sự kiện &amp; Đơn vị</th>
                                <th>Thời gian</th>
                                <th class="text-end">Dự kiến</th>
                                <th class="text-end">Thực tế</th>
                                <th>Trạng thái</th>
                                <th class="text-center">Điểm danh</th>
                                <th class="text-end pe-3">Xem</th>
                            </tr>
                        </thead>
                        <tbody>${rowsHtml}</tbody>
                    </table>`;
            } catch {
                drilldownBody.innerHTML = '<div class="p-4 text-center text-danger">Không thể tải chi tiết sự kiện. Vui lòng thử lại.</div>';
            }
        }

        function renderAnalyticsChart(series) {
            if (!canvas) return;
            currentSeries = series || [];

            if (analyticsChart) {
                analyticsChart.destroy();
                analyticsChart = null;
            }

            if (currentSeries.length === 0) {
                canvas.classList.add('d-none');
                if (emptyBox) emptyBox.classList.remove('d-none');
                return;
            }

            canvas.classList.remove('d-none');
            if (emptyBox) emptyBox.classList.add('d-none');

            const labels = currentSeries.map(x => x.label);
            const plannedData = currentSeries.map(x => Number(x.nganSachDuKien) || 0);
            const actualData = currentSeries.map(x => Number(x.nganSachThucTe) || 0);
            const eventsData = currentSeries.map(x => Number(x.soSuKien) || 0);

            analyticsChart = new Chart(canvas.getContext('2d'), {
                type: 'bar',
                data: {
                    labels: labels,
                    datasets: [
                        {
                            label: 'Ngân sách dự kiến',
                            data: plannedData,
                            backgroundColor: 'rgba(0, 114, 188, 0.78)',
                            borderColor: '#0072BC',
                            borderWidth: 1,
                            borderRadius: 4,
                            yAxisID: 'y',
                            order: 2
                        },
                        {
                            label: 'Kinh phí thực tế (Đã hoàn thành)',
                            data: actualData,
                            backgroundColor: 'rgba(25, 135, 84, 0.85)',
                            borderColor: '#198754',
                            borderWidth: 1,
                            borderRadius: 4,
                            yAxisID: 'y',
                            order: 3
                        },
                        {
                            label: 'Số lượng sự kiện',
                            data: eventsData,
                            type: 'line',
                            borderColor: '#F7B928',
                            backgroundColor: '#F7B928',
                            borderWidth: 3,
                            pointRadius: 5,
                            pointHoverRadius: 7,
                            tension: 0.3,
                            yAxisID: 'y1',
                            order: 1
                        }
                    ]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    interaction: {
                        mode: 'index',
                        intersect: false
                    },
                    onClick: function (_evt, elements) {
                        if (elements && elements.length > 0) {
                            const idx = elements[0].index;
                            if (currentSeries[idx]) {
                                openDrilldown(currentSeries[idx]);
                            }
                        }
                    },
                    plugins: {
                        legend: {
                            position: 'top'
                        },
                        tooltip: {
                            callbacks: {
                                label: function (ctx) {
                                    if (ctx.dataset.yAxisID === 'y1') {
                                        return `${ctx.dataset.label}: ${ctx.parsed.y} sự kiện`;
                                    }
                                    return `${ctx.dataset.label}: ${formatVnd(ctx.parsed.y)}`;
                                },
                                afterBody: function (items) {
                                    if (!items || items.length === 0) return [];
                                    const idx = items[0].dataIndex;
                                    const point = currentSeries[idx];
                                    if (!point) return [];
                                    const diff = (Number(point.nganSachThucTe) || 0) - (Number(point.nganSachDuKien) || 0);
                                    const diffSign = diff > 0 ? '+' : '';
                                    const share = currentTotalActual > 0
                                        ? ((Number(point.nganSachThucTe) || 0) / currentTotalActual * 100).toFixed(1)
                                        : '0.0';
                                    return [
                                        `Chênh lệch (Thực - Dự): ${diffSign}${formatVnd(diff)}`,
                                        `Lượt điểm danh: ${point.luotDiemDanh} lượt`,
                                        `Tỷ trọng kinh phí kỳ: ${share}%`
                                    ];
                                }
                            }
                        }
                    },
                    scales: {
                        y: {
                            type: 'linear',
                            position: 'left',
                            beginAtZero: true,
                            ticks: {
                                callback: function (value) {
                                    return formatShortVnd(value);
                                }
                            }
                        },
                        y1: {
                            type: 'linear',
                            position: 'right',
                            beginAtZero: true,
                            grid: {
                                drawOnChartArea: false
                            },
                            ticks: {
                                stepSize: 1,
                                precision: 0
                            }
                        }
                    }
                }
            });
        }

        async function loadBudgetAnalytics() {
            if (loadingOverlay) loadingOverlay.classList.remove('d-none');
            try {
                const params = buildAnalyticsQuery();
                const resp = await fetch(`/Home/GetBudgetAnalytics?${params.toString()}`);
                if (!resp.ok) throw new Error('HTTP ' + resp.status);
                const data = await resp.json();

                if (data.fromDate && fromDateInput && currentPreset !== 'custom') {
                    fromDateInput.value = data.fromDate;
                }
                if (data.toDate && toDateInput && currentPreset !== 'custom') {
                    toDateInput.value = data.toDate;
                }
                if (currentPreset === 'all') {
                    if (fromDateInput) fromDateInput.value = '';
                    if (toDateInput) toDateInput.value = '';
                }

                currentTotalActual = data.summary ? (Number(data.summary.nganSachThucTe) || 0) : 0;
                updateKpiCards(data.summary);
                renderAnalyticsChart(data.series);
            } catch {
                renderAnalyticsChart([]);
            } finally {
                if (loadingOverlay) loadingOverlay.classList.add('d-none');
            }
        }

        presetButtons.forEach(btn => {
            btn.addEventListener('click', function () {
                presetButtons.forEach(b => b.classList.remove('active'));
                this.classList.add('active');
                currentPreset = this.getAttribute('data-preset') || 'year2026';
                loadBudgetAnalytics();
            });
        });

        [fromDateInput, toDateInput].forEach(inp => {
            if (inp) {
                inp.addEventListener('change', function () {
                    currentPreset = 'custom';
                    presetButtons.forEach(b => b.classList.remove('active'));
                    loadBudgetAnalytics();
                });
            }
        });

        [clubFilter, typeFilter, statusFilter].forEach(sel => {
            if (sel && !sel.disabled) {
                sel.addEventListener('change', loadBudgetAnalytics);
            }
        });

        if (btnReset) {
            btnReset.addEventListener('click', function () {
                currentPreset = 'year2026';
                presetButtons.forEach(b => b.classList.toggle('active', b.getAttribute('data-preset') === 'year2026'));
                if (fromDateInput) fromDateInput.value = '2026-01-01';
                if (toDateInput) toDateInput.value = '2026-12-31';
                if (clubFilter && !clubFilter.disabled) clubFilter.value = '';
                if (typeFilter) typeFilter.value = '';
                if (statusFilter) statusFilter.value = 'ALL_VALID';
                loadBudgetAnalytics();
            });
        }

        if (btnPng) {
            btnPng.addEventListener('click', function () {
                if (!analyticsChart) return;
                const link = document.createElement('a');
                link.href = analyticsChart.toBase64Image('image/png', 1);
                link.download = `BieuDo_KinhPhi_UTC2_${new Date().toISOString().slice(0, 10)}.png`;
                link.click();
            });
        }

        if (btnExcel) {
            btnExcel.addEventListener('click', function () {
                const params = buildAnalyticsQuery();
                window.location.href = `/Home/ExportBudgetAnalyticsExcel?${params.toString()}`;
            });
        }

        loadBudgetAnalytics();
    }
});


document.addEventListener('DOMContentLoaded', function () {
    const btnPrintCert = document.getElementById('btnPrintCertificate');
    if (btnPrintCert) {
        btnPrintCert.addEventListener('click', function () {
            window.print();
        });
    }
});

document.addEventListener('DOMContentLoaded', function () {
    const collapseRows = document.querySelectorAll('.attendance-detail-collapse');
    collapseRows.forEach(function (collapseEl) {
        collapseEl.addEventListener('show.bs.collapse', function () {
            const detailRow = collapseEl.closest('tr');
            const summaryRow = detailRow ? detailRow.previousElementSibling : null;
            if (summaryRow && summaryRow.tagName === 'TR') {
                summaryRow.classList.add('is-expanded');
            }
            const triggers = document.querySelectorAll(`[data-bs-target="#${collapseEl.id}"]`);
            triggers.forEach(function (btn) {
                btn.setAttribute('aria-expanded', 'true');
            });
        });

        collapseEl.addEventListener('hide.bs.collapse', function () {
            const detailRow = collapseEl.closest('tr');
            const summaryRow = detailRow ? detailRow.previousElementSibling : null;
            if (summaryRow && summaryRow.tagName === 'TR') {
                summaryRow.classList.remove('is-expanded');
            }
            const triggers = document.querySelectorAll(`[data-bs-target="#${collapseEl.id}"]`);
            triggers.forEach(function (btn) {
                btn.setAttribute('aria-expanded', 'false');
            });
        });
    });
});

// Bật/tắt hiển thị mật khẩu trên trang Đăng nhập
document.addEventListener('DOMContentLoaded', function () {
    const toggleBtn = document.getElementById('toggleLoginPassword');
    const pwdInput = document.getElementById('MatKhau');
    if (toggleBtn && pwdInput) {
        toggleBtn.addEventListener('click', function () {
            const isPwd = pwdInput.getAttribute('type') === 'password';
            pwdInput.setAttribute('type', isPwd ? 'text' : 'password');
            const icon = toggleBtn.querySelector('i');
            if (icon) {
                icon.classList.toggle('bi-eye', !isPwd);
                icon.classList.toggle('bi-eye-slash', isPwd);
            }
        });
    }
});
