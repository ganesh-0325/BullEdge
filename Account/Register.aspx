<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="BullEdge.Account.Register" MasterPageFile="~/Masterpages/Site.Master" ValidateRequest="false" %>
<%-- BullEdge: Sign-up page: creates a Learner account with a strong password. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <section class="section auth-section">
        <div class="container auth-container">
            <div class="form-card auth-card anim-fade-up">
                <h2>Create Your Account</h2>
                <p class="section-subtitle">Join BullEdge and start learning to trade step by step.</p>

                <asp:Panel ID="pnlForm" runat="server">
                    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-error">
                        <asp:Label ID="lblError" runat="server" />
                    </asp:Panel>

                    <div class="form-group">
                        <asp:Label ID="lblFullName" runat="server" AssociatedControlID="txtFullName" CssClass="form-label">Full Name <span class="required">*</span></asp:Label>
                        <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control js-be-name" MaxLength="100" placeholder="Your full name" />
                        <asp:RequiredFieldValidator ID="valNameRequired" runat="server" ControlToValidate="txtFullName"
                            ValidationGroup="RegisterGroup" CssClass="form-error" Display="Dynamic"
                            ErrorMessage="Full name is required." Text="Please enter your full name." />
                    </div>

                    <div class="form-group">
                        <asp:Label ID="lblEmail" runat="server" AssociatedControlID="txtEmail" CssClass="form-label">Email <span class="required">*</span></asp:Label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control js-be-email" TextMode="Email" MaxLength="254" placeholder="you@example.com" />
                        <asp:RequiredFieldValidator ID="valEmailRequired" runat="server" ControlToValidate="txtEmail"
                            ValidationGroup="RegisterGroup" CssClass="form-error" Display="Dynamic"
                            ErrorMessage="Email is required." Text="Please enter your email address." />
                        <asp:RegularExpressionValidator ID="valEmailFormat" runat="server" ControlToValidate="txtEmail"
                            ValidationGroup="RegisterGroup" CssClass="form-error" Display="Dynamic"
                            ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                            ErrorMessage="Please enter a valid email address." Text="Please enter a valid email address." />
                    </div>

                    <div class="form-group">
                        <asp:Label ID="lblPassword" runat="server" AssociatedControlID="txtPassword" CssClass="form-label">Password <span class="required">*</span></asp:Label>
                        <div class="password-wrap">
                            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control js-be-password" TextMode="Password" MaxLength="100" placeholder="Choose a password" />
                            <button type="button" class="password-toggle" aria-label="Show password">
                                <span class="toggle-show" aria-hidden="true"><svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"/><circle cx="12" cy="12" r="3"/></svg></span>
                                <span class="toggle-hide" aria-hidden="true" hidden="hidden"><svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94"/><path d="M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19"/><path d="M14.12 14.12a3 3 0 1 1-4.24-4.24"/><line x1="1" y1="1" x2="23" y2="23"/></svg></span>
                            </button>
                        </div>
                        <asp:RequiredFieldValidator ID="valPasswordRequired" runat="server" ControlToValidate="txtPassword"
                            ValidationGroup="RegisterGroup" CssClass="form-error" Display="Dynamic"
                            ErrorMessage="Password is required." Text="Please enter a password." />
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
                        <asp:Label ID="lblConfirm" runat="server" AssociatedControlID="txtConfirmPassword" CssClass="form-label">Confirm Password <span class="required">*</span></asp:Label>
                        <div class="password-wrap">
                            <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control js-be-confirm" TextMode="Password" MaxLength="100" placeholder="Repeat your password" />
                            <button type="button" class="password-toggle" aria-label="Show password">
                                <span class="toggle-show" aria-hidden="true"><svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"/><circle cx="12" cy="12" r="3"/></svg></span>
                                <span class="toggle-hide" aria-hidden="true" hidden="hidden"><svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94"/><path d="M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19"/><path d="M14.12 14.12a3 3 0 1 1-4.24-4.24"/><line x1="1" y1="1" x2="23" y2="23"/></svg></span>
                            </button>
                        </div>
                        <asp:RequiredFieldValidator ID="valConfirmRequired" runat="server" ControlToValidate="txtConfirmPassword"
                            ValidationGroup="RegisterGroup" CssClass="form-error" Display="Dynamic"
                            ErrorMessage="Password confirmation is required." Text="Please confirm your password." />
                        <asp:CompareValidator ID="valConfirmMatch" runat="server" ControlToValidate="txtConfirmPassword"
                            ControlToCompare="txtPassword" ValidationGroup="RegisterGroup" CssClass="form-error" Display="Dynamic"
                            ErrorMessage="Passwords do not match." Text="Passwords do not match." />
                        <p class="match-msg js-be-match" hidden="hidden"><span class="match-icon" aria-hidden="true"><svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m5 13 4 4L19 7"/></svg></span><span class="js-be-match-text">Passwords match</span></p>
                    </div>

                    <asp:Button ID="btnRegister" runat="server" Text="Create Account" CssClass="btn btn-primary btn-block js-be-submit"
                        ValidationGroup="RegisterGroup" OnClick="btnRegister_Click" />
                </asp:Panel>

                <asp:Panel ID="pnlSuccess" runat="server" Visible="false" CssClass="alert alert-success">
                    <strong>Account created successfully.</strong>
                    <p>Your account has been created successfully. Please sign in to continue.</p>
                    <p><a href="Login.aspx" class="btn btn-primary">Go to Login</a></p>
                </asp:Panel>

                <p class="auth-switch">Already have an account? <a href="Login.aspx">Sign in</a></p>
            </div>
        </div>
    </section>

    <script src="<%= ResolveUrl("~/Scripts/password.js") %>?v=1" type="text/javascript"></script>
</asp:Content>
