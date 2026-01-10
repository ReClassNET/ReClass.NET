using fartclassNET.Nodes;

namespace fartclassNET.DataExchange.fartclass.Legacy
{
	public class ClassInstanceArrayNode : BaseClassArrayNode
	{
		protected override bool PerformCycleCheck => true;

		public override BaseNode GetEquivalentNode(int count, ClassNode classNode)
		{
			var classInstanceNode = new ClassInstanceNode();
			classInstanceNode.ChangeInnerNode(classNode);

			var arrayNode = new ArrayNode { Count = count };
			arrayNode.ChangeInnerNode(classInstanceNode);
			arrayNode.CopyFromNode(this);

			return arrayNode;
		}
	}
}
