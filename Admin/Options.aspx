<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Options.aspx.cs" Inherits="BullEdge.Admin.Options" MasterPageFile="~/Masterpages/Admin.Master" MaintainScrollPositionOnPostback="true" ValidateRequest="false" %>
<%-- BullEdge: BullEdge page. (server-only note, never shown) --%>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <span class="section-badge">Admin Area</span>
    <h2>Answer Options</h2>
    <p class="section-subtitle"><asp:Literal ID="litQuestion" runat="server" /> Exactly one option must be marked correct.</p>
    <asp:UpdatePanel ID="upMain" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
    <div class="admin-panel">
        <div class="form-group">
            <label for="ddlQuiz" class="form-label">Quiz</label>
            <asp:DropDownList ID="ddlQuiz" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlQuiz_SelectedIndexChanged" />
        </div>
        <div class="form-group">
            <label for="ddlQuestion" class="form-label">Question</label>
            <asp:DropDownList ID="ddlQuestion" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlQuestion_SelectedIndexChanged" />
        </div>
    </div>
    <div class="admin-panel">
        <h3>Add Option</h3>
        <div class="form-group">
            <label for="txtOption" class="form-label">Option Text</label>
            <asp:TextBox ID="txtOption" runat="server" CssClass="form-control" MaxLength="500" />
        </div>
        <div class="form-group">
            <label for="txtOrder" class="form-label">Display Order</label>
            <asp:TextBox ID="txtOrder" runat="server" CssClass="form-control" TextMode="Number" Text="0" />
        </div>
        <div class="check-list">
            <asp:CheckBox ID="chkCorrect" runat="server" Text="Mark as correct answer" />
        </div>
        <asp:Button ID="btnAdd" runat="server" Text="Add Option" CssClass="btn btn-primary" OnClick="btnAdd_Click" />
    </div>
    <div class="admin-panel">
        <div class="table-container">
            <asp:GridView ID="gvOptions" runat="server" AutoGenerateColumns="false" CssClass="table table-striped"
                DataKeyNames="OptionId" OnRowCommand="gvOptions_RowCommand">
                <Columns>
                    <asp:BoundField DataField="DisplayOrder" HeaderText="Order" />
                    <asp:BoundField DataField="OptionText" HeaderText="Option" />
                    <asp:TemplateField HeaderText="Correct">
                        <ItemTemplate><%# (bool)Eval("IsCorrect") ? "<span class='badge badge-green'>Correct</span>" : "<span class='badge badge-gray'>-</span>" %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <span class="grid-actions">
                            <asp:LinkButton ID="lnkCorrect" runat="server" CommandName="MarkCorrect" CommandArgument='<%# Eval("OptionId") %>' Text="Set Correct" />
                            |
                            <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteOption" CommandArgument='<%# Eval("OptionId") %>'
                                Text="Delete" OnClientClick="return confirm('Delete this option?');" />
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>Select a question to view its options.</EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
    </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
