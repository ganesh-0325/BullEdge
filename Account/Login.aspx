<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="BullEdge.Account.Login" MasterPageFile="~/Masterpages/Site.Master" ValidateRequest="false" %>
<%-- BullEdge: Sign-in page: checks email + password, opens role dashboard. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <section class="section auth-section">
        <div class="container auth-container">
            <div class="form-card auth-card anim-fade-up">
                <h2>Welcome Back</h2>
                <p class="section-subtitle">Sign in to continue learning with BullEdge.</p>

                <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-error">
                    <asp:Label ID="lblError" runat="server" />
                </asp:Panel>

                <div class="form-group">
                    <asp:Label ID="lblEmail" runat="server" AssociatedControlID="txtEmail" CssClass="form-label">Email <span class="required">*</span></asp:Label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" MaxLength="254" placeholder="you@example.com" />
                    <asp:RequiredFieldValidator ID="valEmailRequired" runat="server" ControlToValidate="txtEmail"
                        ValidationGroup="LoginGroup" CssClass="form-error" Display="Dynamic"
                        ErrorMessage="Email is required." Text="Email is required." />
                    <asp:RegularExpressionValidator ID="valEmailFormat" runat="server" ControlToValidate="txtEmail"
                        ValidationGroup="LoginGroup" CssClass="form-error" Display="Dynamic"
                        ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                        ErrorMessage="Please enter a valid email address." Text="Please enter a valid email address." />
                </div>

                <div class="form-group">
                    <asp:Label ID="lblPassword" runat="server" AssociatedControlID="txtPassword" CssClass="form-label">Password <span class="required">*</span></asp:Label>
                    <div class="password-wrap">
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" MaxLength="100" placeholder="Your password" />
                        <button type="button" class="password-toggle" aria-label="Show password">
                            <span class="toggle-show" aria-hidden="true"><svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"/><circle cx="12" cy="12" r="3"/></svg></span>
                            <span class="toggle-hide" aria-hidden="true" hidden="hidden"><svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94"/><path d="M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19"/><path d="M14.12 14.12a3 3 0 1 1-4.24-4.24"/><line x1="1" y1="1" x2="23" y2="23"/></svg></span>
                        </button>
                    </div>
                    <asp:RequiredFieldValidator ID="valPasswordRequired" runat="server" ControlToValidate="txtPassword"
                        ValidationGroup="LoginGroup" CssClass="form-error" Display="Dynamic"
                        ErrorMessage="Password is required." Text="Password is required." />
                </div>

                <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn btn-primary btn-block"
                    ValidationGroup="LoginGroup" OnClick="btnLogin_Click" />

                <p class="auth-links"><a href="ForgotPassword.aspx">Forgot your password?</a></p>
                <p class="auth-switch">Don&#39;t have an account? <a href="Register.aspx">Create an account</a></p>
            </div>
        </div>
    </section>

    <script src="<%= ResolveUrl("~/Scripts/password.js") %>?v=1" type="text/javascript"></script>
</asp:Content>
