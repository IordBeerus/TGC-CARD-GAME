using UnityEngine;

namespace GA.AnimationInstancing
{
	[CreateAssetMenu(fileName = "BakedCharacterArchetype", menuName = "GA/Anim Instancing/Baked Character Archetype", order = 1099)]
	public class BakedCharacterArchetype : ScriptableObject
	{
		[Tooltip("Source AnimInstancing prefab the bake was made from. Editor metadata.")]
		public GameObject sourcePrefab;

		[Tooltip("Bone names in unified order (deduped across all source SMRs). Same length as bindPoses.")]
		public string[] boneNames;

		[Tooltip("Per-bone bindpose in prefab-root local space. Baker composes bone.localToWorldMatrix * bindPoses[i] per frame.")]
		public Matrix4x4[] bindPoses;

		[Tooltip("One entry per source SMR.")]
		public CharacterPiece[] pieces;

		[Tooltip("Total vertex count across all pieces — diagnostic only.")]
		public int totalVertexCount;

		[Tooltip("Bake configuration / log for diagnostics.")]
		[TextArea(4, 16)]
		public string bakeLog;

		[Tooltip("Per-instance texture variation (skin tone, beard / eyebrow / hair shadow maps). Built by the Character Texture Atlas Builder window. Without an atlas, every batched customer renders the bake-time textures.")]
		public CharacterTextureAtlas textureAtlas;
	}
}
