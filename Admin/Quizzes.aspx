<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Quizzes.aspx.cs" Inherits="BullEdge.Admin.Quizzes" MasterPageFile="~/Masterpages/Admin.Master" MaintainScrollPositionOnPostback="true" ValidateRequest="false" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <span class="section-badge">Admin Area</span>
    <h2>Quizzes</h2>
    <p class="section-subtitle">One quiz per section, plus one final assessment per course.</p>
    <asp:UpdatePanel ID="upMain" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
    <div class="admin-panel">
        <div class="form-group">
            <label for="ddlCourse" class="form-label">Course</label>
            <asp:DropDownList ID="ddlCourse" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlCourse_SelectedIndexChanged" />
        </div>
        <div class="form-group">
            <label for="ddlSection" class="form-label">Section</label>
            <asp:DropDownList ID="ddlSection" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlSection_SelectedIndexChanged" />
        </div>
    </div>
    <div class="admin-panel">
        <h3>Section Quiz</h3>
        <asp:Literal ID="litSectionQuiz" runat="server" />
        <div class="form-group">
            <label for="txtQuizTitle" class="form-label">Title</label>
            <asp:TextBox ID="txtQuizTitle" runat="server" CssClass="form-control" MaxLength="200" />
        </div>
        <div class="form-group">
            <label for="txtQuizDescription" class="form-label">Description</label>
            <asp:TextBox ID="txtQuizDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
        </div>
        <div class="form-group">
            <label for="txtPassing" class="form-label">Passing Score</label>
            <asp:TextBox ID="txtPassing" runat="server" CssClass="form-control" TextMode="Number" Text="70" />
        </div>
        <div class="admin-actions">
            <asp:Button ID="btnSaveQuiz" runat="server" Text="Save Section Quiz" CssClass="btn btn-primary" OnClick="btnSaveQuiz_Click" />
            <asp:Button ID="btnToggleQuiz" runat="server" Text="Activate/Deactivate" CssClass="btn btn-outline" OnClick="btnToggleQuiz_Click" />
            <asp:HyperLink ID="lnkQuestions" runat="server" CssClass="btn btn-outline" Text="Manage Questions" />
        </div>
    </div>
    <div class="admin-panel">
        <h3>Final Assessment (course level)</h3>
        <asp:Literal ID="litFinal" runat="server" />
        <div class="form-group">
            <label for="txtFinalTitle" class="form-label">Title</label>
            <asp:TextBox ID="txtFinalTitle" runat="server" CssClass="form-control" MaxLength="200" />
        </div>
        <div class="form-group">
            <label for="txtFinalDescription" class="form-label">Description</label>
            <asp:TextBox ID="txtFinalDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
        </div>
        <div class="form-group">
            <label for="txtFinalPassing" class="form-label">Passing Score</label>
            <asp:TextBox ID="txtFinalPassing" runat="server" CssClass="form-control" TextMode="Number" Text="70" />
        </div>
        <div class="admin-actions">
            <asp:Button ID="btnSaveFinal" runat="server" Text="Save Final Assessment" CssClass="btn btn-primary" OnClick="btnSaveFinal_Click" />
        </div>
    </div>
    </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
