using MSPCS.Extensions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace MspDebug.Forms
{
    public class JsonTreeView : TreeView
    {
        private JToken _object;

        private event EventHandler OnJsonObjectChanged;

        private static class ObjectToTreeView
        {
            public sealed class IndexContainer
            {
                private int _n;
                public int Inc() => _n++;
            }

            public static void FillTreeView(TreeNode node, JToken tok, Stack<IndexContainer> s)
            {
                if(tok.Type == JTokenType.Object)
                {
                    TreeNode n = node;
                    if(tok.Parent != null)
                    {
                        if(tok.Parent.Type == JTokenType.Property)
                            n = node.Nodes.Add($"{((JProperty)tok.Parent).Name} <{(((JObject)tok).ContainsKey("AMF_CLASSNAME") ? "ASObject" : tok.Type.ToString())}>");
                        else
                            n = node.Nodes.Add($"[{s.Peek().Inc()}] <{(((JObject)tok).ContainsKey("AMF_CLASSNAME") ? "ASObject" : tok.Type.ToString())}>");
                    }
                    s.Push(new IndexContainer());
                    foreach(var p in tok.Children<JProperty>())
                        FillTreeView(n, p.Value, s);
                    s.Pop();
                }
                else if(tok.Type == JTokenType.Array)
                {
                    TreeNode n = node;
                    if(tok.Parent != null)
                    {
                        if(tok.Parent.Type == JTokenType.Property)
                        {
                            if(tok.Last?.Type == JTokenType.Object)
                                if(((JObject)tok.Last).ContainsKey("IsArrayCollection"))
                                    n = node.Nodes.Add($"{((JProperty)tok.Parent).Name} <ArrayCollection>");
                                else
                                    n = node.Nodes.Add($"{((JProperty)tok.Parent).Name} <{tok.Type}>");
                            else
                                n = node.Nodes.Add($"{((JProperty)tok.Parent).Name} <{tok.Type}>");
                        }
                        else
                        {
                            if(tok.Last?.Type == JTokenType.Object)
                                if(((JObject)tok.Last).ContainsKey("IsArrayCollection"))
                                    n = node.Nodes.Add($"[{s.Peek().Inc()}] <ArrayCollection>");
                                else
                                    n = node.Nodes.Add($"[{s.Peek().Inc()}] <{tok.Type}>");
                            else
                                n = node.Nodes.Add($"[{s.Peek().Inc()}] <{tok.Type}>");
                        }
                    }
                    s.Push(new IndexContainer());
                    foreach(var p in tok)
                        FillTreeView(n, p, s);
                    s.Pop();
                }
                else
                {
                    var value = JsonConvert.SerializeObject(((JValue)tok).Value);
                    var isHexStr = value.Length > 64 && value.Replace("\"", "").IsHexStr();
                    string name;

                    if(tok.Parent != null)
                    {
                        if(tok.Parent.Type == JTokenType.Property)
                            name = $"{((JProperty)tok.Parent).Name} <{tok.Type}> : {(isHexStr ? value.Substring(0, 64) + "...\"" : value)}";
                        else
                            name = $"[{s.Peek().Inc()}] <{tok.Type}> : {(isHexStr ? value.Substring(0, 64) + "...\"" : value)}";
                    }
                    else
                        name = $"[{s.Peek().Inc()}] <{tok.Type}> : {(isHexStr ? value.Substring(0, 64) + "...\"" : value)}";
                    // NEW: store a reference to this token

                    if(isHexStr)
                    {
                        TreeNode n = new TreeNode(name)
                        {
                            Tag = tok,
                            ToolTipText = value
                        };

                        node.Nodes.Add(n);
                    }
                    else
                        node.Nodes.Add(name).Tag = tok;
                }
            }
        }

        public JsonTreeView()
        {
            BeforeLabelEdit += OnBeforeLabelEdit;
            AfterLabelEdit += OnAfterLabelEdit;
        }

        private void OnBeforeLabelEdit(object sender, NodeLabelEditEventArgs e)
            => e.CancelEdit = e.Node.Tag == null;

        private void OnAfterLabelEdit(object sender, NodeLabelEditEventArgs e)
        {
            if(string.IsNullOrEmpty(e.Label)) { return; }

            var originalToken = (JToken)e.Node.Tag;
            var newText = e.Label;

            // must have separator
            var indSplit = newText.IndexOf(" :");
            if(indSplit == -1)
            {
                e.CancelEdit = true;
                return;
            }

            // front must match original name
            if(!newText.StartsWith(e.Node.Text.Substring(0, indSplit + 2)))
            {
                e.CancelEdit = true;
                return;
            }

            // new text should have value
            var newTextValue = newText.Substring(indSplit + 2).Trim();
            if(string.IsNullOrWhiteSpace(newTextValue))
            {
                e.CancelEdit = true;
                return;
            }

            // let newtonsoft create a new value based on user entry
            JValue newValue;
            try
            {
                newValue = JsonConvert.DeserializeObject<JValue>(newTextValue);
            }
            catch(JsonReaderException)
            {
                e.CancelEdit = true;
                return;
            }

            // types must match(unless it's null)
            {
                var origType = ((JValue)originalToken).Type;
                if((origType == JTokenType.Null) ||(newValue.Type == JTokenType.Null))
                {
                    // we are going to skip this conversion because there is no type
                }
                else
                {
                    if(origType != newValue.Type)
                    {
                        e.CancelEdit = true;
                        return;
                    }
                }
            }

            // set it
            ((JValue)originalToken).Value = newValue?.Value;
            var serialized = JsonConvert.SerializeObject(((JValue)originalToken).Value);
            var isHexStr = serialized.Length > 64 && serialized.Replace("\"", "").IsHexStr();

            // reset the value incase the value text changed
            e.CancelEdit = true;
            e.Node.Text = $"{e.Node.Text.Substring(0, indSplit + 3)}" +
                $"{(isHexStr ? serialized.Substring(0, 64) + "...\"" : serialized)}";

            if(isHexStr)
                e.Node.ToolTipText = serialized;

            // fire off notification
            OnJsonObjectChanged?.Invoke(this, EventArgs.Empty);
        }

        public void SetJsonObject(JToken obj)
        {
            BeginUpdate();
            try
            {
                Nodes.Clear();

                var s = new Stack<ObjectToTreeView.IndexContainer>();
                s.Push(new ObjectToTreeView.IndexContainer());
                _object = obj;
                TreeNode _node = Nodes.Add("Content");

                if(obj.Type == JTokenType.Object)
                    _node.Text += $" <{(((JObject)obj).ContainsKey("AMF_CLASSNAME") ? "ASObject" : obj.Type.ToString())}>";

                if(obj.Type == JTokenType.Array)
                    if(obj.Last?.Type == JTokenType.Object)
                    {
                        if(((JObject)obj.Last).ContainsKey("IsArrayCollection"))
                            _node.Text += " <ArrayCollection>";
                        else
                            _node.Text += $" <{obj.Type}>";
                    }
                    else
                        _node.Text += $" <{obj.Type}>";

                ObjectToTreeView.FillTreeView(_node, _object, s);
                _node.Expand();
                s.Pop();
            }
            finally
            {
                EndUpdate();
            }
        }
    }
}