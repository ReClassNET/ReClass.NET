using System.Drawing;
using System.Globalization;
using fartclassNET.Controls;
using fartclassNET.Extensions;
using fartclassNET.Memory;
using fartclassNET.UI;

namespace fartclassNET.Nodes
{
	public class UInt64Node : BaseNumericNode
	{
		public override int MemorySize => 8;

		public override void GetUserInterfaceInfo(out string name, out Image icon)
		{
			name = "UInt64 / QWORD";
			icon = Properties.Resources.B16x16_Button_UInt_64;
		}

		public override Size Draw(DrawContext context, int x, int y)
		{
			var value = ReadValueFromMemory(context.Memory);
			return DrawNumeric(context, x, y, context.IconProvider.Unsigned, "UInt64", value.ToString(), $"0x{value:X}");
		}

		public override void Update(HotSpot spot)
		{
			base.Update(spot);

			if (spot.Id == 0 || spot.Id == 1)
			{
				if (ulong.TryParse(spot.Text, out var val) || spot.Text.TryGetHexString(out var hexValue) && ulong.TryParse(hexValue, NumberStyles.HexNumber, null, out val))
				{
					spot.Process.WriteRemoteMemory(spot.Address, val);
				}
			}
		}

		public ulong ReadValueFromMemory(MemoryBuffer memory)
		{
			return memory.ReadUInt64(Offset);
		}
	}
}
