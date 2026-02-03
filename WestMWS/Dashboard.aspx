<%@ Page Title="لوحة التحكم" Language="C#" MasterPageFile="~/Master.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="WestMWS.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>لوحة التحكم - WestMWS</title>
    <style>
        .dashboard-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 30px;
        }

        .stats-container {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
            gap: 20px;
            margin-bottom: 30px;
        }

        .stat-card {
            background: white;
            padding: 25px;
            border-radius: 10px;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.08);
            text-align: center;
            transition: all 0.3s;
            border-top: 4px solid #667eea;
        }

        .stat-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 5px 20px rgba(0, 0, 0, 0.12);
        }

        .stat-card.danger {
            border-top-color: #f44336;
        }

        .stat-card.success {
            border-top-color: #4caf50;
        }

        .stat-card.warning {
            border-top-color: #ff9800;
        }

        .stat-icon {
            font-size: 40px;
            margin-bottom: 10px;
        }

        .stat-number {
            font-size: 32px;
            font-weight: 700;
            color: #667eea;
            margin-bottom: 5px;
        }

        .stat-card.danger .stat-number {
            color: #f44336;
        }

        .stat-card.success .stat-number {
            color: #4caf50;
        }

        .stat-card.warning .stat-number {
            color: #ff9800;
        }

        .stat-label {
            color: #999;
            font-size: 14px;
        }

        .chart-container {
            background: white;
            padding: 20px;
            border-radius: 10px;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.08);
            margin-bottom: 30px;
        }

        .recent-requests {
            background: white;
            padding: 20px;
            border-radius: 10px;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.08);
        }

        .table-responsive {
            overflow-x: auto;
        }

        .badge {
            display: inline-block;
            padding: 5px 10px;
            border-radius: 5px;
            font-size: 12px;
            font-weight: 600;
        }

        .badge-success {
            background-color: #e8f5e9;
            color: #2e7d32;
        }

        .badge-danger {
            background-color: #ffebee;
            color: #c62828;
        }

        .badge-warning {
            background-color: #fff3e0;
            color: #e65100;
        }

        .badge-info {
            background-color: #e3f2fd;
            color: #0d47a1;
        }

        .action-btns {
            display: flex;
            gap: 5px;
        }

        .action-btns a, .action-btns button {
            padding: 5px 10px;
            font-size: 12px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            text-decoration: none;
            display: inline-block;
        }

        .btn-view {
            background-color: #2196f3;
            color: white;
        }

        .btn-edit {
            background-color: #ff9800;
            color: white;
        }

        .btn-delete {
            background-color: #f44336;
            color: white;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="page-header">
        <h1>📊 لوحة التحكم</h1>
        <p>مرحباً بك في نظام إدارة الصيانة WestMWS</p>
    </div>

    <!-- الإحصائيات -->
    <div class="stats-container">
        <div class="stat-card">
            <div class="stat-icon">📋</div>
            <div class="stat-number">
                <asp:Label ID="lblTotalRequests" runat="server" Text="0"></asp:Label>
            </div>
            <div class="stat-label">إجمالي الطلبات</div>
        </div>

        <div class="stat-card warning">
            <div class="stat-icon">⏳</div>
            <div class="stat-number">
                <asp:Label ID="lblPendingRequests" runat="server" Text="0"></asp:Label>
            </div>
            <div class="stat-label">طلبات قيد المعالجة</div>
        </div>

        <div class="stat-card success">
            <div class="stat-icon">✅</div>
            <div class="stat-number">
                <asp:Label ID="lblCompletedRequests" runat="server" Text="0"></asp:Label>
            </div>
            <div class="stat-label">طلبات مكتملة</div>
        </div>

        <div class="stat-card danger">
            <div class="stat-icon">❌</div>
            <div class="stat-number">
                <asp:Label ID="lblFailedRequests" runat="server" Text="0"></asp:Label>
            </div>
            <div class="stat-label">طلبات متأخرة</div>
        </div>
    </div>

    <!-- الطلبات الأخيرة -->
    <div class="recent-requests">
        <h3 class="card-title">📋 آخر الطلبات</h3>
        <div class="table-responsive">
            <asp:GridView ID="gvRecentRequests" runat="server" CssClass="table gridview-custom" 
                AutoGenerateColumns="false" AllowPaging="true" PageSize="10"
                OnPageIndexChanging="gvRecentRequests_PageIndexChanging"
                DataKeyNames="REQUEST_ID">
                <Columns>
                    <asp:BoundField DataField="REQUEST_ID" HeaderText="رقم الطلب" />
                    <asp:BoundField DataField="OWNER_NAME" HeaderText="اسم المالك" />
                    <asp:BoundField DataField="DEPT_NAME" HeaderText="الإدارة" />
                    <asp:BoundField DataField="DEVICE_TYPE" HeaderText="نوع الجهاز" />
                    <asp:BoundField DataField="STATUS_NAME" HeaderText="الحالة" />
                    <asp:BoundField DataField="CREATED_DATE" HeaderText="تاريخ الإنشاء" DataFormatString="{0:dd/MM/yyyy}" />
                    <asp:TemplateField HeaderText="الإجراءات">
                        <ItemTemplate>
                            <div class="action-btns">
                                <asp:HyperLink ID="hlView" runat="server" 
                                    NavigateUrl='<%# "~/RequestDetails.aspx?id=" + Eval("REQUEST_ID") %>'
                                    CssClass="btn-view" Text="عرض"></asp:HyperLink>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <PagerStyle CssClass="pagination" HorizontalAlign="Center" />
            </asp:GridView>
        </div>
    </div>
</asp:Content>
