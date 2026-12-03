<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="ErrorLogDetails.aspx.cs"
    Inherits="TaskMaster.WebForm.ErrorLogDetails" %>

<%@ Register
    Src="~/Components/MessageControl.ascx"
    TagPrefix="uc"
    TagName="Message" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <title>Error Details | TaskMaster</title>
    <link href="Css/ErrorLogDetails.css" rel="stylesheet" />
</head>

<body>
    <form id="form1" runat="server">
        <uc:Message
            ID="MessageBox"
            runat="server" />

        <main class="page-container">

            <header class="page-header">
                <div>
                    <div class="breadcrumb">
                        <a href="ErrorLogs.aspx">System Logs</a>
                        <span class="breadcrumb-separator">/</span>
                        <span class="current">Error Details</span>
                    </div>

                    <h1>Error Details</h1>

                    <p class="page-description">
                        Detailed information about the recorded application exception.
               
                    </p>
                </div>

                <a href="ErrorLogs.aspx" class="back-button">
                    <span>←</span>
                    Back to Logs
            </a>
            </header>

            <asp:Panel ID="pnlErrorDetails" runat="server">

                <!-- Error Summary -->
                <section class="details-card">

                    <div class="card-header">
                        <div>
                            <span class="section-label">ERROR OVERVIEW</span>
                            <h2>Exception Information</h2>
                        </div>

                        <span class="status-badge">HTTP
                       
                            <asp:Literal ID="litHttpStatus" runat="server" />
                        </span>
                    </div>

                    <div class="details-grid">

                        <div class="detail-item">
                            <span class="detail-label">Log ID</span>
                            <strong>#<asp:Literal ID="litId" runat="server" />
                            </strong>
                        </div>

                        <div class="detail-item">
                            <span class="detail-label">User ID</span>
                            <strong>
                                <asp:Literal ID="litUserId" runat="server" />
                            </strong>
                        </div>

                        <div class="detail-item">
                            <span class="detail-label">HTTP Status Code</span>
                            <strong>
                                <asp:Literal ID="litHttpStatusCode" runat="server" />
                            </strong>
                        </div>

                        <div class="detail-item">
                            <span class="detail-label">Date & Time</span>
                            <strong>
                                <asp:Literal ID="litDate" runat="server" />
                            </strong>
                        </div>

                    </div>

                </section>

                <!-- Description -->
                <section class="details-card">

                    <div class="card-header">
                        <div>
                            <span class="section-label">ERROR MESSAGE</span>
                            <h2>Description</h2>
                        </div>
                    </div>

                    <div class="description-box">
                        <asp:Literal ID="litDescription" runat="server" />
                    </div>

                </section>

                <!-- Target Site -->
                <section class="details-card">

                    <div class="card-header">
                        <div>
                            <span class="section-label">ERROR LOCATION</span>
                            <h2>Target Site</h2>
                        </div>
                    </div>

                    <div class="code-box">
                        <asp:Literal ID="litTargetSite" runat="server" />
                    </div>

                </section>

                <!-- Stack Trace -->
                <section class="details-card stack-card">

                    <div class="card-header">
                        <div>
                            <span class="section-label">DEBUG INFORMATION</span>
                            <h2>Stack Trace</h2>
                        </div>
                    </div>

                    <pre class="stack-trace"><asp:Literal ID="litStackTrace" runat="server" /></pre>

                </section>

            </asp:Panel>

            <!-- Not Found -->
            <asp:Panel ID="pnlNotFound" runat="server"
                CssClass="not-found-card"
                Visible="false">

                <div class="not-found-icon">!</div>

                <h2>Log Not Found</h2>

                <p>
                    The requested error log could not be found.
           
                </p>

                <a href="ErrorLogs.aspx" class="back-button">Back to Error Logs
            </a>

            </asp:Panel>

            <footer class="page-footer">
                <span>TaskMaster</span>
                <span>Application Monitoring Panel</span>
            </footer>

        </main>

    </form>
</body>
</html>
