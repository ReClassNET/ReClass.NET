using System.Drawing;
using fartclassNET.Controls;

namespace fartclassNET.Nodes
{
	public class FunctionPtrNode : BaseFunctionPtrNode
	{
		public override void GetUserInterfaceInfo(out string name, out Image icon)
		{
			name = "Function Pointer";
			icon = Properties.Resources.B16x16_Button_Function_Pointer;
		}

		public override Size Draw(DrawContext context, int x, int y)
		{
			return Draw(context, x, y, "FunctionPtr", Name);
		}
	}
}
