using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lock_the_screw
{
    class Struct//段代码定义了一个名为 ControlSizeInfo 的结构体（struct），用于存储控件的原始尺寸和位置。让我逐行解释这段代码的意义：

    {

        public class FormResizeHelper
        {
            private int iFormWidth;
            private int iFormHeight;

            public FormResizeHelper(int formWidth, int formHeight)
            {
                iFormWidth = formWidth;
                iFormHeight = formHeight;
            }

            public void WriteInTags(Control cons)
            {
                foreach (Control con in cons.Controls)
                {
                    string strConInfo = $"{con.Width}?{con.Height}?{con.Left}?{con.Top}?{con.Font.Size}";
                    con.Tag = strConInfo;

                    if (con.Controls.Count > 0)
                    {
                        WriteInTags(con);
                    }
                }
            }

            public void ResizeAllControls(Control cons, double scaleX, double scaleY)
            {
                foreach (Control con in cons.Controls)
                {
                    if (con.Tag == null) continue;

                    var tags = con.Tag.ToString().Split('?');
                    int iWidthOld = Convert.ToInt32(tags[0]);
                    int iHeightOld = Convert.ToInt32(tags[1]);
                    int iLeftOld = Convert.ToInt32(tags[2]);
                    int iTopOld = Convert.ToInt32(tags[3]);
                    double dFontSizeOld = Convert.ToDouble(tags[4]);

                    con.Width = Convert.ToInt32(iWidthOld * scaleX);
                    con.Height = Convert.ToInt32(iHeightOld * scaleY);
                    con.Left = Convert.ToInt32(iLeftOld * scaleX);
                    con.Top = Convert.ToInt32(iTopOld * scaleY);

                    if (!(con is ListBox))
                    {
                        con.Font = new Font(con.Font.Name, (float)(dFontSizeOld * scaleX), con.Font.Style);
                    }

                    if (con.Controls.Count > 0)
                    {
                        ResizeAllControls(con, scaleX, scaleY);
                    }
                }
            }

            public void HandleResize(Form form)
            {
                double scaleX = form.Width * 1.0 / iFormWidth;
                double scaleY = form.Height * 1.0 / iFormHeight;
                ResizeAllControls(form, scaleX, scaleY);
            }
        }
    }
}
