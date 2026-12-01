using System;

namespace GA.AnimationInstancing
{
	[Serializable]
	public struct BakedClip
	{
		public string name;

		public int nameHash;

		public int animationIndex;

		public int totalFrame;

		public int fps;

		public bool looping;
	}
}
