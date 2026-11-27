<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Footer.ascx.cs" Inherits="BullEdge.Controls.Footer" %>

<footer class="footer">
    <div class="footer-container">
        <div class="footer-brand">
            <h3>BullEdge</h3>
            <p>Structured trading education for learners who want to build practical market knowledge step by step.</p>
        </div>
        <div class="footer-column">
            <h4>Quick Links</h4>
            <ul>
                <li><a href="<%= ResolveUrl("~/Default.aspx") %>">Home</a></li>
                <li><a href="<%= ResolveUrl("~/Guest/Courses.aspx") %>">Courses</a></li>
                <li><a href="<%= ResolveUrl("~/Guest/About.aspx") %>">About</a></li>
                <li><a href="<%= ResolveUrl("~/Guest/Contact.aspx") %>">Contact</a></li>
            </ul>
        </div>
        <div class="footer-column">
            <h4>Learning</h4>
            <ul>
                <li><a href="<%= ResolveUrl("~/Guest/Courses.aspx") %>">Beginner</a></li>
                <li><a href="<%= ResolveUrl("~/Guest/Courses.aspx") %>">Intermediate</a></li>
                <li><a href="<%= ResolveUrl("~/Guest/Courses.aspx") %>">Advanced</a></li>
            </ul>
        </div>
        <div class="footer-column">
            <h4>Account</h4>
            <ul>
                <li><a href="<%= ResolveUrl("~/Account/Login.aspx") %>">Login</a></li>
                <li><a href="<%= ResolveUrl("~/Account/Register.aspx") %>">Register</a></li>
            </ul>
        </div>
    </div>
    <div class="footer-bottom">
        <p><asp:Literal ID="litCopyright" runat="server" Mode="Encode" Text="© 2026 BullEdge. All rights reserved." /></p>
        <p>Educational platform only.</p>
    </div>
</footer>
