using UnityEngine;

namespace GA.AnimationInstancing
{
	[CreateAssetMenu(fileName = "BakedAnimationSet", menuName = "GA/Anim Instancing/Baked Animation Set", order = 1101)]
	public class BakedAnimationSet : ScriptableObject
	{
		[Tooltip("Source AnimInstancing prefab the bake was made from. Editor metadata.")]
		public GameObject sourcePrefab;

		[Tooltip("Archetype whose bone order this texture matches.")]
		public BakedCharacterArchetype archetype;

		[Tooltip("Bone-matrix texture (RGBAHalf). See AnimationInstancingBase.cginc.")]
		public Texture2D boneTexture;

		[Tooltip("Block width in pixels. Always 4 (3 used columns + 1 unused).")]
		public int blockWidth;

		[Tooltip("Block height in pixels. Equals bone count — one row per bone.")]
		public int blockHeight;

		public int textureWidth;

		public int textureHeight;

		[Tooltip("Bake FPS (frames sampled per clip-second).")]
		public int fps;

		[Tooltip("Per-clip metadata. animationIndex points at the first global frame in boneTexture.")]
		public BakedClip[] clips;

		[HideInInspector]
		public Matrix4x4[] cpuBoneMatrices;

		[Tooltip("CPU-side bone poses, root-local space, [globalFrame * boneCount + boneIndex]. Empty if the bake had 'Include CPU bones' disabled.")]
		public BakedBoneTRS[] cpuBoneTRS;

		[Tooltip("Bake configuration / log for diagnostics.")]
		[TextArea(4, 16)]
		public string bakeLog;
	}
}
