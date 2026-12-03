<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ErrorLogs.aspx.cs" Inherits="TaskMaster.WebForm.ErrorLogs" %>

<%@ Register
    Src="~/Components/ErrorLogItem.ascx"
    TagPrefix="uc"
    TagName="ErrorLogItem" %>

<%@ Register
    Src="~/Components/MessageControl.ascx"
    TagPrefix="uc"
    TagName="Message" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <title>Error Logs | TaskMaster</title>
    <link href="Css/ErrorLogs.css" rel="stylesheet" />
</head>

<body>
    <form runat="server">

        <uc:Message
            ID="MessageBox"
            runat="server" />

        <main class="page-container">

            <!-- Header -->
            <header class="page-header">
                <div>
                    <div class="breadcrumb">
                        <span>Dashboard</span>
                        <span class="breadcrumb-separator">/</span>
                        <span class="current">System Logs</span>
                    </div>

                    <h1>Error Logs</h1>

                    <p class="page-description">
                        Monitor, review, and investigate application errors.
               
                    </p>
                </div>

                <div class="header-status">
                    <span class="status-indicator"></span>
                    System Monitoring
           
                </div>
            </header>

            <!-- Statistics -->
            <section class="stats-grid">

                <article class="stat-card">
                    <div class="stat-icon total-icon">⌘</div>
                    <div class="stat-content">
                        <span class="stat-label">Total Errors</span>
                        <strong class="stat-value">
                            <asp:Literal ID="litTotalErrors" runat="server" />
                        </strong>
                        <span class="stat-caption">All recorded errors</span>
                    </div>
                </article>

                <article class="stat-card">
                    <div class="stat-icon today-icon">◷</div>
                    <div class="stat-content">
                        <span class="stat-label">Today's Errors</span>
                        <strong class="stat-value">
                            <asp:Literal ID="litTodayErrors" runat="server" />
                        </strong>
                        <span class="stat-caption">Recorded today</span>
                    </div>
                </article>

                <article class="stat-card">
                    <div class="stat-icon critical-icon">!</div>
                    <div class="stat-content">
                        <span class="stat-label">Critical Errors</span>
                        <strong class="stat-value">
                            <asp:Literal ID="litCriticalErrors" runat="server" />
                        </strong>
                        <span class="stat-caption">Require immediate attention</span>
                    </div>
                </article>

            </section>

            <!-- Logs Panel -->
            <section class="logs-panel">

                <div class="panel-header">
                    <div>
                        <h2>Application Logs</h2>
                        <p>Review the latest recorded exceptions.</p>
                    </div>

                    <div class="logs-count">
                        <span class="count-dot"></span>
                        <asp:Literal ID="litDisplayedCount" runat="server" />
                        <span>Records</span>
                    </div>
                </div>

                <!-- Table -->
                <div class="table-wrapper">

                    <table class="logs-table">

                        <thead>
                            <tr>
                                <th>HTTP STATUS</th>
                                <th>ERROR MESSAGE</th>
                                <th>SOURCE</th>
                                <th>USER ID</th>
                                <th>DATE & TIME</th>
                                <th>ACTION</th>
                            </tr>
                        </thead>

                        <tbody>

                            <asp:Repeater
                                ID="ErrorLogsRepeater"
                                runat="server"
                                OnItemDataBound="ErrorLogsRepeater_ItemDataBound">

                                <ItemTemplate>

                                    <uc:ErrorLogItem
                                        ID="ErrorLogItem"
                                        runat="server" />

                                </ItemTemplate>

                            </asp:Repeater>

                        </tbody>

                    </table>

                    <asp:Panel
                        ID="pnlEmptyState"
                        runat="server"
                        CssClass="empty-state"
                        Visible="false">

                        <div class="empty-icon">✓</div>

                        <h3>No Error Logs Found</h3>

                        <p>
                            There are no recorded errors yet.
                   
                        </p>

                    </asp:Panel>

                </div>

                <!-- Pagination -->
                <div class="pagination-container">

                    <span class="pagination-info">Showing
                   
                        <asp:Literal ID="litStartRecord" runat="server" />
                        -
                   
                        <asp:Literal ID="litEndRecord" runat="server" />
                        of
                   
                        <asp:Literal ID="litTotalRecords" runat="server" />
                        records
                </span>

                    <div class="pagination-actions">

                        <asp:Button
                            ID="btnPreviousPage"
                            runat="server"
                            Text="← Previous"
                            CssClass="pagination-button"
                            OnClick="btnPreviousPage_Click" />

                        <span class="page-indicator">
                            <asp:Literal ID="litCurrentPage" runat="server" />
                            /
                       
                            <asp:Literal ID="litTotalPages" runat="server" />
                        </span>

                        <asp:Button
                            ID="btnNextPage"
                            runat="server"
                            Text="Next →"
                            CssClass="pagination-button"
                            OnClick="btnNextPage_Click" />

                    </div>

                </div>

            </section>

            <footer class="page-footer">
                <span>TaskMaster</span>
                <span>Application Monitoring Panel</span>
            </footer>

        </main>

    </form>
</body>
</html>
