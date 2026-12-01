using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace GA.AnimationInstancing
{
	[CreateAssetMenu(fileName = "CharacterTextureAtlas", menuName = "GA/Anim Instancing/Character Texture Atlas", order = 1100)]
	public class CharacterTextureAtlas : ScriptableObject
	{
		[Tooltip("Skin texture variants (face + body share these).")]
		public Texture2D[] skinSourceTextures;

		[Tooltip("Beard shadow-map variants. Slice resolved from CC's _Beard_Shadow_Map write.")]
		public Texture2D[] beardSourceTextures;

		[Tooltip("Eyebrow shadow-map variants. Slice resolved from CC's _Eyebrow_Shadow_Map write.")]
		public Texture2D[] eyebrowSourceTextures;

		[Tooltip("Hair shadow-map variants. Differs per gender (Male and Female need separate sets).")]
		public Texture2D[] hairSourceTextures;

		private Texture2DArray m_SkinArray;

		private Texture2DArray m_BeardArray;

		private Texture2DArray m_EyebrowArray;

		private Texture2DArray m_HairArray;

		private Dictionary<int, int> m_SkinIdx;

		private Dictionary<int, int> m_BeardIdx;

		private Dictionary<int, int> m_EyebrowIdx;

		private Dictionary<int, int> m_HairIdx;

		public const int SkinFallbackSlice = 1;

		public Texture2DArray skinArray
		{
			get
			{
				if (m_SkinArray == null)
				{
					m_SkinArray = BuildArray(skinSourceTextures, "_SkinArray");
				}
				return m_SkinArray;
			}
		}

		public Texture2DArray beardArray
		{
			get
			{
				if (m_BeardArray == null)
				{
					m_BeardArray = BuildArray(beardSourceTextures, "_BeardArray");
				}
				return m_BeardArray;
			}
		}

		public Texture2DArray eyebrowArray
		{
			get
			{
				if (m_EyebrowArray == null)
				{
					m_EyebrowArray = BuildArray(eyebrowSourceTextures, "_EyebrowArray");
				}
				return m_EyebrowArray;
			}
		}

		public Texture2DArray hairArray
		{
			get
			{
				if (m_HairArray == null)
				{
					m_HairArray = BuildArray(hairSourceTextures, "_HairArray");
				}
				return m_HairArray;
			}
		}

		public int GetSkinIndex(Texture src)
		{
			return Lookup(ref m_SkinIdx, skinSourceTextures, src);
		}

		public int GetBeardIndex(Texture src)
		{
			return Lookup(ref m_BeardIdx, beardSourceTextures, src);
		}

		public int GetEyebrowIndex(Texture src)
		{
			return Lookup(ref m_EyebrowIdx, eyebrowSourceTextures, src);
		}

		public int GetHairIndex(Texture src)
		{
			return Lookup(ref m_HairIdx, hairSourceTextures, src);
		}

		private Texture2DArray BuildArray(Texture2D[] sources, string suffix)
		{
			if (sources == null || sources.Length == 0)
			{
				return null;
			}
			Texture2D texture2D = sources[0];
			if (texture2D == null)
			{
				return null;
			}
			int width = texture2D.width;
			int height = texture2D.height;
			TextureFormat format = texture2D.format;
			bool mipChain = texture2D.mipmapCount > 1;
			int num = 0;
			for (int i = 1; i < sources.Length; i++)
			{
				Texture2D texture2D2 = sources[i];
				if (!(texture2D2 == null) && (texture2D2.format != format || texture2D2.width != width || texture2D2.height != height))
				{
					Debug.LogWarning($"[CharacterTextureAtlas{suffix}] runtime mismatch slice {i} ('{texture2D2.name}' is {texture2D2.width}x{texture2D2.height} {texture2D2.format}, expected {width}x{height} {format}). Slice will be skipped.");
					num++;
				}
			}
			int depth = sources.Length + 1;
			bool linear = !GraphicsFormatUtility.IsSRGBFormat(texture2D.graphicsFormat);
			Texture2DArray texture2DArray = new Texture2DArray(width, height, depth, format, mipChain, linear)
			{
				name = base.name + suffix,
				wrapMode = texture2D.wrapMode,
				filterMode = texture2D.filterMode,
				anisoLevel = texture2D.anisoLevel
			};
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			for (int j = 0; j < sources.Length; j++)
			{
				Texture2D texture2D3 = sources[j];
				if (texture2D3 == null || texture2D3.format != format || texture2D3.width != width || texture2D3.height != height)
				{
					continue;
				}
				int mipmapCount = texture2D3.mipmapCount;
				int num5 = j + 1;
				if (!texture2D3.isReadable)
				{
					Debug.LogWarning($"[CharacterTextureAtlas{suffix}] source[{j}] '{texture2D3.name}' is not CPU-readable — falling back to Graphics.CopyTexture (may produce corrupt slice on Switch). Mark the texture asset's 'Read/Write Enabled' on.");
					for (int k = 0; k < mipmapCount; k++)
					{
						Graphics.CopyTexture(texture2D3, 0, k, texture2DArray, num5, k);
					}
					num4++;
					num3++;
				}
				else
				{
					for (int l = 0; l < mipmapCount; l++)
					{
						NativeArray<byte> pixelData = texture2D3.GetPixelData<byte>(l);
						texture2DArray.SetPixelData(pixelData, l, num5);
					}
					num2++;
				}
			}
			texture2DArray.Apply(updateMipmaps: false, makeNoLongerReadable: true);
			Debug.Log($"[CharacterTextureAtlas{suffix}] built {texture2DArray.width}x{texture2DArray.height}x{texture2DArray.depth} {texture2DArray.format}; copied={num2} nonReadable={num3} copyTextureFallback={num4} mismatched={num}/{sources.Length}. Slice 0 sacrificial; real sources start at slice 1.");
			return texture2DArray;
		}

		private static int Lookup(ref Dictionary<int, int> cache, Texture2D[] sources, Texture src)
		{
			if (src == null || sources == null)
			{
				return -1;
			}
			if (cache == null)
			{
				cache = new Dictionary<int, int>(sources.Length);
				for (int i = 0; i < sources.Length; i++)
				{
					if (sources[i] != null)
					{
						cache[sources[i].GetInstanceID()] = i + 1;
					}
				}
			}
			if (!cache.TryGetValue(src.GetInstanceID(), out var value))
			{
				return -1;
			}
			return value;
		}

		public void InvalidateLookup()
		{
			m_SkinIdx = (m_BeardIdx = (m_EyebrowIdx = (m_HairIdx = null)));
			m_SkinArray = (m_BeardArray = (m_EyebrowArray = (m_HairArray = null)));
		}
	}
}
