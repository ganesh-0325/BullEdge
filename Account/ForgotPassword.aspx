<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ForgotPassword.aspx.cs" Inherits="BullEdge.Account.ForgotPassword" MasterPageFile="~/Masterpages/Site.Master" ValidateRequest="false" %>
<%-- BullEdge: Asks for email and sends a one-time reset link. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <section class="section auth-section">
        <div class="container auth-container">
            <div class="form-card auth-card anim-fade-up">
                <h2>Password Recovery</h2>
                <p class="section-subtitle">Enter your account email to start the recovery process.</p>

                <asp:Panel ID="pnlForm" runat="server">
                    <div class="form-group">
                        <asp:Label ID="lblEmail" runat="server" AssociatedControlID="txtEmail" CssClass="form-label">Email <span class="required">*</span></asp:Label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" MaxLength="254" placeholder="you@example.com" />
                        <asp:RequiredFieldValidator ID="valEmailRequired" runat="server" ControlToValidate="txtEmail"
                            ValidationGroup="ForgotGroup" CssClass="form-error" Display="Dynamic"
                            ErrorMessage="Email is required." Text="Please enter your email address." />
                        <asp:RegularExpressionValidator ID="valEmailFormat" runat="server" ControlToValidate="txtEmail"
                            ValidationGroup="ForgotGroup" CssClass="form-error" Display="Dynamic"
                            ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                            ErrorMessage="Please enter a valid email address." Text="Please enter a valid email address." />
                    </div>

                    <asp:Button ID="btnSend" runat="server" Text="Send Reset Instructions" CssClass="btn btn-primary btn-block"
                        ValidationGroup="ForgotGroup" OnClick="btnSend_Click" />
                </asp:Panel>

                <asp:Panel ID="pnlSent" runat="server" Visible="false" CssClass="alert alert-success">
                    <strong>Request received.</strong>
                    <p>If an account matches the information provided, password recovery instructions can be issued through the configured recovery process. No email service is configured on this demo site, so please contact support if you need help signing in.</p>
                </asp:Panel>

                <p class="auth-switch"><a href="Login.aspx">Back to Sign In</a></p>
            </div>
        </div>
    </section>
</asp:Content>
