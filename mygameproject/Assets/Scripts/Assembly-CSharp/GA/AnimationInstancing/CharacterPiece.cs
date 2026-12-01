using System;
using UnityEngine;

namespace GA.AnimationInstancing
{
	[Serializable]
	public struct CharacterPiece
	{
		public string sourceRendererName;

		public Mesh mesh;

		public Material[] materials;

		public int vertexCount;

		public PieceKind sourceKind;

		public string slotLabel;
	}
}
