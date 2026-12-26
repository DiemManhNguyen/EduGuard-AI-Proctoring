<template>
  <a-layout class="min-h-screen eduguard-pro-layout">
    <!-- Desktop Ant Design Pro Dark Sider -->
    <a-layout-sider
      v-model:collapsed="isCollapsed"
      :trigger="null"
      collapsible
      :width="256"
      :collapsed-width="80"
      theme="dark"
      class="eduguard-sider hidden md:block print:hidden"
    >
      <div class="flex flex-col h-full">
        <!-- Brand Header -->
        <div
          class="h-16 flex items-center border-b border-white/10 shrink-0 overflow-hidden"
          :class="isCollapsed ? 'justify-center px-2' : 'justify-between px-4'"
        >
          <button
            type="button"
            class="eduguard-brand-btn flex items-center gap-2.5 min-w-0 text-left cursor-pointer bg-transparent border-0 p-0 group"
            :class="isCollapsed ? 'justify-center' : 'flex-1'"
            :title="isCollapsed ? 'Mở rộng thanh điều hướng (Ctrl+B)' : 'Về trang chính EduGuard'"
            :aria-label="isCollapsed ? 'Mở rộng thanh điều hướng' : 'Về trang chính EduGuard'"
            @click="handleBrandClick"
          >
            <div class="relative w-9 h-9 flex items-center justify-center shrink-0 rounded-lg transition-colors duration-150" :class="isCollapsed ? 'group-hover:bg-[#1677ff] group-hover:shadow-sm' : ''">
              <BrandMark :size="32" class="shrink-0 sider-logo-mark" :class="isCollapsed ? 'sider-logo-mark-collapsed' : ''" />
              <DoubleRightOutlined
                v-if="isCollapsed"
                class="sider-logo-expand !text-white text-base absolute inset-0 m-auto flex items-center justify-center"
                style="color: #ffffff"
              />
            </div>
            <div v-if="!isCollapsed" class="flex flex-col min-w-0">
              <span class="text-white font-semibold text-base leading-tight truncate">EduGuard</span>
              <span class="text-white/75 text-[11px] leading-tight mt-0.5 truncate">Khảo thí trực tuyến</span>
            </div>
          </button>
        </div>

        <!-- Navigation Menu -->
        <div class="flex-1 overflow-y-auto overflow-x-hidden py-2 eduguard-sider-scroll">
          <a-menu
            theme="dark"
            mode="inline"
            class="eduguard-sider-menu"
            :selected-keys="selectedMenuKeys"
            @click="handleMenuClick"
          >
            <!-- TEACHER / ADMIN MENU -->
            <template v-if="isStaff">
              <a-menu-item-group :title="isCollapsed ? '' : 'Tổng quan'">
                <a-menu-item key="/teacher">
                  <template #icon><AppstoreOutlined /></template>
                  <span>Bảng điều khiển</span>
                </a-menu-item>

                <a-menu-item key="picker:live">
                  <template #icon>
                    <span
                      v-if="isCollapsed"
                      class="relative inline-flex items-center justify-center"
                      style="width: 18px; height: 18px; line-height: 1"
                    >
                      <DesktopOutlined />
                      <span
                        class="absolute rounded-full bg-[#52c41a]"
                        style="top: -2px; right: -3px; width: 7px; height: 7px; box-shadow: 0 0 0 1.5px #001529"
                      />
                    </span>
                    <DesktopOutlined v-else />
                  </template>
                  <div class="flex items-center justify-between gap-2">
                    <span class="truncate">Giám sát trực tiếp</span>
                    <a-badge v-if="!isCollapsed" status="processing" color="#52c41a" />
                  </div>
                </a-menu-item>

                <a-menu-item key="/teacher/logs">
                  <template #icon>
                    <span
                      v-if="isCollapsed && violationCount > 0"
                      class="relative inline-flex items-center justify-center"
                      style="width: 18px; height: 18px; line-height: 1"
                    >
                      <AuditOutlined />
                      <span
                        class="absolute rounded-full bg-[#ff4d4f] text-white font-semibold flex items-center justify-center leading-none"
                        style="top: -5px; right: -7px; min-width: 15px; height: 15px; padding: 0 3px; font-size: 10px; box-shadow: 0 0 0 1.5px #001529"
                      >
                        {{ violationCount > 99 ? '99+' : violationCount }}
                      </span>
                    </span>
                    <AuditOutlined v-else />
                  </template>
                  <div class="flex items-center justify-between gap-2">
                    <span class="truncate">Nhật ký vi phạm</span>
                    <a-badge
                      v-if="!isCollapsed && violationCount > 0"
                      :count="violationCount"
                      :overflow-count="99"
                      :number-style="{ backgroundColor: '#ff4d4f', boxShadow: 'none' }"
                    />
                  </div>
                </a-menu-item>
              </a-menu-item-group>

              <a-menu-item-group :title="isCollapsed ? '' : 'Quản lý thi cử'">
                <a-menu-item key="/teacher/classes">
                  <template #icon><SolutionOutlined /></template>
                  <span>Lớp học phần</span>
                </a-menu-item>

                <a-menu-item key="/teacher/question-bank">
                  <template #icon><FolderOpenOutlined /></template>
                  <span>Ngân hàng câu hỏi</span>
                </a-menu-item>

                <a-menu-item key="/teacher/create-exam">
                  <template #icon><FormOutlined /></template>
                  <span>Tạo đề thi mới</span>
                </a-menu-item>

                <a-menu-item key="picker:leaderboard">
                  <template #icon><PieChartOutlined /></template>
                  <span>Báo cáo &amp; Phổ điểm</span>
                </a-menu-item>
              </a-menu-item-group>
            </template>

            <!-- STUDENT MENU -->
            <template v-if="auth.role === 'Student'">
              <a-menu-item-group :title="isCollapsed ? '' : 'Học tập'">
                <a-menu-item key="/student">
                  <template #icon><ScheduleOutlined /></template>
                  <span>Kỳ thi của tôi</span>
                </a-menu-item>
              </a-menu-item-group>
            </template>

            <!-- SYSTEM MENU -->
            <a-menu-item-group :title="isCollapsed ? '' : 'Hệ thống'">
              <a-menu-item v-if="isAdmin" key="/admin/users">
                <template #icon><TeamOutlined /></template>
                <span>Quản trị tài khoản</span>
              </a-menu-item>

              <a-menu-item key="/">
                <template #icon><HomeOutlined /></template>
                <span>Cổng thông tin</span>
              </a-menu-item>

              <a-menu-item key="modal:guidelines">
                <template #icon><FileProtectOutlined /></template>
                <span>Quy chế &amp; Hướng dẫn</span>
              </a-menu-item>
            </a-menu-item-group>
          </a-menu>
        </div>
      </div>
    </a-layout-sider>

    <!-- Mobile Navigation Drawer -->
    <a-drawer
      :open="isMobileMenuOpen"
      placement="left"
      :width="264"
      :closable="false"
      :body-style="{ padding: 0, backgroundColor: '#001529' }"
      class="md:hidden print:hidden"
      @close="isMobileMenuOpen = false"
    >
      <div class="flex flex-col h-full bg-[#001529] text-white">
        <div class="h-16 flex items-center justify-between px-4 border-b border-white/10 shrink-0">
          <button
            type="button"
            class="flex items-center gap-2.5 bg-transparent border-0 p-0 cursor-pointer text-left"
            @click="router.push(dashboardRoute); isMobileMenuOpen = false"
          >
            <BrandMark :size="32" class="shrink-0" />
            <div class="flex flex-col">
              <span class="text-white font-semibold text-base leading-tight">EduGuard</span>
              <span class="text-white/65 text-[11px] leading-tight mt-0.5">Khảo thí trực tuyến</span>
            </div>
          </button>
          <a-button
            type="text"
            size="small"
            class="!text-white/75 hover:!text-white"
            aria-label="Đóng thanh điều hướng"
            @click="isMobileMenuOpen = false"
          >
            Đóng
          </a-button>
        </div>

        <div class="flex-1 overflow-y-auto py-2">
          <a-menu
            theme="dark"
            mode="inline"
            :selected-keys="selectedMenuKeys"
            @click="handleMobileMenuClick"
          >
            <template v-if="isStaff">
              <a-menu-item-group title="Tổng quan">
                <a-menu-item key="/teacher">
                  <template #icon><AppstoreOutlined /></template>
                  <span>Bảng điều khiển</span>
                </a-menu-item>

                <a-menu-item key="picker:live">
                  <template #icon><DesktopOutlined /></template>
                  <div class="flex items-center justify-between gap-2">
                    <span>Giám sát trực tiếp</span>
                    <a-badge status="processing" color="#52c41a" />
                  </div>
                </a-menu-item>

                <a-menu-item key="/teacher/logs">
                  <template #icon><AuditOutlined /></template>
                  <div class="flex items-center justify-between gap-2">
                    <span>Nhật ký vi phạm</span>
                    <a-badge
                      v-if="violationCount > 0"
                      :count="violationCount"
                      :overflow-count="99"
                      :number-style="{ backgroundColor: '#ff4d4f', boxShadow: 'none' }"
                    />
                  </div>
                </a-menu-item>
              </a-menu-item-group>

              <a-menu-item-group title="Quản lý thi cử">
                <a-menu-item key="/teacher/classes">
                  <template #icon><SolutionOutlined /></template>
                  <span>Lớp học phần</span>
                </a-menu-item>

                <a-menu-item key="/teacher/question-bank">
                  <template #icon><FolderOpenOutlined /></template>
                  <span>Ngân hàng câu hỏi</span>
                </a-menu-item>

                <a-menu-item key="/teacher/create-exam">
                  <template #icon><FormOutlined /></template>
                  <span>Tạo đề thi mới</span>
                </a-menu-item>

                <a-menu-item key="picker:leaderboard">
                  <template #icon><PieChartOutlined /></template>
                  <span>Báo cáo &amp; Phổ điểm</span>
                </a-menu-item>
              </a-menu-item-group>
            </template>

            <template v-if="auth.role === 'Student'">
              <a-menu-item-group title="Học tập">
                <a-menu-item key="/student">
                  <template #icon><ScheduleOutlined /></template>
                  <span>Kỳ thi của tôi</span>
                </a-menu-item>
              </a-menu-item-group>
            </template>

            <a-menu-item-group title="Hệ thống">
              <a-menu-item v-if="isAdmin" key="/admin/users">
                <template #icon><TeamOutlined /></template>
                <span>Quản trị tài khoản</span>
              </a-menu-item>

              <a-menu-item key="/">
                <template #icon><HomeOutlined /></template>
                <span>Cổng thông tin</span>
              </a-menu-item>

              <a-menu-item key="modal:guidelines">
                <template #icon><FileProtectOutlined /></template>
                <span>Quy chế &amp; Hướng dẫn</span>
              </a-menu-item>
            </a-menu-item-group>
          </a-menu>
        </div>
      </div>
    </a-drawer>

    <!-- Main Right Layout -->
    <a-layout
      class="eduguard-main-layout min-h-screen print:!ml-0"
      :class="isCollapsed ? 'eduguard-main-collapsed' : 'eduguard-main-expanded'"
    >
      <!-- Ant Design Pro Clean White Header -->
      <a-layout-header class="eduguard-header print:hidden">
        <div class="flex items-center gap-3 min-w-0">
          <!-- Desktop Collapse Trigger -->
          <a-tooltip
            :title="isCollapsed ? 'Mở rộng thanh điều hướng (Ctrl+B)' : 'Thu gọn thanh điều hướng (Ctrl+B)'"
            placement="bottomLeft"
          >
            <a-button
              type="default"
              class="!hidden md:!inline-flex items-center justify-center !w-9 !h-9 !border-[#d9d9d9] !bg-[#fafafa] !text-[#1f1f1f] hover:!border-[#1677ff] hover:!text-[#1677ff] hover:!bg-[#e6f4ff]"
              aria-label="Thu gọn hoặc mở rộng thanh điều hướng"
              @click="toggleCollapse"
            >
              <template #icon>
                <MenuUnfoldOutlined v-if="isCollapsed" class="text-base" />
                <MenuFoldOutlined v-else class="text-base" />
              </template>
            </a-button>
          </a-tooltip>

          <!-- Mobile Drawer Trigger -->
          <a-button
            type="text"
            class="md:!hidden !inline-flex items-center justify-center !w-9 !h-9"
            aria-label="Mở thanh điều hướng"
            @click="isMobileMenuOpen = true"
          >
            <template #icon>
              <MenuOutlined class="text-base" />
            </template>
          </a-button>

          <!-- Breadcrumb / Current Page Title -->
          <div class="flex items-center gap-2 min-w-0">
            <a-breadcrumb class="hidden sm:block">
              <a-breadcrumb-item>
                <router-link :to="dashboardRoute">EduGuard</router-link>
              </a-breadcrumb-item>
              <a-breadcrumb-item v-if="pageBreadcrumb.section">
                {{ pageBreadcrumb.section }}
              </a-breadcrumb-item>
              <a-breadcrumb-item>{{ pageBreadcrumb.title }}</a-breadcrumb-item>
            </a-breadcrumb>
            <span class="sm:hidden font-semibold text-sm text-[#1f1f1f] truncate">
              {{ pageBreadcrumb.title }}
            </span>
          </div>
        </div>

        <!-- Header Right Actions -->
        <div class="flex items-center gap-3 shrink-0">
          <a-tooltip v-if="isStaff" title="Nhật ký vi phạm">
            <a-badge :count="violationCount" :overflow-count="99" size="small">
              <a-button
                type="text"
                shape="circle"
                aria-label="Xem nhật ký vi phạm"
                @click="router.push('/teacher/logs')"
              >
                <template #icon><BellOutlined /></template>
              </a-button>
            </a-badge>
          </a-tooltip>

          <a-dropdown placement="bottomRight" :trigger="['click']">
            <button
              type="button"
              class="flex items-center gap-2.5 pl-1.5 pr-3 sm:pr-3.5 py-1 rounded-full bg-white border border-[#e5e7eb] hover:border-[#1677ff]/50 hover:bg-[#fafafa] shadow-[0_1px_2px_rgba(0,0,0,0.03)] transition-all cursor-pointer"
              aria-label="Tài khoản người dùng"
            >
              <a-avatar
                v-if="auth.avatarUrl"
                :src="resolveMediaUrl(auth.avatarUrl)"
                :size="32"
                class="shrink-0"
              />
              <a-avatar
                v-else
                :size="32"
                class="shrink-0 font-semibold"
                style="background: linear-gradient(135deg, #0b3c5d 0%, #1677ff 100%); color: #ffffff"
              >
                {{ auth.fullName?.charAt(0)?.toUpperCase() || 'U' }}
              </a-avatar>
              <div class="hidden sm:flex flex-col text-left leading-tight">
                <span class="text-[13px] font-semibold text-[#1f1f1f] max-w-[160px] truncate">
                  {{ auth.fullName }}
                </span>
                <span class="text-[11px] text-[#8c8c8c]">
                  {{ roleLabel }}
                </span>
              </div>
              <DownOutlined class="hidden sm:inline-flex text-[11px] text-[#8c8c8c] ml-0.5 shrink-0" />
            </button>

            <template #overlay>
              <a-menu @click="handleUserMenuClick">
                <a-menu-item key="profile">
                  <template #icon><UserOutlined /></template>
                  <span>Hồ sơ cá nhân</span>
                </a-menu-item>
                <a-menu-item key="guidelines">
                  <template #icon><FileProtectOutlined /></template>
                  <span>Quy chế &amp; Hướng dẫn</span>
                </a-menu-item>
                <a-menu-divider />
                <a-menu-item key="logout" danger>
                  <template #icon><LogoutOutlined /></template>
                  <span>Đăng xuất</span>
                </a-menu-item>
              </a-menu>
            </template>
          </a-dropdown>
        </div>
      </a-layout-header>

      <!-- Main Page Content -->
      <a-layout-content class="p-3 sm:p-5 md:p-6 bg-[#f5f5f5] min-w-0">
        <div class="max-w-7xl mx-auto space-y-6 w-full min-w-0">
          <slot><router-view /></slot>
        </div>
      </a-layout-content>
    </a-layout>

    <!-- QUICK EXAM PICKER MODAL -->
    <a-modal
      v-model:open="showExamPickerModal"
      :width="680"
      :footer="null"
      centered
      destroy-on-close
    >
      <template #title>
        <div class="flex items-center gap-3 pr-6">
          <div
            class="w-9 h-9 rounded-lg flex items-center justify-center shrink-0"
            :class="pickerTarget === 'live' ? 'bg-[#f6ffed] text-[#52c41a] border border-[#b7eb8f]' : 'bg-[#e6f4ff] text-[#1677ff] border border-[#91caff]'"
          >
            <DesktopOutlined v-if="pickerTarget === 'live'" class="text-base" />
            <PieChartOutlined v-else class="text-base" />
          </div>
          <div>
            <div class="text-base font-semibold text-[#1f1f1f] leading-snug">
              {{ pickerTarget === 'live' ? 'Chọn phòng thi giám sát trực tiếp' : 'Chọn đề thi xem báo cáo & phổ điểm' }}
            </div>
            <div class="text-xs font-normal text-[#8c8c8c] mt-0.5">
              {{ pickerTarget === 'live' ? 'Theo dõi máy quay, màn hình và cảnh báo theo thời gian thực' : 'Xem bảng điểm, phổ điểm chuẩn và phân tích câu hỏi' }}
            </div>
          </div>
        </div>
      </template>

      <div class="space-y-4 pt-2">
        <!-- Search & Filter Bar -->
        <div class="space-y-3">
          <a-input
            v-model:value="examSearchQuery"
            placeholder="Tìm theo tên đề thi, mã lớp hoặc mã vào thi..."
            allow-clear
          >
            <template #prefix>
              <SearchOutlined class="text-[#8c8c8c]" />
            </template>
          </a-input>

          <a-segmented
            v-model:value="pickerStatusFilter"
            :options="pickerFilterOptions"
          />
        </div>

        <!-- Exam List (fixed height so switching tabs/searching never jumps the modal) -->
        <div class="h-[min(360px,48vh)] overflow-y-auto pr-1">
          <div v-if="isLoadingExams" class="h-full flex flex-col items-center justify-center gap-3">
            <a-spin />
            <span class="text-sm text-[#8c8c8c]">Đang tải danh sách đề thi của bạn...</span>
          </div>

          <div
            v-else-if="filteredPickerExams.length === 0"
            class="h-full flex items-center justify-center"
          >
            <a-empty description="Không tìm thấy ca thi phù hợp">
              <a-button
                type="primary"
                @click="showExamPickerModal = false; router.push('/teacher/create-exam')"
              >
                Tạo đề thi mới
              </a-button>
            </a-empty>
          </div>

          <div v-else class="space-y-2.5">
            <div
              v-for="exam in filteredPickerExams"
              :key="exam.id"
              class="group bg-white border border-[#f0f0f0] hover:border-[#1677ff] rounded-lg p-3.5 cursor-pointer transition-all flex items-center justify-between gap-3"
              @click="navigateFromPicker(exam.id)"
            >
              <div class="flex items-center gap-3 min-w-0 flex-1">
                <div
                  class="w-10 h-10 rounded-lg shrink-0 flex items-center justify-center border"
                  :class="
                    (exam.activeSessionsCount || 0) > 0
                      ? 'bg-[#f6ffed] border-[#b7eb8f] text-[#52c41a]'
                      : pickerTarget === 'live'
                        ? 'bg-[#fafafa] border-[#f0f0f0] text-[#595959]'
                        : 'bg-[#e6f4ff] border-[#91caff] text-[#1677ff]'
                  "
                >
                  <DesktopOutlined v-if="pickerTarget === 'live'" class="text-base" />
                  <PieChartOutlined v-else class="text-base" />
                </div>

                <div class="min-w-0 flex-1">
                  <div class="flex items-center gap-2 flex-wrap">
                    <span class="text-sm font-semibold text-[#1f1f1f] group-hover:text-[#1677ff] transition-colors truncate">
                      {{ exam.title }}
                    </span>
                    <a-tag :color="getExamTimeStatus(exam).tagColor" class="!m-0">
                      {{ getExamTimeStatus(exam).label }}
                    </a-tag>
                    <a-tag v-if="exam.courseClassCode" class="!m-0">
                      {{ exam.courseClassCode }}
                    </a-tag>
                  </div>

                  <div class="flex items-center gap-2 flex-wrap mt-1 text-xs text-[#8c8c8c]">
                    <span class="font-medium text-[#1f1f1f] bg-[#fafafa] border border-[#f0f0f0] px-1.5 py-0.5 rounded">
                      Mã: {{ exam.accessCode }}
                    </span>
                    <template v-if="isAdmin && exam.createdByName">
                      <span>•</span>
                      <span class="text-[#595959] font-medium">
                        GV: {{ exam.createdByName }}<span v-if="exam.createdByUsername" class="text-[#8c8c8c] font-normal"> (@{{ exam.createdByUsername }})</span>
                      </span>
                    </template>
                    <span>•</span>
                    <span class="num">{{ exam.durationMinutes }} phút</span>
                    <span>•</span>
                    <span class="num">{{ exam.questions?.length ?? 0 }} câu hỏi</span>
                    <span>•</span>
                    <span v-if="(exam.activeSessionsCount || 0) > 0" class="font-semibold text-[#52c41a] num">
                      {{ exam.activeSessionsCount }} sinh viên đang thi
                    </span>
                    <span v-else class="num">
                      {{ exam.sessionsCount ?? 0 }} lượt thi
                    </span>
                  </div>
                </div>
              </div>

              <a-button type="primary" size="small" class="shrink-0">
                {{ pickerTarget === 'live' ? 'Giám sát' : 'Mở báo cáo' }}
                <RightOutlined />
              </a-button>
            </div>
          </div>
        </div>

        <!-- Footer -->
        <div class="pt-3 border-t border-[#f0f0f0] flex items-center justify-between text-xs text-[#8c8c8c]">
          <span>
            Hiển thị <strong class="text-[#1f1f1f] num">{{ filteredPickerExams.length }}</strong> / <span class="num">{{ examsList.length }}</span> đề thi
          </span>
          <div class="flex items-center gap-2">
            <a-button
              size="small"
              @click="showExamPickerModal = false; router.push('/teacher/create-exam')"
            >
              Tạo đề mới
            </a-button>
            <a-button size="small" @click="showExamPickerModal = false">
              Đóng
            </a-button>
          </div>
        </div>
      </div>
    </a-modal>

    <!-- GUIDELINES MODAL -->
    <a-modal
      v-model:open="showGuidelinesModal"
      title="Quy chế phòng thi & Tiêu chuẩn EduGuard"
      :width="760"
      centered
    >
      <div class="space-y-4 max-h-[65vh] overflow-y-auto pr-1 text-sm">
        <a-alert
          type="info"
          show-icon
          message="Hướng dẫn dành cho Cán bộ coi thi và Thí sinh tham gia kỳ thi trực tuyến"
        />

        <a-card size="small" title="1. Khuôn mặt và góc đặt máy quay">
          <ul class="list-disc list-inside space-y-1.5 text-[#595959] m-0">
            <li>Thí sinh cần ngồi thẳng, giữ khuôn mặt ở chính giữa khung hình suốt quá trình làm bài.</li>
            <li>Không đeo kính đen, khẩu trang, nón hoặc che khuất các đặc trưng mắt, mũi, miệng.</li>
            <li>Hệ thống đối chiếu đặc trưng khuôn mặt với ảnh thẻ gốc để xác thực danh tính thí sinh.</li>
            <li>Đảm bảo đủ ánh sáng, tránh ngược sáng hoặc nguồn sáng chói phía sau gây tối khuôn mặt.</li>
          </ul>
        </a-card>

        <a-card size="small" title="2. Hành vi bất thường được ghi nhận tự động">
          <div class="grid grid-cols-1 sm:grid-cols-2 gap-3 text-xs">
            <div class="p-3 bg-[#fff2f0] border border-[#ffccc7] rounded-md">
              <div class="font-semibold text-[#cf1322] mb-1">Quay mặt đi hướng khác</div>
              <div class="text-[#595959]">Ngoảnh mặt sang trái, phải hoặc cúi xuống quá 3 giây liên tục sẽ ghi nhận 1 lần cảnh báo.</div>
            </div>
            <div class="p-3 bg-[#fff2f0] border border-[#ffccc7] rounded-md">
              <div class="font-semibold text-[#cf1322] mb-1">Rời khỏi khung hình</div>
              <div class="text-[#595959]">Không phát hiện khuôn mặt trong khung hình quá 2 giây sẽ tự động chụp ảnh bằng chứng.</div>
            </div>
            <div class="p-3 bg-[#fff2f0] border border-[#ffccc7] rounded-md">
              <div class="font-semibold text-[#cf1322] mb-1">Nhiều người trong phòng</div>
              <div class="text-[#595959]">Phát hiện từ 2 khuôn mặt trở lên trong cùng khung hình lập tức gửi cảnh báo tới Giám thị.</div>
            </div>
            <div class="p-3 bg-[#fff2f0] border border-[#ffccc7] rounded-md">
              <div class="font-semibold text-[#cf1322] mb-1">Thiết bị lạ và điện thoại</div>
              <div class="text-[#595959]">Phát hiện hành vi sử dụng điện thoại di động, tài liệu ghi chép hoặc tai nghe không được phép.</div>
            </div>
          </div>
        </a-card>

        <a-card size="small" title="3. Giám sát môi trường trình duyệt">
          <ul class="list-disc list-inside space-y-1.5 text-[#595959] m-0">
            <li>Bắt buộc duy trì chế độ toàn màn hình; thoát toàn màn hình sẽ bị ghi vào nhật ký vi phạm.</li>
            <li>Nghiêm cấm chuyển thẻ trình duyệt, chuyển cửa sổ hoặc mở ứng dụng khác trong lúc làm bài.</li>
            <li>Vô hiệu hóa thao tác sao chép, dán nội dung và mở công cụ kiểm tra trình duyệt.</li>
          </ul>
        </a-card>

        <a-card size="small" title="4. Hệ thống đo lường chất lượng đề thi">
          <p class="text-[#595959] mb-2">
            Sau khi kết thúc ca thi, hệ thống tự động phân tích độ tin cậy và độ giá trị của từng câu hỏi:
          </p>
          <div class="grid grid-cols-1 sm:grid-cols-3 gap-2.5 text-xs">
            <div class="p-2.5 bg-[#fafafa] rounded-md border border-[#f0f0f0]">
              <div class="font-semibold text-[#52c41a]">Độ khó câu hỏi</div>
              <div class="text-[#8c8c8c] mt-0.5">Tỷ lệ thí sinh trả lời đúng từ 0,25 đến 0,75 là câu hỏi đạt chuẩn phân hóa.</div>
            </div>
            <div class="p-2.5 bg-[#fafafa] rounded-md border border-[#f0f0f0]">
              <div class="font-semibold text-[#1677ff]">Độ phân biệt</div>
              <div class="text-[#8c8c8c] mt-0.5">Chỉ số từ 0,40 trở lên là rất tốt; dưới 0,20 cần xem xét chỉnh sửa câu hỏi.</div>
            </div>
            <div class="p-2.5 bg-[#fafafa] rounded-md border border-[#f0f0f0]">
              <div class="font-semibold text-[#1f1f1f]">Độ tương quan</div>
              <div class="text-[#8c8c8c] mt-0.5">Đo lường mức độ mỗi câu hỏi đóng góp vào tổng điểm bài thi.</div>
            </div>
          </div>
        </a-card>
      </div>

      <template #footer>
        <a-button type="primary" @click="showGuidelinesModal = false">
          Tôi đã hiểu quy chế
        </a-button>
      </template>
    </a-modal>
  </a-layout>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import { useToast } from 'vue-toastification'
import api, { resolveMediaUrl } from '../api/axios'
import BrandMark from './BrandMark.vue'
import {
  AppstoreOutlined,
  DoubleRightOutlined,
  DesktopOutlined,
  AuditOutlined,
  BellOutlined,
  SolutionOutlined,
  FolderOpenOutlined,
  FormOutlined,
  PieChartOutlined,
  ScheduleOutlined,
  TeamOutlined,
  HomeOutlined,
  FileProtectOutlined,
  MenuFoldOutlined,
  MenuUnfoldOutlined,
  MenuOutlined,
  UserOutlined,
  LogoutOutlined,
  SearchOutlined,
  RightOutlined,
  DownOutlined,
} from '@ant-design/icons-vue'

const auth = useAuthStore()
const router = useRouter()
const route = useRoute()
const toast = useToast()

const isStaff = computed(() => auth.role === 'Teacher' || auth.role === 'Admin')
const isAdmin = computed(() => auth.role === 'Admin')

const roleLabel = computed(() => {
  if (auth.role === 'Admin') return 'Quản trị viên'
  if (auth.role === 'Teacher') return 'Giám thị'
  return 'Thí sinh'
})

const dashboardRoute = computed(() => {
  if (isStaff.value) return '/teacher'
  if (auth.role === 'Student') return '/student'
  return '/'
})

const isMobileMenuOpen = ref(false)
const isCollapsed = ref(localStorage.getItem('edu_sidebar_collapsed') === 'true')

const toggleCollapse = () => {
  isCollapsed.value = !isCollapsed.value
  localStorage.setItem('edu_sidebar_collapsed', isCollapsed.value ? 'true' : 'false')
}

const handleBrandClick = () => {
  if (isCollapsed.value && window.innerWidth >= 768) {
    toggleCollapse()
    return
  }
  router.push(dashboardRoute.value)
}

const handleGlobalKeydown = (e: KeyboardEvent) => {
  if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'b') {
    e.preventDefault()
    toggleCollapse()
  }
}

const isLiveRoute = computed(() => route.path.includes('/teacher/exam/') && route.path.includes('/live'))
const isLeaderboardRoute = computed(() => route.path.includes('/teacher/exam/') && route.path.includes('/leaderboard'))

const selectedMenuKeys = computed<string[]>(() => {
  if (isLiveRoute.value) return ['picker:live']
  if (isLeaderboardRoute.value) return ['picker:leaderboard']
  return [route.path]
})

const pageBreadcrumb = computed<{ section?: string; title: string }>(() => {
  switch (route.name) {
    case 'TeacherDashboard':
      return { section: 'Tổng quan', title: 'Bảng điều khiển' }
    case 'TeacherCheatingLogs':
      return { section: 'Tổng quan', title: 'Nhật ký vi phạm' }
    case 'TeacherClasses':
      return { section: 'Quản lý thi cử', title: 'Lớp học phần' }
    case 'TeacherQuestionBank':
      return { section: 'Quản lý thi cử', title: 'Ngân hàng câu hỏi' }
    case 'ExamBuilder':
      return { section: 'Quản lý thi cử', title: 'Tạo đề thi mới' }
    case 'TeacherLiveMonitoring':
      return { section: 'Tổng quan', title: 'Giám sát trực tiếp' }
    case 'TeacherLeaderboard':
      return { section: 'Quản lý thi cử', title: 'Báo cáo & Phổ điểm' }
    case 'TeacherIncidentReport':
      return { section: 'Tổng quan', title: 'Biên bản vi phạm' }
    case 'StudentDashboard':
      return { section: 'Học tập', title: 'Kỳ thi của tôi' }
    case 'ExamResult':
      return { section: 'Học tập', title: 'Kết quả bài thi' }
    case 'AdminUsers':
      return { section: 'Hệ thống', title: 'Quản trị tài khoản' }
    case 'Profile':
      return { section: 'Tài khoản', title: 'Hồ sơ cá nhân' }
    default:
      return { title: 'Khảo thí trực tuyến' }
  }
})

// Violation Badges Counter (Auto sync every 30s)
const violationCount = ref<number>(0)
let violationTimer: ReturnType<typeof setInterval> | null = null

const fetchViolationCount = async () => {
  if (!isStaff.value) return
  try {
    const res = await api.get('/CheatingLog/count')
    const count = res.data?.totalCheating ?? res.data?.TotalCheating ?? 0
    violationCount.value = Number(count) || 0
  } catch {
    try {
      const fallback = await api.get('/CheatingLog')
      violationCount.value = Array.isArray(fallback.data) ? fallback.data.length : 0
    } catch {
      // Silently continue
    }
  }
}

// Quick Exam Picker Modal
const showExamPickerModal = ref(false)
const pickerTarget = ref<'live' | 'leaderboard'>('live')
const examsList = ref<any[]>([])
const isLoadingExams = ref(false)
const examSearchQuery = ref('')
const pickerStatusFilter = ref<'all' | 'open' | 'active'>('all')

const getExamTimeStatus = (exam: any) => {
  const now = Date.now()
  const start = exam.startTime ? new Date(exam.startTime).getTime() : 0
  const end = exam.endTime ? new Date(exam.endTime).getTime() : 0
  if (start && now < start) {
    return { key: 'upcoming', label: 'Sắp mở', tagColor: 'warning' }
  }
  if (end && now > end) {
    return { key: 'closed', label: 'Đã đóng', tagColor: 'default' }
  }
  return { key: 'open', label: 'Đang mở', tagColor: 'success' }
}

const openPickerExamsCount = computed(() =>
  examsList.value.filter(e => getExamTimeStatus(e).key === 'open').length
)

const livePickerExamsCount = computed(() =>
  examsList.value.filter(e => (e.activeSessionsCount || 0) > 0).length
)

const pickerFilterOptions = computed(() => {
  const opts = [
    { value: 'all', label: `Tất cả (${examsList.value.length})` },
    { value: 'open', label: `Đang mở (${openPickerExamsCount.value})` }
  ]
  if (livePickerExamsCount.value > 0) {
    opts.push({ value: 'active', label: `Có sinh viên đang thi (${livePickerExamsCount.value})` })
  }
  return opts
})

const openExamPicker = async (target: 'live' | 'leaderboard') => {
  pickerTarget.value = target
  examSearchQuery.value = ''
  pickerStatusFilter.value = 'all'
  showExamPickerModal.value = true
  isLoadingExams.value = true

  try {
    const res = await api.get('/Exam')
    examsList.value = res.data || []
  } catch (err) {
    console.error('Không thể tải danh sách đề thi:', err)
  } finally {
    isLoadingExams.value = false
  }
}

const filteredPickerExams = computed(() => {
  let list = examsList.value
  if (pickerStatusFilter.value === 'open') {
    list = list.filter(e => getExamTimeStatus(e).key === 'open')
  } else if (pickerStatusFilter.value === 'active') {
    list = list.filter(e => (e.activeSessionsCount || 0) > 0)
  }
  if (!examSearchQuery.value.trim()) return list
  const q = examSearchQuery.value.toLowerCase().trim()
  return list.filter(
    e =>
      (e.title && e.title.toLowerCase().includes(q)) ||
      (e.accessCode && String(e.accessCode).toLowerCase().includes(q)) ||
      (e.courseClassCode && e.courseClassCode.toLowerCase().includes(q)) ||
      (e.createdByName && e.createdByName.toLowerCase().includes(q)) ||
      (e.createdByUsername && e.createdByUsername.toLowerCase().includes(q))
  )
})

const navigateFromPicker = (examId: number) => {
  showExamPickerModal.value = false
  if (pickerTarget.value === 'live') {
    router.push(`/teacher/exam/${examId}/live`)
  } else {
    router.push(`/teacher/exam/${examId}/leaderboard`)
  }
}

// Guidelines Modal
const showGuidelinesModal = ref(false)

const handleMenuAction = (key: string) => {
  if (key === 'picker:live') {
    openExamPicker('live')
    return
  }
  if (key === 'picker:leaderboard') {
    openExamPicker('leaderboard')
    return
  }
  if (key === 'modal:guidelines') {
    showGuidelinesModal.value = true
    return
  }
  if (key.startsWith('/')) {
    router.push(key)
  }
}

const handleMenuClick = ({ key }: { key: string | number }) => {
  handleMenuAction(String(key))
}

const handleMobileMenuClick = ({ key }: { key: string | number }) => {
  isMobileMenuOpen.value = false
  handleMenuAction(String(key))
}

const handleUserMenuClick = ({ key }: { key: string | number }) => {
  const action = String(key)
  if (action === 'profile') {
    router.push('/profile')
  } else if (action === 'guidelines') {
    showGuidelinesModal.value = true
  } else if (action === 'logout') {
    logout()
  }
}

watch(
  () => route.path,
  () => {
    isMobileMenuOpen.value = false
  }
)

onMounted(() => {
  window.addEventListener('keydown', handleGlobalKeydown)
  fetchViolationCount()
  violationTimer = setInterval(fetchViolationCount, 30000)
})

onUnmounted(() => {
  window.removeEventListener('keydown', handleGlobalKeydown)
  if (violationTimer) clearInterval(violationTimer)
})

const logout = () => {
  auth.logout()
  toast.info('Đã đăng xuất thành công.')
  router.push('/login')
}
</script>

<style scoped>
.eduguard-sider {
  position: fixed !important;
  top: 0;
  left: 0;
  bottom: 0;
  height: 100vh;
  z-index: 30;
  background: #001529 !important;
  box-shadow: 2px 0 8px 0 rgba(0, 21, 41, 0.12);
}

.eduguard-main-layout {
  transition: margin-left 0.2s cubic-bezier(0.2, 0, 0, 1);
  min-width: 0;
}

@media (min-width: 768px) {
  .eduguard-main-expanded {
    margin-left: 256px;
  }

  .eduguard-main-collapsed {
    margin-left: 80px;
  }
}

.eduguard-header {
  position: sticky;
  top: 0;
  z-index: 20;
  height: 64px;
  line-height: 64px;
  padding: 0 20px;
  background: #ffffff !important;
  border-bottom: 1px solid #f0f0f0;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
}

.eduguard-sider-scroll {
  scrollbar-width: none;
  -ms-overflow-style: none;
}

.eduguard-sider-scroll::-webkit-scrollbar {
  display: none;
  width: 0;
  height: 0;
}

/* Smooth hover swap: BrandMark <-> Expand Chevron when collapsed */
.sider-logo-mark,
.sider-logo-expand {
  transition: opacity 0.16s ease, transform 0.16s ease;
}

.sider-logo-expand {
  opacity: 0;
  transform: scale(0.85);
}

.eduguard-brand-btn:hover .sider-logo-mark-collapsed {
  opacity: 0;
  transform: scale(0.85);
}

.eduguard-brand-btn:hover .sider-logo-expand {
  opacity: 1;
  transform: scale(1);
}

/* High-contrast crisp Ant Design dark menu items & collapsed icon rail */
.eduguard-sider-menu :deep(.ant-menu-item) {
  color: rgba(255, 255, 255, 0.88) !important;
}

.eduguard-sider-menu :deep(.ant-menu-item:hover) {
  color: #ffffff !important;
  background-color: rgba(255, 255, 255, 0.14) !important;
}

.eduguard-sider-menu :deep(.ant-menu-item-selected) {
  color: #ffffff !important;
  background-color: #1677ff !important;
}

/* Clean Ant Design menu group styling (hide truncated group titles when collapsed, show crisp 1px divider instead) */
.eduguard-sider-menu :deep(.ant-menu-item-group-title) {
  font-size: 11px;
  font-weight: 600;
  letter-spacing: 0.03em;
  text-transform: uppercase;
  color: rgba(255, 255, 255, 0.6);
  padding: 12px 16px 6px;
  transition: all 0.2s ease;
}

.eduguard-sider-menu.ant-menu-inline-collapsed :deep(.ant-menu-item-group-title) {
  height: 1px !important;
  min-height: 0 !important;
  padding: 0 !important;
  margin: 10px 18px !important;
  background: rgba(255, 255, 255, 0.22);
  font-size: 0 !important;
  line-height: 0 !important;
  overflow: hidden !important;
}

.eduguard-sider-menu.ant-menu-inline-collapsed :deep(.ant-menu-item-group:first-child .ant-menu-item-group-title) {
  display: none !important;
}

.eduguard-sider-menu.ant-menu-inline-collapsed :deep(.ant-menu-item) {
  padding-inline: 0 !important;
  display: flex;
  align-items: center;
  justify-content: center;
  overflow: visible !important;
}

.eduguard-sider-menu.ant-menu-inline-collapsed :deep(.ant-menu-item .anticon) {
  font-size: 18px !important;
  color: rgba(255, 255, 255, 0.9) !important;
}

.eduguard-sider-menu.ant-menu-inline-collapsed :deep(.ant-menu-item-selected .anticon),
.eduguard-sider-menu.ant-menu-inline-collapsed :deep(.ant-menu-item:hover .anticon) {
  color: #ffffff !important;
}

.eduguard-sider-menu.ant-menu-inline-collapsed :deep(.ant-menu-item .ant-menu-title-content) {
  display: none !important;
}
</style>
