<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="TaskMaster.WebForm.Users" %>

<%@ Register
    Src="~/Components/UserItem.ascx"
    TagPrefix="uc"
    TagName="UserItem" %>

<%@ Register
    Src="~/Components/MessageControl.ascx"
    TagPrefix="uc"
    TagName="Message" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <title>Users | TaskMaster</title>

    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="./Css/Users.css" rel="stylesheet" />
</head>

<body>

    <form id="form1" runat="server">

        <asp:ScriptManager
            ID="ScriptManager1"
            runat="server"
            EnablePageMethods="true" />

        <uc:Message
            ID="MessageBox"
            runat="server" />

        <main class="page">

            <div class="ambient ambient-one"></div>
            <div class="ambient ambient-two"></div>

            <div class="container">

                <!-- Navigation -->
                <nav class="topbar">

                    <div class="brand">
                        <div class="brand-icon">T</div>
                        <span>TaskMaster</span>
                    </div>

                    <div class="topbar-right">
                        <a class="top-link" href="Default.aspx">Dashboard
                        </a>

                        <a class="top-link active" href="Users.aspx">Users
                        </a>
                    </div>

                </nav>

                <!-- Page Heading -->
                <header class="page-heading">

                    <div>
                        <span class="eyebrow">TEAM MANAGEMENT</span>

                        <h1>Team Members</h1>

                        <p class="subtitle">
                            Manage your team members, review their roles,
                            and track their progress.
                       
                        </p>
                    </div>

                    <a class="add-button" href="Default.aspx">
                        <span>＋</span>
                        Add New User
                    </a>

                </header>

                <!-- Statistics -->
                <section class="stats">

                    <article class="stat-card">

                        <div class="stat-icon">♙</div>

                        <div>
                            <div class="stat-label">Total Users</div>
                            <div class="stat-value userCount">128</div>
                        </div>

                    </article>

                    <article class="stat-card">

                        <div class="stat-icon">✳</div>

                        <div>
                            <div class="stat-label">Interns</div>
                            <div class="stat-value internCount">96</div>
                        </div>

                    </article>

                    <article class="stat-card">

                        <div class="stat-icon">✦</div>

                        <div>
                            <div class="stat-label">Designers</div>
                            <div class="stat-value designerCount">32</div>
                        </div>

                    </article>

                </section>

                <!-- Users Panel -->
                <section class="users-panel">

                    <header class="panel-header">

                        <div>
                            <h2 class="panel-title">All Users</h2>

                            <p class="panel-description">
                                A complete overview of registered team members.
                           
                            </p>
                        </div>

                        <span class="total-badge">128 MEMBERS
                        </span>

                    </header>

                    <!-- Filters -->
                    <div class="filters">

                        <div class="search-wrap">

                            <span class="search-icon">⌕</span>

                            <asp:TextBox
                                ID="txtSearch"
                                runat="server"
                                CssClass="search-input"
                                placeholder="Search by name or username..." />

                        </div>

                        <asp:Button
                            ID="btnSearch"
                            runat="server"
                            Text="Search"
                            CssClass="search-button"
                            OnClick="btnSearch_Click" />

                        <select
                            class="role-filter"
                            aria-label="Filter by role">

                            <option value="">All roles</option>
                            <option value="Intern">Interns</option>
                            <option value="Designer">Designers</option>

                        </select>

                    </div>

                    <!-- Users Table -->
                    <div class="table-wrap">

                        <table class="users-table">

                            <thead>
                                <tr>
                                    <th>User</th>
                                    <th>Role</th>
                                    <th>Level</th>
                                    <th>Score</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>

                            <tbody>

                                <asp:Repeater
                                    ID="UsersRepeater"
                                    runat="server">

                                    <ItemTemplate>

                                        <uc:UserItem
                                            ID="UserItem"
                                            runat="server" />

                                    </ItemTemplate>

                                </asp:Repeater>

                            </tbody>

                        </table>

                    </div>

                    <!-- Footer -->
                    <footer class="panel-footer">

                        <span class="footer-note">Showing sample users. Search, filtering,
                            pagination, and actions are UI placeholders.
                        </span>

                        <!-- Pagination -->
                        <nav class="pagination" aria-label="Pagination">

                            <asp:Button
                                runat="server"
                                ID="btnPreviousPage"
                                class="page-number previous"
                                OnClick="btnPreviousPage_Click"
                                Text="Previous Page" />

                            <span
                                id="CurrentPage"
                                runat="server"
                                class="page-number active current-page">Page 1 of 10
                            </span>

                            <asp:Button
                                runat="server"
                                ID="btnNextPage"
                                class="page-number next"
                                href="?page=2"
                                OnClick="btnNextPage_Click"
                                Text="Next Page" />


                        </nav>

                    </footer>

                </section>

                <!-- Bottom Caption -->
                <footer class="caption">

                    <span class="caption-dot"></span>

                    YOUR TEAM. YOUR PROGRESS.

               
                </footer>

            </div>

        </main>

    </form>

    <script src="./Scrypts/scrypt.js" type="module"></script>

</body>
</html>
