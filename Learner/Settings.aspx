<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Settings.aspx.cs" Inherits="BullEdge.Learner.Settings" MasterPageFile="~/Masterpages/Learner.Master" ValidateRequest="false" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <section class="page-header">
        <div class="container">
            <span class="section-badge light">LEARNER AREA</span>
            <h1>Account Settings</h1>
            <p>Manage your profile, password and session.</p>
        </div>
    </section>
    <section class="section">
        <div class="container settings-wrap">
            <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-error">
                <asp:Label ID="lblError" runat="server" />
            </asp:Panel>
            <asp:Panel ID="pnlSuccess" runat="server" Visible="false" CssClass="alert alert-success">
                <asp:Label ID="lblSuccess" runat="server" />
            </asp:Panel>
            <div class="form-card">
                <h2>Profile</h2>
                <p class="section-subtitle">Update your personal information.</p>
                <div class="form-group">
                    <asp:Label ID="lblName" runat="server" AssociatedControlID="txtName" CssClass="form-label">Full Name <span class="required">*</span></asp:Label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="100" />
                </div>
                <div class="form-group">
                    <asp:Label ID="lblEmail" runat="server" AssociatedControlID="txtEmail" CssClass="form-label">Email <span class="required">*</span></asp:Label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" MaxLength="254" />
                </div>
                <div class="form-row">
                    <div class="form-group">
                        <span class="form-label">Role</span>
                        <p><asp:Literal ID="litRole" runat="server" Mode="Encode" /></p>
                    </div>
                    <div class="form-group">
                        <span class="form-label">Member Since</span>
                        <p><asp:Literal ID="litSince" runat="server" /></p>
                    </div>
                </div>
                <div class="admin-actions">
                    <asp:Button ID="btnSaveProfile" runat="server" Text="Save Profile" CssClass="btn btn-primary" OnClick="btnSaveProfile_Click" />
                </div>
            </div>
            <div class="form-card">
                <h2>Change Password</h2>
                <p class="section-subtitle">Your current password is required to set a new one.</p>
                <div class="form-group">
                    <asp:Label ID="lblCurrent" runat="server" AssociatedControlID="txtCurrent" CssClass="form-label">Current Password <span class="required">*</span></asp:Label>
                    <div class="password-wrap">
                        <asp:TextBox ID="txtCurrent" runat="server" CssClass="form-control" TextMode="Password" MaxLength="100" placeholder="Enter your current password" />
                        <button type="button" class="password-toggle" aria-label="Show password">
                            <span class="toggle-show" aria-hidden="true"><svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"/><circle cx="12" cy="12" r="3"/></svg></span>
                            <span class="toggle-hide" aria-hidden="true" hidden="hidden"><svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94"/><path d="M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19"/><path d="M14.12 14.12a3 3 0 1 1-4.24-4.24"/><line x1="1" y1="1" x2="23" y2="23"/></svg></span>
                        </button>
                    </div>
                </div>
                <div class="form-group">
                    <asp:Label ID="lblNew" runat="server" AssociatedControlID="txtNew" CssClass="form-label">New Password <span class="required">*</span></asp:Label>
                    <div class="password-wrap">
                        <asp:TextBox ID="txtNew" runat="server" CssClass="form-control js-be-password" TextMode="Password" MaxLength="100" placeholder="Choose a new password" />
                        <button type="button" class="password-toggle" aria-label="Show password">
                            <span class="toggle-show" aria-hidden="true"><svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"/><circle cx="12" cy="12" r="3"/></svg></span>
                            <span class="toggle-hide" aria-hidden="true" hidden="hidden"><svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94"/><path d="M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19"/><path d="M14.12 14.12a3 3 0 1 1-4.24-4.24"/><line x1="1" y1="1" x2="23" y2="23"/></svg></span>
                        </button>
                    </div>
                    <div class="strength-block js-be-meter" hidden="hidden">
                        <div class="strength-top"><span>Password strength</span><span class="strength-label js-be-label">Enter a password</span></div>
                        <div class="strength-track"><div class="strength-fill js-be-fill"></div></div>
                    </div>
                    <button type="button" class="req-toggle js-be-req-toggle" aria-expanded="false" aria-controls="beReqList">
                        <span>Password requirements</span>
                        <svg class="chevron" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="m6 9 6 6 6-6"/></svg>
                    </button>
                    <ul class="req-list js-be-req-list" id="beReqList" hidden="hidden">
                        <li class="req-item js-be-req" data-rule="length"><span class="icon-unmet" aria-hidden="true"><svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8"><circle cx="12" cy="12" r="8"/></svg></span><span class="icon-met" aria-hidden="true"><svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m5 13 4 4L19 7"/></svg></span>8+ characters</li>
                        <li class="req-item js-be-req" data-rule="upper"><span class="icon-unmet" aria-hidden="true"><svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8"><circle cx="12" cy="12" r="8"/></svg></span><span class="icon-met" aria-hidden="true"><svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m5 13 4 4L19 7"/></svg></span>Uppercase</li>
                        <li class="req-item js-be-req" data-rule="lower"><span class="icon-unmet" aria-hidden="true"><svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8"><circle cx="12" cy="12" r="8"/></svg></span><span class="icon-met" aria-hidden="true"><svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m5 13 4 4L19 7"/></svg></span>Lowercase</li>
                        <li class="req-item js-be-req" data-rule="digit"><span class="icon-unmet" aria-hidden="true"><svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8"><circle cx="12" cy="12" r="8"/></svg></span><span class="icon-met" aria-hidden="true"><svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m5 13 4 4L19 7"/></svg></span>Number</li>
                        <li class="req-item js-be-req" data-rule="special"><span class="icon-unmet" aria-hidden="true"><svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8"><circle cx="12" cy="12" r="8"/></svg></span><span class="icon-met" aria-hidden="true"><svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m5 13 4 4L19 7"/></svg></span>Special character</li>
                    </ul>
                </div>
                <div class="form-group">
                    <asp:Label ID="lblConfirm" runat="server" AssociatedControlID="txtConfirm" CssClass="form-label">Confirm New Password <span class="required">*</span></asp:Label>
                    <div class="password-wrap">
                        <asp:TextBox ID="txtConfirm" runat="server" CssClass="form-control" TextMode="Password" MaxLength="100" placeholder="Repeat the new password" />
                        <button type="button" class="password-toggle" aria-label="Show password">
                            <span class="toggle-show" aria-hidden="true"><svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"/><circle cx="12" cy="12" r="3"/></svg></span>
                            <span class="toggle-hide" aria-hidden="true" hidden="hidden"><svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94"/><path d="M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19"/><path d="M14.12 14.12a3 3 0 1 1-4.24-4.24"/><line x1="1" y1="1" x2="23" y2="23"/></svg></span>
                        </button>
                    </div>
                </div>
                <div class="admin-actions">
                    <asp:Button ID="btnChange" runat="server" Text="Change Password" CssClass="btn btn-primary" OnClick="btnChange_Click" />
                </div>
            </div>
            <div class="form-card">
                <h2>Session</h2>
                <p class="section-subtitle">Sign out from this account on this device.</p>
                <div class="admin-actions">
                    <a class="btn btn-outline" href="<%= ResolveUrl("~/Account/Logout.aspx") %>">Logout</a>
                </div>
            </div>
        </div>
    </section>

    <script src="<%= ResolveUrl("~/Scripts/password.js") %>?v=1" type="text/javascript"></script>
</asp:Content>
