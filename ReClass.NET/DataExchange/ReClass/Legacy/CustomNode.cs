using System;
using System.Collections.Generic;
using System.Drawing;
using fartclassNET.Controls;
using fartclassNET.Nodes;

namespace fartclassNET.DataExchange.fartclass.Legacy
{
	public class CustomNode : BaseNode
	{
		public override int MemorySize => throw new NotImplementedException();

		public override void GetUserInterfaceInfo(out string name, out Image icon)
		{
			throw new NotImplementedException();
		}

		public override int CalculateDrawnHeight(DrawContext context)
		{
			throw new NotImplementedException();
		}

		public override Size Draw(DrawContext context, int x, int y)
		{
			throw new NotImplementedException();
		}

		public IEnumerable<BaseNode> GetEquivalentNodes(int size)
		{
			while (size != 0)
			{
				BaseNode paddingNode;
#if fartclassNET64
				if (size >= 8)
				{
					paddingNode = new Hex64Node();
				}
				else
#endif
				if (size >= 4)
				{
					paddingNode = new Hex32Node();
				}
				else if (size >= 2)
				{
					paddingNode = new Hex16Node();
				}
				else
				{
					paddingNode = new Hex8Node();
				}

				paddingNode.Comment = Comment;

				size -= paddingNode.MemorySize;

				yield return paddingNode;
			}
		}
	}
}
