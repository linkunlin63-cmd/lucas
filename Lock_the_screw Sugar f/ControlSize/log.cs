using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace Lock_the_screw
{
    public class ListBoxLogger
    {
        private class LogMessage
        {
            public string Message { get; set; }
            public Color Color { get; set; }
        }

        private readonly ListBox _listBox;
        private readonly List<LogMessage> _logMessages = new List<LogMessage>();
        private const int MaxItems = 18;

        public ListBoxLogger(ListBox listBox)
        {
            _listBox = listBox ?? throw new ArgumentNullException(nameof(listBox));

            _listBox.DrawMode = DrawMode.OwnerDrawVariable;
            _listBox.DrawItem += ListBox_DrawItem;
            _listBox.MeasureItem += ListBox_MeasureItem;
            _listBox.Resize += ListBox_Resize;
            _listBox.FontChanged += ListBox_FontChanged;
        }

        public void LogInfo(string msg, bool isError)
        {
            if (_listBox.InvokeRequired)
            {
                _listBox.Invoke((Action)(() => LogInfo(msg, isError)));
                return;
            }

            var time = DateTime.Now;
            var messageText = $"{time:HH:mm:ss} : {msg}";
            var color = isError ? Color.Black : Color.Red;
            var logMessage = new LogMessage { Message = messageText, Color = color };

            _logMessages.Add(logMessage);

            if (_logMessages.Count > MaxItems)
            {
                _logMessages.RemoveAt(0);
            }

            RefreshListBox();
        }

        private void RefreshListBox()
        {
            _listBox.BeginUpdate();
            _listBox.Items.Clear();
            foreach (var msg in _logMessages)
            {
                _listBox.Items.Add(msg);
            }
            _listBox.EndUpdate();

            _listBox.TopIndex = _listBox.Items.Count - 1;
            if (_listBox.Items.Count > 0)
            {
                _listBox.SelectedIndex = _listBox.Items.Count - 1;
            }
        }

        private void ListBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _listBox.Items.Count)
            {
                e.Graphics.FillRectangle(new SolidBrush(_listBox.BackColor), e.Bounds);
                return;
            }

            var logMessage = _listBox.Items[e.Index] as LogMessage;
            if (logMessage == null) return;

            e.Graphics.FillRectangle(new SolidBrush(_listBox.BackColor), e.Bounds);

            using (var textBrush = new SolidBrush(logMessage.Color))
            {
                var format = new StringFormat
                {
                    Trimming = StringTrimming.None,
                    FormatFlags = StringFormatFlags.LineLimit,
                    Alignment = StringAlignment.Near,
                    LineAlignment = StringAlignment.Center
                };
                var textRect = new Rectangle(e.Bounds.X + 2, e.Bounds.Y + 2, e.Bounds.Width - 4, e.Bounds.Height - 4);
                e.Graphics.DrawString(logMessage.Message, e.Font, textBrush, textRect, format);
            }
        }

        private void ListBox_MeasureItem(object sender, MeasureItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _listBox.Items.Count) return;

            var logMessage = _listBox.Items[e.Index] as LogMessage;
            if (logMessage == null) return;

            var textSize = e.Graphics.MeasureString(logMessage.Message, _listBox.Font, _listBox.ClientSize.Width - 10);

            e.ItemHeight = Math.Max(20, (int)Math.Ceiling(textSize.Height) + 4);
            e.ItemWidth = _listBox.ClientSize.Width;
        }

        private void ListBox_Resize(object sender, EventArgs e)
        {
            RefreshListBox();
        }

        private void ListBox_FontChanged(object sender, EventArgs e)
        {
            RefreshListBox();
        }
    }
}
