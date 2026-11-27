<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Questions.aspx.cs" Inherits="BullEdge.Admin.Questions" MasterPageFile="~/Masterpages/Admin.Master" MaintainScrollPositionOnPostback="true" ValidateRequest="false" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <span class="section-badge">Admin Area</span>
    <h2>Questions</h2>
    <p class="section-subtitle">Questions belong to one quiz. Each question needs at least two options with one correct answer.</p>
    <asp:UpdatePanel ID="upMain" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
    <div class="admin-panel">
        <div class="form-group">
            <label for="ddlCourse" class="form-label">Course</label>
            <asp:DropDownList ID="ddlCourse" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlCourse_SelectedIndexChanged" />
        </div>
        <div class="form-group">
            <label for="ddlQuiz" class="form-label">Quiz</label>
            <asp:DropDownList ID="ddlQuiz" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlQuiz_SelectedIndexChanged" />
        </div>
    </div>
    <div class="admin-panel">
        <h3>Add Question</h3>
        <div class="form-group">
            <label for="txtQuestion" class="form-label">Question Text</label>
            <asp:TextBox ID="txtQuestion" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
        </div>
        <div class="form-group">
            <label for="txtPoints" class="form-label">Marks</label>
            <asp:TextBox ID="txtPoints" runat="server" CssClass="form-control" TextMode="Number" Text="1" />
        </div>
        <div class="form-group">
            <label for="txtOrder" class="form-label">Display Order</label>
            <asp:TextBox ID="txtOrder" runat="server" CssClass="form-control" TextMode="Number" Text="0" />
        </div>
        <asp:Button ID="btnAdd" runat="server" Text="Add Question" CssClass="btn btn-primary" OnClick="btnAdd_Click" />
    </div>
    <div class="admin-panel">
        <div class="table-container">
            <asp:GridView ID="gvQuestions" runat="server" AutoGenerateColumns="false" CssClass="table table-striped"
                DataKeyNames="QuestionId" OnRowCommand="gvQuestions_RowCommand">
                <Columns>
                    <asp:BoundField DataField="DisplayOrder" HeaderText="Order" />
                    <asp:BoundField DataField="QuestionText" HeaderText="Question" />
                    <asp:BoundField DataField="Points" HeaderText="Marks" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate><%# (bool)Eval("IsActive") ? "<span class='badge badge-green'>Active</span>" : "<span class='badge badge-gray'>Inactive</span>" %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <span class="grid-actions">
                            <a href='<%# ResolveUrl("~/Admin/Options.aspx?QuestionId=" + Eval("QuestionId")) %>'>Options</a>
                            |
                            <asp:LinkButton ID="lnkToggle" runat="server" CommandName="ToggleActive" CommandArgument='<%# Eval("QuestionId") %>'
                                Text='<%# (bool)Eval("IsActive") ? "Deactivate" : "Activate" %>' />
                            |
                            <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteQuestion" CommandArgument='<%# Eval("QuestionId") %>'
                                Text="Delete" OnClientClick="return confirm('Delete this question and its options?');" />
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>Select a quiz to view its questions.</EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
    </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
