using MSPCS.AMF;
using MSPCS.AMF.Checksum;
using MSPCS.Extensions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Titanium.Web.Proxy;
using Titanium.Web.Proxy.EventArguments;
using Titanium.Web.Proxy.Models;
using System.IO;
using System.Linq;

namespace MspDebug.Forms
{
    public partial class MainFrm : Form
    {

        private List<string> bpList;
        private bool bpEnabled = false;
        private JsonTreeView reqAmfTree;
        private JsonTreeView resAmfTree;

        private ProxyServer proxyServer = null;
        private ExplicitProxyEndPoint explicitEndPoint = new ExplicitProxyEndPoint(IPAddress.Any, 8002);
        private readonly List<string> httpMethodsToIgnore = new List<string>()
        {
            "connect",
            "options",
            "put",
            "delete",
            "trace"
        };

        private TreeNode selectedAmfNode;
        private Dictionary<int, SolarSession> completedSessionData;
        private const string apiFileName = "bpApis.txt";

        #region ProxyStuff
        private void StartProxyServer()
        {
            if(proxyServer is null)
                proxyServer = new ProxyServer()
                {
                    ForwardToUpstreamGateway = true
                };

            proxyServer.ProxyEndPoints.Clear();
            proxyServer.DisableAllSystemProxies();

            proxyServer.BeforeRequest += ProxyServer_BeforeRequest;
            proxyServer.BeforeResponse += ProxyServer_BeforeResponse;
            proxyServer.AfterResponse += ProxyServer_AfterResponse;
            proxyServer.AddEndPoint(explicitEndPoint);
            proxyServer.Start();

            proxyServer.SetAsSystemHttpProxy(explicitEndPoint);
            proxyServer.SetAsSystemHttpsProxy(explicitEndPoint);
        }

        private void CloseProxyServer()
        {
            proxyServer.BeforeRequest -= ProxyServer_BeforeRequest;
            proxyServer.BeforeResponse -= ProxyServer_BeforeResponse;
            proxyServer.AfterResponse -= ProxyServer_AfterResponse;
            proxyServer.Stop();
            proxyServer.DisableAllSystemProxies();
        }

        private async Task ProxyServer_BeforeRequest(object sender, SessionEventArgs sess)
        {
            if(!sess.HttpClient.Request.Url.Contains("mspapis") && !sess.HttpClient.Request.Url.Contains("Gateway.aspx") && httpMethodsToIgnore.Contains(sess.HttpClient.Request.Method.ToLower()))
                return;

            var apiMethod = sess.HttpClient.Request.Url.GetAMFMethod();
            sess.UserData = new SolarSession()
            {
                FullURI = sess.HttpClient.Request.Url,
                APIMethod = apiMethod,
                ReqHeaders = sess.HttpClient.Request.Headers,
                ReqBody = new DesouAMFClient(sess.HttpClient.Request.Method.ToLower() == HttpMethod.Post.Method.ToLower() ? await sess.GetRequestBody() : null)
            };

            if(bpEnabled && bpList.Contains(apiMethod))
            {
                Invoke((Action)(() =>
                {
                    ListViewItem listViewItem = new ListViewItem($"[BP1] {apiMethod}") { Tag = sess };
                    apiList.Items.Add(listViewItem);
                    ((SolarSession)sess.UserData).SessionIndex = apiList.Items.IndexOf(listViewItem);
                }));

                // Pauses the request here till certain buttons are clicked.
                await ((SolarSession)sess.UserData).ReqBreakpoint.Task;

                // After unpausing the request, check if the data was edited. If so, replace body with the new data.
                if(((SolarSession)sess.UserData).ReqBody.IsModified() || ((SolarSession)sess.UserData).ReqBody.IsModified(reqJsonTxt.Text))
                {
                    var reqChecksum = new ChecksumCalculator().createChecksum(new object[] { ((SolarSession)sess.UserData).ReqBody.GetJsonObject() });
                    ((SolarSession)sess.UserData).ReqBody.UpdateHeader("id", false, reqChecksum);
                    sess.SetRequestBody(((SolarSession)sess.UserData).ReqBody.EncodeFromJsonObj(null, AMFEnums.RemotingType.Request));
                }

                return;
            }

            // If no breakpoints, add request to list anyway
            ((SolarSession)sess.UserData).ReqBreakpoint.TrySetResult(true);
            Invoke((Action)(() =>
            {
                ListViewItem listViewItem = new ListViewItem($"[AR1] {apiMethod}") { Tag = sess };
                apiList.Items.Add(listViewItem);
                ((SolarSession)sess.UserData).SessionIndex = apiList.Items.IndexOf(listViewItem);
            }));
        }

        private async Task ProxyServer_BeforeResponse(object sender, SessionEventArgs sess)
        {
            if(!sess.HttpClient.Request.Url.Contains("mspapis") && !sess.HttpClient.Request.Url.Contains("Gateway.aspx") && httpMethodsToIgnore.Contains(sess.HttpClient.Request.Method.ToLower()))
                return;

            var apiMethod = sess.HttpClient.Request.Url.GetAMFMethod();
            ((SolarSession)sess.UserData).ResHeaders = sess.HttpClient.Response.Headers;
            ((SolarSession)sess.UserData).ResBody = new DesouAMFClient(sess.HttpClient.Request.Method.ToLower() == HttpMethod.Post.Method.ToLower() ? await sess.GetResponseBody() : null);

            if(bpEnabled && bpList.Contains(apiMethod) || !breakRes.Enabled && runComp.Enabled)
            {
                Invoke((Action)(() =>
                {
                    apiList.Items[((SolarSession)sess.UserData).SessionIndex].Text = $"[BP2] {apiMethod}";

                    if(!breakRes.Enabled && runComp.Enabled)
                    {
                        MessageBox.Show(sess.HttpClient.Response.ContentType);
                        HandleHeaderRes(((SolarSession)sess.UserData).SessionIndex);

                        switch(sess.HttpClient.Response.ContentType)
                        {
                            case SolarSession.ContentTypes.APPLICATION_AMF:
                                HandleAMFRes(((SolarSession)sess.UserData).SessionIndex);
                                HandleJSONRes(((SolarSession)sess.UserData).SessionIndex);
                                break;

                            case SolarSession.ContentTypes.APPLICATION_JSON:
                                HandleJSONRes(((SolarSession)sess.UserData).SessionIndex);
                                break;

                            default:
                                HandleNonParsedRes();
                                break;
                        }
                    }
                }));

                await ((SolarSession)sess.UserData).ResBreakpoint.Task;

                if(((SolarSession)sess.UserData).ResBody.IsModified() || ((SolarSession)sess.UserData).ResBody.IsModified(resJsonTxt.Text))
                {
                    ((SolarSession)sess.UserData).ResBody.UpdateHeader("hashContent", true, new ChecksumCalculator().createChecksum(new object[] { string.IsNullOrEmpty(((SolarSession)sess.UserData).ReqBody.GetJsonObject()[0]["Ticket"]?.ToString()) ? null : new TicketHeader(((SolarSession)sess.UserData).ReqBody.GetJsonObject()[0]["Ticket"].ToString()), ((SolarSession)sess.UserData).ResBody.GetJsonObject() }));
                    sess.SetResponseBody(((SolarSession)sess.UserData).ResBody.EncodeFromJsonObj(null, AMFEnums.RemotingType.Response));
                }

                return;
            }

            ((SolarSession)sess.UserData).ResBreakpoint.TrySetResult(true);
            Invoke((Action)(() => apiList.Items[((SolarSession)sess.UserData).SessionIndex].Text = $"[AR2] {apiMethod}"));
        }

        private async Task ProxyServer_AfterResponse(object sender, SessionEventArgs sess)
        {
            if(!sess.HttpClient.Request.Url.Contains("mspapis") && !sess.HttpClient.Request.Url.Contains("Gateway.aspx") && httpMethodsToIgnore.Contains(sess.HttpClient.Request.Method.ToLower()))
                return;

            Invoke((Action)(() =>
            {
                apiList.Items[((SolarSession)sess.UserData).SessionIndex].Text = ((SolarSession)sess.UserData).APIMethod;

                if(breakPanel.Visible && apiList.Items[((SolarSession)sess.UserData).SessionIndex].Selected)
                {
                    breakPanel.Hide();
                    breakPanel.Update();

                    if(resHeadTxt.Text == string.Empty)
                    {
                        HandleHeaderRes(((SolarSession)sess.UserData).SessionIndex);

                        switch(sess.HttpClient.Response.ContentType)
                        {
                            case SolarSession.ContentTypes.APPLICATION_AMF:
                                HandleAMFRes(((SolarSession)sess.UserData).SessionIndex);
                                HandleJSONRes(((SolarSession)sess.UserData).SessionIndex);
                                break;

                            case SolarSession.ContentTypes.APPLICATION_JSON:
                                HandleJSONRes(((SolarSession)sess.UserData).SessionIndex);
                                break;

                            default:
                                HandleNonParsedRes();
                                break;
                        }
                    }
                }
            }));

            completedSessionData[((SolarSession)sess.UserData).SessionIndex] = (SolarSession)sess.UserData;
            await Task.Delay(1);
        }
        #endregion

        #region HandlerStuff
        private void HandleNonParsedReq()
        {
            reqAmfTree.LabelEdit = false;
            reqAmfTree.Nodes.Clear();
            reqJsonTxt.ReadOnly = true;
            reqJsonTxt.Text = "N/A";
            reqAmfTree.Nodes.Add("- N/A");
        }

        private void HandleNonParsedRes()
        {
            resAmfTree.LabelEdit = false;
            resAmfTree.Nodes.Clear();
            resJsonTxt.ReadOnly = true;
            resJsonTxt.Text = "N/A";
            resAmfTree.Nodes.Add("- N/A");
        }

        private void HandleHeaderReq(int sessionIndex)
        {
            if(completedSessionData.TryGetValue(sessionIndex, out var sess))
            {
                reqHeadTxt.Text = $"URL : {sess.FullURI}\n";

                foreach(var headerData in sess.ReqHeaders.Headers)
                    reqHeadTxt.Text += $"{headerData.Key} : {headerData.Value.Value}\n";

                reqHeadTxt.Text = reqHeadTxt.Text.Remove(reqHeadTxt.TextLength - 1, 1);
                return;
            }

            var uSess = (SolarSession)((SessionEventArgs)apiList.Items[sessionIndex].Tag).UserData;
            
            if(!(uSess.ReqHeaders is null))
            {
                reqHeadTxt.Text = $"URL : {uSess.FullURI}\n";

                foreach(var headerData in uSess.ReqHeaders.Headers)
                    reqHeadTxt.Text += $"{headerData.Key} : {headerData.Value.Value}\n";

                reqHeadTxt.Text = reqHeadTxt.Text.Remove(reqHeadTxt.TextLength - 1, 1);
            }
        }

        private void HandleAMFReq(int sessionIndex)
        {
            if(completedSessionData.TryGetValue(sessionIndex, out var sess))
            {
                if(breakPanel.Visible)
                {
                    breakPanel.Hide();
                    breakPanel.Update();
                }

                reqAmfTree.LabelEdit = false;
                reqAmfTree.SetJsonObject(sess.ReqBody.GetJsonObject());
                return;
            }

            var uData = (SolarSession)((SessionEventArgs)apiList.Items[sessionIndex].Tag).UserData;
            var isBreakpoint = uData.ReqBreakpoint.Task.Status != TaskStatus.RanToCompletion;

            if(isBreakpoint)
            {
                breakRes.Enabled = true;
                runComp.Enabled = true;

                if(!breakPanel.Visible)
                {
                    breakPanel.Show();
                    breakPanel.Update();
                }
            }

            reqAmfTree.LabelEdit = isBreakpoint;
            reqAmfTree.SetJsonObject(uData.ReqBody.GetJsonObject());
        }

        private void HandleJSONReq(int sessionIndex)
        {
            if(completedSessionData.TryGetValue(sessionIndex, out var sess))
            {
                if(breakPanel.Visible)
                {
                    breakPanel.Hide();
                    breakPanel.Update();
                }

                reqJsonTxt.ReadOnly = true;
                reqJsonTxt.Text = sess.ReqBody.GetJsonObject().ToString();
                return;
            }

            var uData = (SolarSession)((SessionEventArgs)apiList.Items[sessionIndex].Tag).UserData;
            var isBreakpoint = uData.ReqBreakpoint.Task.Status != TaskStatus.RanToCompletion;

            if(isBreakpoint)
            {
                breakRes.Enabled = true;
                runComp.Enabled = true;

                if(!breakPanel.Visible)
                {
                    breakPanel.Show();
                    breakPanel.Update();
                }
            }

            reqJsonTxt.Text = uData.ReqBody.GetJsonObject().ToString();
            reqJsonTxt.ReadOnly = !isBreakpoint;
            //reqJsonTxt.ReadOnly = uData.ReqHeaders.Headers["Content-type"]?.Value != SolarSession.ContentTypes.APPLICATION_JSON;
        }

        private void HandleHeaderRes(int sessionIndex)
        {
            resHeadTxt.Text = "";

            if(completedSessionData.TryGetValue(sessionIndex, out var sess))
            {
                foreach(var headerData in sess.ResHeaders.Headers)
                    resHeadTxt.Text += $"{headerData.Key} : {headerData.Value.Value}\n";

                resHeadTxt.Text = resHeadTxt.Text.Remove(resHeadTxt.TextLength - 1, 1);
                return;
            }

            var uSess = (SolarSession)((SessionEventArgs)apiList.Items[sessionIndex].Tag).UserData;

            if(!(uSess.ResHeaders is null))
            {
                foreach(var headerData in uSess.ResHeaders?.Headers)
                    resHeadTxt.Text += $"{headerData.Key} : {headerData.Value.Value}\n";

                resHeadTxt.Text = resHeadTxt.Text.Remove(resHeadTxt.TextLength - 1, 1);
            }
        }

        private void HandleAMFRes(int sessionIndex)
        {
            if(completedSessionData.TryGetValue(sessionIndex, out var sess))
            {
                if(breakPanel.Visible)
                {
                    breakPanel.Hide();
                    breakPanel.Update();
                }

                resAmfTree.LabelEdit = false;
                resAmfTree.SetJsonObject(sess.ResBody.GetJsonObject());
                return;
            }

            var uData = (SolarSession)((SessionEventArgs)apiList.Items[sessionIndex].Tag).UserData;
            var isBreakpoint = uData.ResBreakpoint.Task.Status != TaskStatus.RanToCompletion;

            if(isBreakpoint)
            {
                breakRes.Enabled = false;
                runComp.Enabled = true;

                if(!breakPanel.Visible)
                {
                    breakPanel.Show();
                    breakPanel.Update();
                }
            }

            resAmfTree.LabelEdit = isBreakpoint;
            resAmfTree.SetJsonObject(uData.ResBody.GetJsonObject());
        }

        private void HandleJSONRes(int sessionIndex)
        {
            if(completedSessionData.TryGetValue(sessionIndex, out var sess))
            {
                if(breakPanel.Visible)
                {
                    breakPanel.Hide();
                    breakPanel.Update();
                }

                resJsonTxt.ReadOnly = true;
                resJsonTxt.Text = sess.ResBody.GetJsonObject().ToString();
                return;
            }

            var uData = (SolarSession)((SessionEventArgs)apiList.Items[sessionIndex].Tag).UserData;
            var isBreakpoint = uData.ResBreakpoint.Task.Status != TaskStatus.RanToCompletion;

            if(isBreakpoint)
            {
                breakRes.Enabled = false;
                runComp.Enabled = true;

                if(!breakPanel.Visible)
                {
                    breakPanel.Show();
                    breakPanel.Update();
                }
            }

            resJsonTxt.Text = uData.ResBody.GetJsonObject().ToString();
            resJsonTxt.ReadOnly = !isBreakpoint;
            //reqJsonTxt.ReadOnly = uData.ReqHeaders.Headers["Content-type"]?.Value != SolarSession.ContentTypes.APPLICATION_JSON;
        }
        #endregion

        public MainFrm()
        {
            CheckForIllegalCrossThreadCalls = false;

            // Initialize tree data
            reqAmfTree = new JsonTreeView
            {
                BackColor = System.Drawing.SystemColors.Control,
                Dock = DockStyle.Fill,
                Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point,((byte)(0))),
                Location = new System.Drawing.Point(3, 3),
                Name = "reqAmfTree",
                Size = new System.Drawing.Size(595, 170),
                TabIndex = 0
            };
            resAmfTree = new JsonTreeView
            {
                BackColor = System.Drawing.SystemColors.Control,
                Dock = DockStyle.Fill,
                Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point,((byte)(0))),
                Location = new System.Drawing.Point(3, 3),
                Name = "resAmfTree",
                Size = new System.Drawing.Size(576, 168),
                TabIndex = 1
            };

            InitializeComponent();

            // Add tree components to the proper controllers
            reqAmfTree.NodeMouseClick += ReqAmfTree_NodeMouseClick;
            resAmfTree.NodeMouseClick += ResAmfTree_NodeMouseClick;
            reqAmf.Controls.Add(reqAmfTree);
            resAmf.Controls.Add(resAmfTree);

            bpList = File.Exists(apiFileName) ? new List<string>(File.ReadAllLines(apiFileName).Where(line => !string.IsNullOrEmpty(line) && !string.IsNullOrWhiteSpace(line))) : new List<string>();
            completedSessionData = new Dictionary<int, SolarSession>();
            solTab.SelectedIndex = 0;

            KeyDown += OnKeyDown;
        }

        private void ResAmfTree_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            reqAmfTree.SelectedNode = null;
            selectedAmfNode = e.Node;

            if(e.Button == MouseButtons.Right)
                amfContextMenu.Show(resAmfTree, e.Location);
        }

        private void ReqAmfTree_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            resAmfTree.SelectedNode = null;
            selectedAmfNode = e.Node;

            if (e.Button == MouseButtons.Right)
                amfContextMenu.Show(reqAmfTree, e.Location);
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            // Add to breakpoints list
            if(e.Control && e.KeyCode == Keys.B)
            {
                if(apiList.SelectedItems.Count == 1)
                    if(!bpList.Contains(apiList.SelectedItems[0].Text))
                    {
                        bpList.Add(apiList.SelectedItems[0].Text);
                        MessageBox.Show($"Added API '{apiList.SelectedItems[0].Text}' to breakpoints!");
                    }

                e.Handled = true;
                e.SuppressKeyPress = true;
            }

            // Remove from breakpoints list
            if(e.Control && e.KeyCode == Keys.R)
            {
                if(apiList.SelectedItems.Count == 1)
                    if(bpList.Contains(apiList.SelectedItems[0].Text))
                    {
                        bpList.Remove(apiList.SelectedItems[0].Text);
                        MessageBox.Show($"Removed API '{apiList.SelectedItems[0].Text}' from breakpoints!");
                    }

                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void label5_Click(object sender, EventArgs e)
            => solTab.SelectTab("Inspectors");

        private void label7_Click(object sender, EventArgs e)
            => MessageBox.Show("Coming soon...");

        private async void button1_Click(object sender, EventArgs e)
        {
            StartProxyServer();
            button1.Enabled = false;
            button2.Enabled = true;
            await Task.CompletedTask;
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            CloseProxyServer();
            button2.Enabled = false;
            button1.Enabled = true;
            await Task.CompletedTask;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach(var item in apiList.Items)
                if(item is ListViewItem listItem && listItem.Tag is SessionEventArgs args && !(args.UserData is null))
                {
                    ((SolarSession)args.UserData).ReqBreakpoint.TrySetResult(true);
                    ((SolarSession)args.UserData).ResBreakpoint.TrySetResult(true);
                }

            completedSessionData.Clear();
            apiList.Items.Clear();

            selPanel.Show();
            selPanel.Update();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            bpEnabled = true;
            button4.Enabled = false;
            button5.Enabled = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            bpEnabled = false;
            button5.Enabled = false;
            button4.Enabled = true;
        }

        private void breakRes_Click(object sender, EventArgs e)
        {
            if(apiList.SelectedItems.Count == 1)
            {
                ((SolarSession)((SessionEventArgs)apiList.SelectedItems[0].Tag).UserData).ReqBreakpoint.TrySetResult(true);
                breakRes.Enabled = false;
                reqAmfTree.LabelEdit = false;
                reqJsonTxt.ReadOnly = true;
            }
        }

        private void runComp_Click(object sender, EventArgs e)
        {
            if(apiList.SelectedItems.Count == 1)
            {
                ((SolarSession)((SessionEventArgs)apiList.SelectedItems[0].Tag).UserData).ReqBreakpoint.TrySetResult(true);
                ((SolarSession)((SessionEventArgs)apiList.SelectedItems[0].Tag).UserData).ResBreakpoint.TrySetResult(true);
                breakRes.Enabled = false;
                runComp.Enabled = false;
                reqAmfTree.LabelEdit = false;
                reqJsonTxt.ReadOnly = true;
                resAmfTree.LabelEdit = false;
            }
        }

        private void apiList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(apiList.SelectedItems.Count == 1)
            {
                var sess = (SessionEventArgs)apiList.SelectedItems[0].Tag;
                int sessionIndex = apiList.Items.IndexOf(apiList.SelectedItems[0]);

                switch(sess.HttpClient.Request.ContentType)
                {
                    case SolarSession.ContentTypes.APPLICATION_AMF:
                        HandleHeaderReq(sessionIndex);
                        HandleAMFReq(sessionIndex);
                        HandleJSONReq(sessionIndex);
                        break;

                    case SolarSession.ContentTypes.APPLICATION_JSON:
                        // Reading json apis coming soon...
                        HandleHeaderReq(sessionIndex);
                        HandleJSONReq(sessionIndex);
                        break;

                    default: HandleHeaderReq(sessionIndex); HandleNonParsedReq(); HandleNonParsedRes(); return;
                }

                switch(sess.HttpClient.Response.ContentType)
                {
                    case SolarSession.ContentTypes.APPLICATION_AMF:
                        HandleHeaderRes(sessionIndex);
                        HandleAMFRes(sessionIndex);
                        HandleJSONRes(sessionIndex);
                        break;

                    case SolarSession.ContentTypes.APPLICATION_JSON:
                        HandleHeaderRes(sessionIndex);
                        HandleJSONRes(sessionIndex);
                        break;

                    default: HandleHeaderRes(sessionIndex); HandleNonParsedRes(); break;
                }

                selPanel.Hide();
                selPanel.Update();
                return;
            }

            selPanel.Show();
            selPanel.Update();
        }

        private void apiList_DoubleClick(object sender, EventArgs e)
        {
            if(apiList.SelectedItems.Count == 1)
            {
                var sess = (SessionEventArgs)apiList.SelectedItems[0].Tag;
                int sessionIndex = apiList.Items.IndexOf(apiList.SelectedItems[0]);

                switch(sess.HttpClient.Request.ContentType)
                {
                    case SolarSession.ContentTypes.APPLICATION_AMF:
                        HandleHeaderReq(sessionIndex);
                        HandleAMFReq(sessionIndex);
                        HandleJSONReq(sessionIndex);
                        reqTab.SelectTab("reqAmf");
                        break;

                    case SolarSession.ContentTypes.APPLICATION_JSON:
                        // Reading json apis coming soon...
                        HandleHeaderReq(sessionIndex);
                        HandleJSONReq(sessionIndex);
                        reqTab.SelectTab("reqJson");
                        break;

                    default: HandleHeaderReq(sessionIndex); HandleNonParsedReq(); HandleNonParsedRes(); return;
                }

                switch(sess.HttpClient.Response.ContentType)
                {
                    case SolarSession.ContentTypes.APPLICATION_AMF:
                        HandleHeaderRes(sessionIndex);
                        HandleAMFRes(sessionIndex);
                        HandleJSONRes(sessionIndex);
                        resTab.SelectTab("resAmf");
                        break;

                    case SolarSession.ContentTypes.APPLICATION_JSON:
                        HandleHeaderRes(sessionIndex);
                        HandleJSONRes(sessionIndex);
                        resTab.SelectTab("resJson");
                        break;

                    default: HandleHeaderRes(sessionIndex); HandleNonParsedRes(); break;
                }

                selPanel.Hide();
                selPanel.Update();

                if(solTab.SelectedTab.Name != "Inspectors")
                    solTab.SelectTab("Inspectors");

                return;
            }

            selPanel.Show();
            selPanel.Update();
        }

        private void MainFrm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Save current api list to file.
            File.WriteAllText(apiFileName, bpList.Count > 0 ? string.Join("\n", bpList) : string.Empty);
            Process.GetCurrentProcess().Kill();
        }

        private void copyAmfValueStrip_Click(object sender, EventArgs e)
        {
            if(!(selectedAmfNode is null) && selectedAmfNode.Text.Contains(" : "))
            {
                if(selectedAmfNode.Text.Length > 64 && selectedAmfNode.Text.Replace("\"", "").IsHexStr())
                    Clipboard.SetText(selectedAmfNode.ToolTipText);
                else
                    Clipboard.SetText(selectedAmfNode.Text.Split(new string[] { " : " }, StringSplitOptions.RemoveEmptyEntries)[1]);

                MessageBox.Show("Copied value to clipboard!");
            }
        }
    }
}