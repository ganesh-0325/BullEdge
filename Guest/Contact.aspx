<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="BullEdge.Guest.Contact" MasterPageFile="~/Masterpages/Site.Master" ValidateRequest="false" %>
<%-- BullEdge: Contact form: validated message saved for the admin team. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <section class="page-header contact-hero">
        <div class="container">
            <span class="section-badge light anim-fade-up">CONTACT BULLEDGE</span>
            <h1 class="anim-fade-up">We&#39;re Here to Help</h1>
            <p class="anim-fade-up d1">Have a question about courses, learning levels or your BullEdge account? Send us a message and we&#39;ll help you find the right information.</p>
        </div>
    </section>

    <section class="section contact-section">
        <div class="container contact-layout">

            <div class="contact-info">
                <h2>Contact Information</h2>
                <p class="section-subtitle">Reach out for learning support or general enquiries.</p>
                <div class="info-card reveal">
                    <div class="path-icon" aria-hidden="true">
                        <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><rect x="2" y="4" width="20" height="16" rx="2"/><path d="m22 7-10 6L2 7"/></svg>
                    </div>
                    <h4>Email Support</h4>
                    <p><asp:Literal ID="litContactEmail" runat="server" Mode="Encode" Text="support@bulledge.local" /></p>
                    <p class="info-note">Project demo contact identity. No live email service is configured.</p>
                </div>
                <div class="info-card reveal">
                    <div class="path-icon" aria-hidden="true">
                        <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M2 4h6a4 4 0 0 1 4 4v12a3 3 0 0 0-3-3H2z"/><path d="M22 4h-6a4 4 0 0 0-4 4v12a3 3 0 0 1 3-3h7z"/></svg>
                    </div>
                    <h4>Learning Support</h4>
                    <p>Questions about courses, lessons, quizzes or progress.</p>
                </div>
                <div class="info-card reveal">
                    <div class="path-icon" aria-hidden="true">
                        <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><path d="M9.1 9a3 3 0 0 1 5.8 1c0 2-3 3-3 3"/><path d="M12 17h.01"/></svg>
                    </div>
                    <h4>General Enquiries</h4>
                    <p>We aim to respond to general enquiries as soon as possible.</p>
                </div>
            </div>

            <div class="form-card contact-form-card anim-fade-up">
                <h2>Send a Message</h2>
                <p class="section-subtitle">Fields marked * are required.</p>

                <asp:ValidationSummary ID="valSummary" runat="server"
                    ValidationGroup="ContactGroup"
                    CssClass="validation-summary"
                    HeaderText="Please review the following:" />

                <asp:Panel ID="pnlSuccess" runat="server" Visible="false" CssClass="alert alert-success">
                    <strong>Message Sent Successfully</strong>
                    <p>Your message has been sent successfully. We&#39;ll review it and get back to you if necessary.</p>
                </asp:Panel>

                <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-error">
                    <asp:Label ID="lblError" runat="server" />
                </asp:Panel>

                <div class="form-group">
                    <asp:Label ID="lblName" runat="server" AssociatedControlID="txtName" CssClass="form-label">Full Name <span class="required">*</span></asp:Label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="100" placeholder="Your full name" />
                    <asp:RequiredFieldValidator ID="valName" runat="server" ControlToValidate="txtName"
                        ValidationGroup="ContactGroup" CssClass="form-error" Display="Dynamic"
                        ErrorMessage="Please enter your name." Text="Please enter your name." />
                </div>

                <div class="form-group">
                    <asp:Label ID="lblEmail" runat="server" AssociatedControlID="txtEmail" CssClass="form-label">Email Address <span class="required">*</span></asp:Label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" MaxLength="254" placeholder="you@example.com" />
                    <asp:RequiredFieldValidator ID="valEmailRequired" runat="server" ControlToValidate="txtEmail"
                        ValidationGroup="ContactGroup" CssClass="form-error" Display="Dynamic"
                        ErrorMessage="Please enter your email address." Text="Please enter your email address." />
                    <asp:RegularExpressionValidator ID="valEmailFormat" runat="server" ControlToValidate="txtEmail"
                        ValidationGroup="ContactGroup" CssClass="form-error" Display="Dynamic"
                        ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                        ErrorMessage="Please enter a valid email address." Text="Please enter a valid email address." />
                </div>

                <div class="form-row">
                    <div class="form-group">
                        <asp:Label ID="lblSubject" runat="server" AssociatedControlID="txtSubject" CssClass="form-label">Subject <span class="required">*</span></asp:Label>
                        <asp:TextBox ID="txtSubject" runat="server" CssClass="form-control" MaxLength="150" placeholder="How can we help?" />
                        <asp:RequiredFieldValidator ID="valSubject" runat="server" ControlToValidate="txtSubject"
                            ValidationGroup="ContactGroup" CssClass="form-error" Display="Dynamic"
                            ErrorMessage="Please enter a subject." Text="Please enter a subject." />
                    </div>
                    <div class="form-group">
                        <asp:Label ID="lblCategory" runat="server" AssociatedControlID="ddlCategory" CssClass="form-label">Category</asp:Label>
                        <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control">
                            <asp:ListItem Text="General Enquiry" Value="General Enquiry" />
                            <asp:ListItem Text="Course Question" Value="Course Question" />
                            <asp:ListItem Text="Account Support" Value="Account Support" />
                            <asp:ListItem Text="Technical Issue" Value="Technical Issue" />
                            <asp:ListItem Text="Feedback" Value="Feedback" />
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="form-group">
                    <asp:Label ID="lblMessage" runat="server" AssociatedControlID="txtMessage" CssClass="form-label">Message <span class="required">*</span></asp:Label>
                    <asp:TextBox ID="txtMessage" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5" MaxLength="2000" placeholder="Write your message (at least 10 characters)..." />
                    <asp:RequiredFieldValidator ID="valMessage" runat="server" ControlToValidate="txtMessage"
                        ValidationGroup="ContactGroup" CssClass="form-error" Display="Dynamic"
                        ErrorMessage="Please enter your message." Text="Please enter your message." />
                </div>

                <asp:Button ID="btnSend" runat="server" Text="Send Message"
                    CssClass="btn btn-primary" ValidationGroup="ContactGroup"
                    OnClick="btnSend_Click" UseSubmitBehavior="false"
                    OnClientClick="if (!Page_ClientValidate('ContactGroup')) { return false; } this.disabled = true; this.value = 'Sending...';" />
            </div>

        </div>
    </section>

</asp:Content>
