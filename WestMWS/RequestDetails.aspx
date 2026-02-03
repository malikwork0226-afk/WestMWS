<%@ Page Title="Request Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RequestDetails.aspx.cs" Inherits="WestMWS.RequestDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="request-details-container">
        <div class="page-header">
            <h2>
                <i class="fas fa-file-alt"></i>
                Request Details - #<asp:Literal ID="litRequestID" runat="server" />
            </h2>
            <asp:Button ID="btnBack" runat="server" Text="← Back to My Requests" 
                CssClass="btn btn-secondary" OnClick="btnBack_Click" />
        </div>

        <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger">
            <asp:Literal ID="litError" runat="server" />
        </asp:Panel>

        <asp:Panel ID="pnlDetails" runat="server" Visible="false">
            <!-- Request Information Card -->
            <div class="details-card">
                <div class="card-header">
                    <h3><i class="fas fa-info-circle"></i> Request Information</h3>
                </div>
                <div class="card-body">
                    <div class="details-grid">
                        <div class="detail-item">
                            <label>Request ID:</label>
                            <span><asp:Literal ID="litDetailRequestID" runat="server" /></span>
                        </div>
                        <div class="detail-item">
                            <label>Status:</label>
                            <span>
                                <asp:Label ID="lblStatus" runat="server" CssClass="status-badge" />
                            </span>
                        </div>
                        <div class="detail-item">
                            <label>Priority:</label>
                            <span>
                                <asp:Label ID="lblPriority" runat="server" CssClass="priority-badge" />
                            </span>
                        </div>
                        <div class="detail-item">
                            <label>Request Type:</label>
                            <span><asp:Literal ID="litRequestType" runat="server" /></span>
                        </div>
                        <div class="detail-item">
                            <label>Subject:</label>
                            <span><asp:Literal ID="litSubject" runat="server" /></span>
                        </div>
                        <div class="detail-item">
                            <label>Department:</label>
                            <span><asp:Literal ID="litDepartment" runat="server" /></span>
                        </div>
                        <div class="detail-item">
                            <label>Submitted Date:</label>
                            <span><asp:Literal ID="litSubmittedDate" runat="server" /></span>
                        </div>
                        <div class="detail-item">
                            <label>Last Updated:</label>
                            <span><asp:Literal ID="litLastUpdated" runat="server" /></span>
                        </div>
                        <div class="detail-item">
                            <label>Assigned To:</label>
                            <span><asp:Literal ID="litAssignedTo" runat="server" /></span>
                        </div>
                        <div class="detail-item full-width">
                            <label>Description:</label>
                            <div class="description-box">
                                <asp:Literal ID="litDescription" runat="server" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Attachments Card -->
            <div class="details-card">
                <div class="card-header">
                    <h3><i class="fas fa-paperclip"></i> Attachments</h3>
                </div>
                <div class="card-body">
                    <asp:Panel ID="pnlNoAttachments" runat="server" Visible="false" CssClass="no-data">
                        <i class="fas fa-inbox"></i>
                        <p>No attachments available</p>
                    </asp:Panel>
                    <asp:GridView ID="gvAttachments" runat="server" AutoGenerateColumns="false" 
                        CssClass="table table-hover" GridLines="None" 
                        OnRowCommand="gvAttachments_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderText="File Name">
                                <ItemTemplate>
                                    <i class="fas fa-file"></i>
                                    <%# Eval("FileName") %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="FileSize" HeaderText="Size" />
                            <asp:BoundField DataField="UploadedDate" HeaderText="Uploaded" 
                                DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnDownload" runat="server" 
                                        CommandName="Download" 
                                        CommandArgument='<%# Eval("AttachmentID") %>'
                                        CssClass="btn btn-sm btn-primary">
                                        <i class="fas fa-download"></i> Download
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="no-data">No attachments available</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>

            <!-- Comments/History Card -->
            <div class="details-card">
                <div class="card-header">
                    <h3><i class="fas fa-comments"></i> Comments & History</h3>
                </div>
                <div class="card-body">
                    <asp:Panel ID="pnlNoComments" runat="server" Visible="false" CssClass="no-data">
                        <i class="fas fa-comment-slash"></i>
                        <p>No comments yet</p>
                    </asp:Panel>
                    
                    <asp:Repeater ID="rptComments" runat="server">
                        <ItemTemplate>
                            <div class="comment-item">
                                <div class="comment-header">
                                    <div class="comment-author">
                                        <i class="fas fa-user-circle"></i>
                                        <strong><%# Eval("CommentBy") %></strong>
                                    </div>
                                    <div class="comment-date">
                                        <%# Eval("CommentDate", "{0:dd/MM/yyyy HH:mm}") %>
                                    </div>
                                </div>
                                <div class="comment-body">
                                    <%# Eval("CommentText") %>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>

                    <!-- Add Comment Section -->
                    <div class="add-comment-section">
                        <h4>Add Comment</h4>
                        <asp:TextBox ID="txtNewComment" runat="server" TextMode="MultiLine" 
                            Rows="4" CssClass="form-control" Placeholder="Enter your comment here..." />
                        <asp:Button ID="btnAddComment" runat="server" Text="Add Comment" 
                            CssClass="btn btn-primary" OnClick="btnAddComment_Click" />
                    </div>
                </div>
            </div>

            <!-- Action Buttons -->
            <div class="action-buttons">
                <asp:Button ID="btnClose" runat="server" Text="Close Request" 
                    CssClass="btn btn-danger" OnClick="btnClose_Click" 
                    OnClientClick="return confirm('Are you sure you want to close this request?');" />
                <asp:Button ID="btnPrint" runat="server" Text="Print" 
                    CssClass="btn btn-secondary" OnClientClick="window.print(); return false;" />
            </div>
        </asp:Panel>
    </div>

    <style>
        .request-details-container {
            max-width: 1200px;
            margin: 20px auto;
            padding: 20px;
        }

        .page-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 30px;
            padding-bottom: 15px;
            border-bottom: 2px solid #e0e0e0;
        }

        .page-header h2 {
            margin: 0;
            color: #2c3e50;
        }

        .page-header h2 i {
            margin-right: 10px;
            color: #3498db;
        }

        .details-card {
            background: white;
            border-radius: 8px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
            margin-bottom: 20px;
            overflow: hidden;
        }

        .card-header {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 15px 20px;
        }

        .card-header h3 {
            margin: 0;
            font-size: 18px;
        }

        .card-header i {
            margin-right: 10px;
        }

        .card-body {
            padding: 20px;
        }

        .details-grid {
            display: grid;
            grid-template-columns: repeat(2, 1fr);
            gap: 20px;
        }

        .detail-item {
            display: flex;
            flex-direction: column;
        }

        .detail-item.full-width {
            grid-column: 1 / -1;
        }

        .detail-item label {
            font-weight: bold;
            color: #555;
            margin-bottom: 5px;
            font-size: 14px;
        }

        .detail-item span {
            color: #333;
            font-size: 15px;
        }

        .description-box {
            background: #f8f9fa;
            padding: 15px;
            border-radius: 5px;
            border-left: 4px solid #667eea;
            min-height: 80px;
            white-space: pre-wrap;
        }

        .status-badge {
            padding: 5px 15px;
            border-radius: 20px;
            font-size: 13px;
            font-weight: bold;
            display: inline-block;
        }

        .status-completed { background: #d4edda; color: #155724; }
        .status-inprogress { background: #fff3cd; color: #856404; }
        .status-pending { background: #cce5ff; color: #004085; }
        .status-open { background: #f8d7da; color: #721c24; }

        .priority-badge {
            padding: 5px 15px;
            border-radius: 20px;
            font-size: 13px;
            font-weight: bold;
            display: inline-block;
        }

        .priority-high { background: #f8d7da; color: #721c24; }
        .priority-medium { background: #fff3cd; color: #856404; }
        .priority-low { background: #d1ecf1; color: #0c5460; }

        .comment-item {
            background: #f8f9fa;
            border-radius: 8px;
            padding: 15px;
            margin-bottom: 15px;
            border-left: 4px solid #667eea;
        }

        .comment-header {
            display: flex;
            justify-content: space-between;
            margin-bottom: 10px;
        }

        .comment-author {
            font-weight: bold;
            color: #2c3e50;
        }

        .comment-author i {
            margin-right: 8px;
            color: #667eea;
        }

        .comment-date {
            color: #7f8c8d;
            font-size: 13px;
        }

        .comment-body {
            color: #555;
            line-height: 1.6;
            white-space: pre-wrap;
        }

        .add-comment-section {
            margin-top: 30px;
            padding-top: 20px;
            border-top: 2px solid #e0e0e0;
        }

        .add-comment-section h4 {
            margin-bottom: 15px;
            color: #2c3e50;
        }

        .add-comment-section .form-control {
            margin-bottom: 15px;
        }

        .action-buttons {
            display: flex;
            gap: 10px;
            justify-content: flex-end;
            margin-top: 20px;
        }

        .btn {
            padding: 10px 25px;
            border-radius: 5px;
            border: none;
            cursor: pointer;
            font-size: 15px;
            transition: all 0.3s;
        }

        .btn i {
            margin-right: 5px;
        }

        .btn-primary {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
        }

        .btn-primary:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(102, 126, 234, 0.4);
        }

        .btn-secondary {
            background: #6c757d;
            color: white;
        }

        .btn-secondary:hover {
            background: #5a6268;
        }

        .btn-danger {
            background: #dc3545;
            color: white;
        }

        .btn-danger:hover {
            background: #c82333;
        }

        .btn-sm {
            padding: 5px 15px;
            font-size: 13px;
        }

        .no-data {
            text-align: center;
            padding: 40px;
            color: #7f8c8d;
        }

        .no-data i {
            font-size: 48px;
            margin-bottom: 15px;
            display: block;
        }

        .table {
            width: 100%;
            border-collapse: collapse;
        }

        .table th {
            background: #f8f9fa;
            padding: 12px;
            text-align: left;
            font-weight: bold;
            color: #2c3e50;
            border-bottom: 2px solid #dee2e6;
        }

        .table td {
            padding: 12px;
            border-bottom: 1px solid #dee2e6;
        }

        .table-hover tbody tr:hover {
            background: #f8f9fa;
        }

        @media (max-width: 768px) {
            .details-grid {
                grid-template-columns: 1fr;
            }

            .page-header {
                flex-direction: column;
                gap: 15px;
            }

            .action-buttons {
                flex-direction: column;
            }
        }

        @media print {
            .page-header button,
            .action-buttons,
            .add-comment-section {
                display: none !important;
            }
        }
    </style>
</asp:Content>
