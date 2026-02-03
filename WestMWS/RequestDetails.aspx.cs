using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

namespace WestMWS
{
    public partial class RequestDetails : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["WestMWSConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Check if user is logged in
                if (Session["UserID"] == null)
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                // Get Request ID from query string
                if (Request.QueryString["id"] != null)
                {
                    int requestID;
                    if (int.TryParse(Request.QueryString["id"], out requestID))
                    {
                        LoadRequestDetails(requestID);
                        LoadAttachments(requestID);
                        LoadComments(requestID);
                    }
                    else
                    {
                        ShowError("Invalid request ID");
                    }
                }
                else
                {
                    ShowError("No request ID specified");
                }
            }
        }

        private void LoadRequestDetails(int requestID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT r.RequestID, r.Subject, r.Description, r.Status, 
                               r.Priority, r.RequestDate, r.LastUpdated,
                               rt.TypeName as RequestType,
                               d.DepartmentName,
                               u.FirstName + ' ' + u.LastName as AssignedTo
                        FROM Requests r
                        LEFT JOIN RequestTypes rt ON r.RequestTypeID = rt.RequestTypeID
                        LEFT JOIN Departments d ON r.DepartmentID = d.DepartmentID
                        LEFT JOIN Users u ON r.AssignedTo = u.UserID
                        WHERE r.RequestID = @RequestID AND r.SubmittedBy = @UserID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@RequestID", requestID);
                    cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        pnlDetails.Visible = true;

                        litRequestID.Text = reader["RequestID"].ToString();
                        litDetailRequestID.Text = reader["RequestID"].ToString();
                        litSubject.Text = reader["Subject"].ToString();
                        litDescription.Text = reader["Description"].ToString();
                        litRequestType.Text = reader["RequestType"]?.ToString() ?? "N/A";
                        litDepartment.Text = reader["DepartmentName"]?.ToString() ?? "N/A";
                        litSubmittedDate.Text = Convert.ToDateTime(reader["RequestDate"]).ToString("dd/MM/yyyy HH:mm");
                        litLastUpdated.Text = Convert.ToDateTime(reader["LastUpdated"]).ToString("dd/MM/yyyy HH:mm");
                        litAssignedTo.Text = reader["AssignedTo"]?.ToString() ?? "Not Assigned";

                        // Set Status
                        string status = reader["Status"].ToString();
                        lblStatus.Text = status;
                        lblStatus.CssClass = "status-badge " + GetStatusCSSClass(status);

                        // Set Priority
                        string priority = reader["Priority"].ToString();
                        lblPriority.Text = GetPriorityText(priority);
                        lblPriority.CssClass = "priority-badge " + GetPriorityCSSClass(priority);

                        // Show/Hide Close button based on status
                        btnClose.Visible = (status != "Closed" && status != "Completed");
                    }
                    else
                    {
                        ShowError("Request not found or you don't have permission to view it");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading request details: " + ex.Message);
            }
        }

        private void LoadAttachments(int requestID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT AttachmentID, FileName, FilePath, FileSize, UploadedDate
                        FROM RequestAttachments
                        WHERE RequestID = @RequestID
                        ORDER BY UploadedDate DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@RequestID", requestID);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        // Format file sizes
                        foreach (DataRow row in dt.Rows)
                        {
                            long fileSize = Convert.ToInt64(row["FileSize"]);
                            row["FileSize"] = FormatFileSize(fileSize);
                        }

                        gvAttachments.DataSource = dt;
                        gvAttachments.DataBind();
                        pnlNoAttachments.Visible = false;
                    }
                    else
                    {
                        gvAttachments.DataSource = null;
                        gvAttachments.DataBind();
                        pnlNoAttachments.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading attachments: " + ex.Message);
            }
        }

        private void LoadComments(int requestID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT c.CommentText, c.CommentDate,
                               u.FirstName + ' ' + u.LastName as CommentBy
                        FROM RequestComments c
                        INNER JOIN Users u ON c.CommentBy = u.UserID
                        WHERE c.RequestID = @RequestID
                        ORDER BY c.CommentDate DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@RequestID", requestID);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        rptComments.DataSource = dt;
                        rptComments.DataBind();
                        pnlNoComments.Visible = false;
                    }
                    else
                    {
                        rptComments.DataSource = null;
                        rptComments.DataBind();
                        pnlNoComments.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading comments: " + ex.Message);
            }
        }

        protected void btnAddComment_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewComment.Text))
            {
                ShowError("Please enter a comment");
                return;
            }

            int requestID = int.Parse(Request.QueryString["id"]);

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        INSERT INTO RequestComments (RequestID, CommentText, CommentBy, CommentDate)
                        VALUES (@RequestID, @CommentText, @CommentBy, GETDATE())";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@RequestID", requestID);
                    cmd.Parameters.AddWithValue("@CommentText", txtNewComment.Text.Trim());
                    cmd.Parameters.AddWithValue("@CommentBy", Session["UserID"]);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    txtNewComment.Text = "";
                    LoadComments(requestID);
                }
            }
            catch (Exception ex)
            {
                ShowError("Error adding comment: " + ex.Message);
            }
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {
            int requestID = int.Parse(Request.QueryString["id"]);

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        UPDATE Requests 
                        SET Status = 'Closed', LastUpdated = GETDATE()
                        WHERE RequestID = @RequestID AND SubmittedBy = @UserID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@RequestID", requestID);
                    cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        // Add comment about closure
                        string commentQuery = @"
                            INSERT INTO RequestComments (RequestID, CommentText, CommentBy, CommentDate)
                            VALUES (@RequestID, 'Request closed by user', @CommentBy, GETDATE())";

                        SqlCommand commentCmd = new SqlCommand(commentQuery, conn);
                        commentCmd.Parameters.AddWithValue("@RequestID", requestID);
                        commentCmd.Parameters.AddWithValue("@CommentBy", Session["UserID"]);
                        commentCmd.ExecuteNonQuery();

                        LoadRequestDetails(requestID);
                        LoadComments(requestID);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Error closing request: " + ex.Message);
            }
        }

        protected void gvAttachments_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Download")
            {
                int attachmentID = int.Parse(e.CommandArgument.ToString());
                DownloadAttachment(attachmentID);
            }
        }

        private void DownloadAttachment(int attachmentID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT FileName, FilePath FROM RequestAttachments WHERE AttachmentID = @AttachmentID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@AttachmentID", attachmentID);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string fileName = reader["FileName"].ToString();
                        string filePath = reader["FilePath"].ToString();
                        string fullPath = Server.MapPath(filePath);

                        if (File.Exists(fullPath))
                        {
                            Response.Clear();
                            Response.ContentType = "application/octet-stream";
                            Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
                            Response.TransmitFile(fullPath);
                            Response.End();
                        }
                        else
                        {
                            ShowError("File not found");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Error downloading file: " + ex.Message);
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("MyRequests.aspx");
        }

        private string GetStatusCSSClass(string status)
        {
            if (string.IsNullOrEmpty(status))
                return "status-default";

            switch (status.ToLower())
            {
                case "completed":
                case "closed":
                    return "status-completed";
                case "in progress":
                case "inprogress":
                    return "status-inprogress";
                case "pending":
                    return "status-pending";
                case "open":
                    return "status-open";
                default:
                    return "status-default";
            }
        }

        private string GetPriorityText(string priority)
        {
            switch (priority)
            {
                case "1":
                    return "High";
                case "2":
                    return "Medium";
                case "3":
                    return "Low";
                default:
                    return priority;
            }
        }

        private string GetPriorityCSSClass(string priority)
        {
            switch (priority)
            {
                case "1":
                    return "priority-high";
                case "2":
                    return "priority-medium";
                case "3":
                    return "priority-low";
                default:
                    return "";
            }
        }


        private string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;

            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }

            return $"{len:0.##} {sizes[order]}";
        }

        private void ShowError(string message)
        {
            pnlError.Visible = true;
            litError.Text = message;
            pnlDetails.Visible = false;
        }
    }
}
