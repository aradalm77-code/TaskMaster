<%@ Control Language="C#"
    AutoEventWireup="true"
    CodeBehind="ErrorLogItem.ascx.cs"
    Inherits="TaskMaster.WebForm.Components.ErrorLogItem" %>

<tr id="logRow" runat="server">

    <td>
        <span class="exception-badge">
            <asp:Literal ID="litExceptionType" runat="server" Mode="Encode" />
        </span>
    </td>

    <td>
        <div class="message-cell">
            <asp:Literal ID="litMessage" runat="server" Mode="Encode" />
        </div>
    </td>

    <td>
        <span class="source-text">
            <asp:Literal ID="litSource" runat="server" Mode="Encode" />
        </span>
    </td>

    <td class="user-id">
        <asp:Literal ID="litUserId" runat="server" Mode="Encode" />
    </td>

    <td class="date-cell">
        <asp:Literal ID="litCreatedAt" runat="server" Mode="Encode" />
    </td>

    <td>
        <a id="lnkDetails" runat="server" class="details-button">
            <span>View Details</span>
            <span class="button-arrow">→</span>
        </a>
    </td>

</tr>