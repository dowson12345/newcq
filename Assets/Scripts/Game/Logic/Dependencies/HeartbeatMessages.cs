using ProtoBuf;
namespace Msg
{
	[ProtoContract]
	public partial class gamepulse : IPoolMsg
	{
		[ProtoMember(1)]
		public int n { get; set; }

        public void Reset(){
	  n =default;

		}
	}

	[ProtoContract]
	public partial class gamepulseret : IPoolMsg
	{
		[ProtoMember(1)]
		public int n { get; set; }

        public void Reset(){
	  n =default;

		}
	}

}
