using MSPCS.Extensions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MspDebug.Forms
{
    public class JsonTreeView2 : TreeView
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

            public static void AddNode(JToken token, TreeNode inTreeNode, Stack<IndexContainer> s)
            {
                if (token.Type == JTokenType.Object)
                {
                    var obj = (JObject)token;
                    s.Push(new IndexContainer());

                    foreach (var property in obj.Properties())
                    {
                        var childNode = inTreeNode.Nodes[inTreeNode.Nodes.Add(new TreeNode($"{property.Name} <{(property.Value.Type == JTokenType.Object ? (((JObject)property.Value).ContainsKey("AMF_CLASSNAME") ? "ASObject" : property.Value.Type.ToString()) : property.Value.Type.ToString())}>") { Tag = property })];
                        AddNode(property.Value, childNode, s);
                    }

                    s.Pop();
                }
                else if (token.Type == JTokenType.Array)
                {
                    var array = (JArray)token;
                    var arrType = "";

                    if(array.Count > 0)
                        if(array.Last?.Type == JTokenType.Object)
                            if(((JObject)array.Last).ContainsKey("IsArrayCollection"))
                                arrType = "ArrayCollection";

                    s.Push(new IndexContainer());

                    for (int i = 0; i < array.Count; i++)
                    {
                        var childNode = inTreeNode.Nodes[inTreeNode.Nodes.Add(new TreeNode($"[{i}] <{(!string.IsNullOrEmpty(arrType) ? arrType : array[i].Type.ToString())}>") { Tag = array[i] })];
                        AddNode(array[i], childNode, s);
                    }

                    s.Pop();
                }
                else
                {
                    var value = JsonConvert.SerializeObject(((JValue)token).Value);
                    var isHexStr = value.Length > 64 && value.Replace("\"", "").IsHexStr();

                    if(isHexStr)
                        inTreeNode.Nodes.Add(new TreeNode($"{value.Substring(0, 64)}\"") { ToolTipText = value, Tag = token });
                    else
                        inTreeNode.Nodes.Add(new TreeNode(value) { Tag = token });
                }
            }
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

                if (obj.Type == JTokenType.Object)
                    _node.Text += $" <{(((JObject)obj).ContainsKey("AMF_CLASSNAME") ? "ASObject" : obj.Type.ToString())}>";

                if (obj.Type == JTokenType.Array)
                    if(((JArray)obj).Count > 0)
                        if (obj.Last?.Type == JTokenType.Object)
                        {
                            if (((JObject)obj.Last).ContainsKey("IsArrayCollection"))
                                _node.Text += " <ArrayCollection>";
                            else
                                _node.Text += $" <{obj.Type}>";
                        }
                        else
                            _node.Text += $" <{obj.Type}>";

                ObjectToTreeView.AddNode(_object, _node, s);
                _node.ExpandAll();
                this.Nodes[0].EnsureVisible();
                s.Pop();
            }
            finally
            {
                EndUpdate();
            }
        }

        public JsonTreeView2()
        {
            BeforeLabelEdit += OnBeforeLabelEdit;
            AfterLabelEdit += OnAfterLabelEdit;
        }

        private void OnBeforeLabelEdit(object sender, NodeLabelEditEventArgs e)
            => e.CancelEdit = e.Node.Tag == null;

        private void OnAfterLabelEdit(object sender, NodeLabelEditEventArgs e)
        {
            if(string.IsNullOrEmpty(e.Label))
                return;

            var originalToken = (JToken)e.Node.Tag;
            var newText = e.Label;

            if(string.IsNullOrWhiteSpace(newText))
            {
                e.CancelEdit = true;
                return;
            }

            // let newtonsoft create a new value based on user entry
            JValue newValue;

            try
            {
                newValue = JsonConvert.DeserializeObject<JValue>(newText);
            }
            catch (JsonReaderException)
            {
                e.CancelEdit = true;
                return;
            }

            // types must match(unless it's null)
            var origType = ((JValue)originalToken).Type;
            if ((origType == JTokenType.Null) || (newValue.Type == JTokenType.Null))
            {
                // we are going to skip this conversion because there is no type
            }
            else
            {
                if (origType != newValue.Type)
                {
                    e.CancelEdit = true;
                    return;
                }
            }

            // set it
            ((JValue)originalToken).Value = newValue?.Value;
            var serialized = JsonConvert.SerializeObject(((JValue)originalToken).Value);
            var isHexStr = serialized.Length > 64 && serialized.Replace("\"", "").IsHexStr();

            // reset the value incase the value text changed
            e.CancelEdit = true;
            e.Node.Text = $"{(isHexStr ? serialized.Substring(0, 64) + "...\"" : serialized)}";

            if(isHexStr)
                e.Node.ToolTipText = serialized;

            // fire off notification
            OnJsonObjectChanged?.Invoke(this, EventArgs.Empty);
        }

    }
}
