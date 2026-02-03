<%@ Page Title="طلباتي" Language="C#" MasterPageFile="~/Master.Master" AutoEventWireup="true" CodeBehind="MyRequests.aspx.cs" Inherits="WestMWS.MyRequests" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>طلباتي - WestMWS</title>
    <style>
        .requests-container {
            background: white;
            padding: 30px;
            border-radius: 10px;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.08);
        }

        .filter-section {
            display: flex;
            gap: 20px;
            margin-bottom: 30px;
            flex-wrap: wrap;
        }

        .filter-group {
            flex: 1;
            min-width: 200px;
        }

        .filter-group label {
            display: block;
            margin-bottom: 8px;
            font-weight: 600;
            color: #333;
            font-size: 14px;
        }

        .filter-group select,
        .filter-group input {
            width: 100%;
            padding: 10px;
            border: 2px solid #e0e0e0;
            border-radius: 6px;
            font-size: 14px;
        }

        .filter-group select:focus,
        .filter-group input:focus {
            outline: none;
            border-color: #667eea;
        }

        .filter-btn {
            background-color: #667eea;
            color: white;
            border: none;
            padding: 10px 20px;
            border-radius: 6px;
            cursor: pointer;
            font-size: 14px;
            font-weight: 600;
            align-self: flex-end;
            transition: all 0.3s;
        }

        .filter-btn:hover {
            background-color: #5568d3;
        }

        .request-card {
            background: white;
            border: 1px solid #e0e0e0;
            border-radius: 8px;
            padding: 20px;
            margin-bottom: 15px;
            transition: all 0.3s;
        }

        .request-card:hover {
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.1);
            border-color: #667eea;
        }

        .request-header {
            display: flex;
            justify-content: space-between;
            align-items: start;
            margin-bottom: 15px;
            border-bottom: 1px solid #f0f0f0;
            padding-bottom: 15px;
        }

        .request-id {
            font-size: 18px;
            font-weight: 700;
            color: #667eea;
        }

        .request-status {
            padding: 6px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 600;
        }

        .status-pending {
            background-color: #fff3e0;
            color: #e65100;
        }

        .status-in-progress {
            background-color: #e3f2fd;
            color: #0d47a1;
        }

        .status-completed {
            background-color: #e8f5e9;
            color: #2e7d32;
        }

        .status-failed {
            background-color: #ffebee;
            color: #c62828;
        }

        .request-details {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 15px;
            margin-bottom: 15px;
        }

        .detail-item {
            font-size: 14px;
        }

        .detail-label {
            color: #999;
            font-size: 12px;
            margin-bottom: 3px;
        }

        .detail-value {
            color: #333;
            font-weight: 600;
        }

        .request-problem {
            background-color: #f5f5f5;
            padding: 12px;
            border-radius: 6px;
            margin-bottom: 15px;
            font-size: 14px;
            color: #333;
            border-right: 3px solid #667eea;
        }

        .request-actions {
            display: flex;
            gap: 10px;
            justify-content: flex-end;
        }

        .btn-small {
            padding: 8px 15px;
            border: none;
            border-radius: 6px;
            font-size: 13px;
            cursor: pointer;
            font-weight: 600;
            text-decoration: none;
            display: inline-block;
            transition: all 0.3s;
        }

        .btn-view {
            background-color: #2196f3;
            color: white;
        }

        .btn-view:hover {
            background-color: #1976d2;
        }

        .btn-edit {
            background-color: #ff9800;
            color: white;
        }

        .btn-edit:hover {
            background-color: #f57c00;
        }

        .btn-cancel {
            background-color: #f44336;
            color: white;
        }

        .btn-cancel:hover {
            background-color: #da190b;
        }

        .empty-state {
            text-align: center;
            padding: 60px 20px;
            color: #999;
        }

        .empty-state-icon {
            font-size: 64px;
            margin-bottom: 20px;
        }

        .empty-state-text {
            font-size: 18px;
            margin-bottom: 10px;
        }

        .pagination-container {
            display: flex;
            justify-content: center;
            gap: 10px;
            margin-top: 30px;
            flex-wrap: wrap;
        }

        .pagination-btn {
            padding: 8px 12px;
            border: 1px solid #e0e0e0;
            border-radius: 4px;
            cursor: pointer;
            background-color: white;
            color: #667eea;
            font-weight: 600;
            transition: all 0.3s;
        }

        .pagination-btn:hover {
            background-color: #667eea;
            color: white;
        }

        .pagination-btn.active {
            background-color: #667eea;
            color: white;
        }

        @media (max-width: 768px) {
            .request-card {
                padding: 15px;
            }

            .request-details {
                grid-template-columns: 1fr;
            }

            .request-actions {
                flex-wrap: wrap;
            }

            .filter-section {
                flex-direction: column;
            }

            .filter-btn {
                align-self: stretch;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="page-header">
        <h1>📋 طلباتي</h1>
        <p>عرض ومتابعة جميع طلبات الصيانة الخاصة بك</p>
    </div>

    <div class="requests-container">
        <!-- قسم التصفية -->
        <div class="filter-section">
            <div class="filter-group">
                <label>الحالة</label>
                <asp:DropDownList ID="ddlStatusFilter" runat="server">
                    <asp:ListItem Value="">-- جميع الحالات --</asp:ListItem>
                    <asp:ListItem Value="PENDING">⏳ قيد الانتظار</asp:ListItem>
                    <asp:ListItem Value="IN_PROGRESS">🔄 قيد المعالجة</asp:ListItem>
                    <asp:ListItem Value="COMPLETED">✅ مكتملة</asp:ListItem>
                    <asp:ListItem Value="FAILED">❌ ملغاة</asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="filter-group">
                <label>نوع الجهاز</label>
                <asp:DropDownList ID="ddlDeviceFilter" runat="server">
                    <asp:ListItem Value="">-- جميع الأجهزة --</asp:ListItem>
                    <asp:ListItem Value="PC">🖥️ جهاز كمبيوتر</asp:ListItem>
                    <asp:ListItem Value="LAPTOP">💻 حاسوب محمول</asp:ListItem>
                    <asp:ListItem Value="PRINTER">🖨️ طابعة</asp:ListItem>
                    <asp:ListItem Value="SCANNER">📠 ماسح ضوئي</asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="filter-group">
                <label>البحث برقم الطلب</label>
                <asp:TextBox ID="txtSearchRequest" runat="server" placeholder="أدخل رقم الطلب..."></asp:TextBox>
            </div>

            <asp:Button ID="btnSearch" runat="server" Text="🔍 بحث" 
                CssClass="filter-btn" OnClick="btnSearch_Click" />
        </div>

        <!-- رسالة التنبيه -->
        <asp:Panel ID="pnlMessage" runat="server" Visible="false">
            <asp:Label ID="lblMessage" runat="server" CssClass="alert"></asp:Label>
        </asp:Panel>

        <!-- قائمة الطلبات -->
        <asp:Panel ID="pnlRequests" runat="server" Visible="false">
            <asp:Repeater ID="rptRequests" runat="server" OnItemDataBound="rptRequests_ItemDataBound">
                <ItemTemplate>
                    <div class="request-card">
                        <div class="request-header">
                            <div class="request-id">#<%# Eval("REQUEST_ID") %></div>
                            <span class='request-status status-<%# GetStatusCSSClass(Eval("STATUS_NAME").ToString()) %>'>
                                <%# Eval("STATUS_NAME") %>
                            </span>
                        </div>

                        <div class="request-details">
                            <div class="detail-item">
                                <div class="detail-label">🏢 الإدارة</div>
                                <div class="detail-value"><%# Eval("DEPT_NAME") %></div>
                            </div>

                            <div class="detail-item">
                                <div class="detail-label">💻 نوع الجهاز</div>
                                <div class="detail-value"><%# Eval("DEVICE_TYPE") %></div>
                            </div>

                            <div class="detail-item">
                                <div class="detail-label">📅 تاريخ الإنشاء</div>
                                <div class="detail-value"><%# Eval("CREATED_DATE", "{0:dd/MM/yyyy}") %></div>
                            </div>

                            <div class="detail-item">
                                <div class="detail-label">⚡ الأولوية</div>
                                <div class="detail-value"><%# GetPriorityText(Eval("PRIORITY").ToString()) %></div>
                            </div>
                        </div>

                        <div class="request-problem">
                            <strong>📝 المشكلة:</strong> <%# Eval("PROBLEM_DESCRIPTION") %>
                        </div>

                        <div class="request-actions">
                            <asp:HyperLink ID="hlView" runat="server" 
                                NavigateUrl='<%# "~/RequestDetails.aspx?id=" + Eval("REQUEST_ID") %>'
                                CssClass="btn-small btn-view" Text="👁️ عرض التفاصيل"></asp:HyperLink>

                            <asp:LinkButton ID="lbCancel" runat="server" 
                                CssClass="btn-small btn-cancel"
                                CommandArgument='<%# Eval("REQUEST_ID") %>'
                                OnCommand="lbCancel_Command"
                                OnClientClick="return confirm('هل أنت متأكد من إلغاء هذا الطلب؟');">
                                ❌ إلغاء الطلب
                            </asp:LinkButton>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </asp:Panel>

        <!-- حالة خالية -->
        <asp:Panel ID="pnlEmpty" runat="server" Visible="true">
            <div class="empty-state">
                <div class="empty-state-icon">📭</div>
                <div class="empty-state-text">لا توجد طلبات</div>
                <p>لم تقم بإنشاء أي طلبات صيانة حتى الآن</p>
                <asp:HyperLink ID="hlAddRequest" runat="server" NavigateUrl="~/AddRequest.aspx" 
                    CssClass="btn-small btn-view" Text="➕ إنشاء طلب جديد"></asp:HyperLink>
            </div>
        </asp:Panel>

        <!-- الترقيم -->
        <div class="pagination-container" id="paginationContainer" runat="server" visible="false">
            <asp:LinkButton ID="lbFirst" runat="server" CssClass="pagination-btn" 
                OnClick="PaginationButton_Click" CommandName="First">⏮ الأولى</asp:LinkButton>
            <asp:LinkButton ID="lbPrevious" runat="server" CssClass="pagination-btn" 
                OnClick="PaginationButton_Click" CommandName="Previous">⬅ السابقة</asp:LinkButton>

            <asp:Repeater ID="rptPages" runat="server">
                <ItemTemplate>
                    <asp:LinkButton ID="lbPage" runat="server" CssClass="pagination-btn" 
                        OnClick="PageButton_Click" CommandArgument='<%# Container.ItemIndex + 1 %>'>
                        <%# Container.ItemIndex + 1 %>
                    </asp:LinkButton>
                </ItemTemplate>
            </asp:Repeater>

            <asp:LinkButton ID="lbNext" runat="server" CssClass="pagination-btn" 
                OnClick="PaginationButton_Click" CommandName="Next">التالية ➡</asp:LinkButton>
            <asp:LinkButton ID="lbLast" runat="server" CssClass="pagination-btn" 
                OnClick="PaginationButton_Click" CommandName="Last">الأخيرة ⏭</asp:LinkButton>
        </div>
    </div>
</asp:Content>
