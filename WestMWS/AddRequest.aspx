<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddRequest.aspx.cs" Inherits="WestMWS.AddRequest" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>إضافة طلب صيانة</title>
    <link href="~/Content/bootstrap.min.css" rel="stylesheet" />
    <style>
        .hidden-form {
            display: none;
            margin-top: 30px;
            padding: 20px;
            background-color: #f8f9fa;
            border-radius: 5px;
        }

        .hidden-form.show {
            display: block; /* عندما نضيف كلاس show، سيظهر */
        }

        .device-btn.active {
            background-color: #007bff;
            color: white;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container mt-5">
            <h2>إضافة طلب صيانة جديد</h2>

            <!-- رسالة النجاح/الفشل -->
            <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert">
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
                <button type="button" class="btn-close" onclick="document.getElementById('<%= pnlMessage.ClientID %>').style.display='none';"></button>
            </asp:Panel>

            <!-- بيانات المستخدم -->
            <div class="row mb-3">
                <div class="col-md-4">
                    <label>الاسم</label>
                    <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                </div>
                <div class="col-md-4">
                    <label>البريد الإلكتروني</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                </div>
                <div class="col-md-4">
                    <label>الهاتف</label>
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                </div>
            </div>

            <!-- الإدارة -->
            <div class="row mb-3">
                <div class="col-md-6">
                    <label>الإدارة</label>
                    <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="form-control">
                    </asp:DropDownList>
                </div>
                <div class="col-md-6">
                    <label>تاريخ الطلب</label>
                    <asp:TextBox ID="txtRequestDate" runat="server" CssClass="form-control" type="date"></asp:TextBox>
                </div>
            </div>

            <!-- اختيار نوع الجهاز -->
            <div class="row mb-3">
                <div class="col-12">
                    <label>اختر نوع الجهاز</label>
                    <div class="btn-group w-100" role="group">
                        <button type="button" class="btn btn-outline-secondary device-btn" data-device="PC">كمبيوتر مكتبي</button>
                        <button type="button" class="btn btn-outline-secondary device-btn" data-device="LAPTOP">كمبيوتر محمول</button>
                        <button type="button" class="btn btn-outline-secondary device-btn" data-device="PRINTER">طابعة</button>
                        <button type="button" class="btn btn-outline-secondary device-btn" data-device="SCANNER">ماسح ضوئي</button>
                        <button type="button" class="btn btn-outline-secondary device-btn" data-device="MONITOR">شاشة</button>
                        <button type="button" class="btn btn-outline-secondary device-btn" data-device="OTHER">أخرى</button>
                    </div>
                </div>
            </div>

            <!-- الحقل المخفي لنوع الجهاز -->
            <asp:HiddenField ID="hdnDeviceType" runat="server" />

            <!-- النموذج المختفي في البداية -->
            <div id="formSection" class="hidden-form">
                <h4>تفاصيل الجهاز</h4>
                <hr />

                <!-- نموذج الجهاز -->
                <div class="row mb-3">
                    <div class="col-md-6">
                        <label>موديل الجهاز</label>
                        <asp:DropDownList ID="ddlModel" runat="server" CssClass="form-control">
                            <asp:ListItem Text="-- اختر موديل --" Value=""></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-6">
                        <label>الرقم التسلسلي</label>
                        <asp:TextBox ID="txtSerialNumber" runat="server" CssClass="form-control" Placeholder="اختياري"></asp:TextBox>
                    </div>
                </div>

                <!-- الرقم الثابت والوصف -->
                <div class="row mb-3">
                    <div class="col-md-6">
                        <label>رقم الأصل</label>
                        <asp:TextBox ID="txtAssetNumber" runat="server" CssClass="form-control" Placeholder="اختياري"></asp:TextBox>
                    </div>
                    <div class="col-md-6">
                        <label>الأولوية</label>
                        <asp:DropDownList ID="ddlPriority" runat="server" CssClass="form-control">
                            <asp:ListItem Text="-- اختر الأولوية --" Value=""></asp:ListItem>
                            <asp:ListItem Text="عالية جداً" Value="Critical"></asp:ListItem>
                            <asp:ListItem Text="عالية" Value="High"></asp:ListItem>
                            <asp:ListItem Text="متوسطة" Value="Medium"></asp:ListItem>
                            <asp:ListItem Text="منخفضة" Value="Low"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>

                <!-- وصف المشكلة -->
                <div class="row mb-3">
                    <div class="col-12">
                        <label>وصف المشكلة</label>
                        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" Placeholder="اكتب وصفاً تفصيلياً للمشكلة"></asp:TextBox>
                    </div>
                </div>

                <!-- الأزرار -->
                <div class="row">
                    <div class="col-12">
                        <asp:Button ID="btnSubmit" runat="server" Text="إرسال الطلب" CssClass="btn btn-success" OnClick="btnSubmit_Click" />
                        <asp:Button ID="btnReset" runat="server" Text="إعادة تعيين" CssClass="btn btn-secondary ms-2" OnClick="btnReset_Click" />
                    </div>
                </div>
            </div>
        </div>
    </form>

    <!-- jQuery و Bootstrap -->
    <script src="~/Scripts/jquery-3.6.0.min.js"></script>
    <script src="~/Content/bootstrap.min.js"></script>

    <script type="text/javascript">
        $(document).ready(function () {
            // عند الضغط على أي زر من أزرار الأجهزة
            $('.device-btn').on('click', function () {
                var deviceType = $(this).data('device');

                // تحديث الحقل المخفي
                $('#<%= hdnDeviceType.ClientID %>').val(deviceType);

                // إزالة active من جميع الأزرار وإضافته للزر المختار
                $('.device-btn').removeClass('active');
                $(this).addClass('active');

                // عرض النموذج
                $('#formSection').addClass('show');

                // تحميل النماذج من الخادم
                loadModels(deviceType);
            });
        });

        function loadModels(deviceType) {
            $.ajax({
                type: 'POST',
                url: '<%= ResolveUrl("~/AddRequest.aspx/GetModelsByDeviceType") %>',
                data: JSON.stringify({ deviceType: deviceType }),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    var models = JSON.parse(response.d);
                    var ddlModel = $('#<%= ddlModel.ClientID %>');

                    ddlModel.html('<option value="">-- اختر موديل --</option>');

                    $.each(models, function (index, model) {
                        ddlModel.append('<option value="' + model + '">' + model + '</option>');
                    });
                },
                error: function (xhr, status, error) {
                    console.error('خطأ في تحميل الموديلات: ' + error);
                    alert('خطأ في تحميل الموديلات');
                }
            });
        }
    </script>
</body>
</html>
