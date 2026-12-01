using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GA
{
	public class ScreenshotStorage
	{
		private class ScreenshotEntry
		{
			public string Name;

			public byte[] Data;
		}

		public const int MAX_SCREENSHOTS = 100;

		public const int MAX_SCREENSHOT_CHUNKS = 5;

		private const int CHUNK_SIZE = 20;

		private List<List<ScreenshotEntry>> m_Chunks = new List<List<ScreenshotEntry>>();

		private bool m_IsDirty;

		private HashSet<int> m_DirtyChunks = new HashSet<int>();

		private readonly Func<string, byte[]> _loader;

		private readonly Action<string, byte[], Action<bool>> _saver;

		public int Count
		{
			get
			{
				int num = 0;
				foreach (List<ScreenshotEntry> chunk in m_Chunks)
				{
					num += chunk.Count;
				}
				return num;
			}
		}

		public ScreenshotStorage(Func<string, byte[]> loader, Action<string, byte[], Action<bool>> saver)
		{
			_loader = loader;
			_saver = saver;
		}

		public string GetName(int index)
		{
			return GetEntry(index)?.Name;
		}

		public int FindIndexByName(string name)
		{
			int num = 0;
			for (int i = 0; i < m_Chunks.Count; i++)
			{
				List<ScreenshotEntry> list = m_Chunks[i];
				for (int j = 0; j < list.Count; j++)
				{
					if (list[j].Name == name)
					{
						return num;
					}
					num++;
				}
			}
			return -1;
		}

		public Texture2D GetTexture(int index)
		{
			ScreenshotEntry entry = GetEntry(index);
			if (entry == null)
			{
				Debug.LogWarning($"[ScreenshotStorage] GetTexture Null entry for index: {index}");
				return null;
			}
			Texture2D texture2D = new Texture2D(2, 2);
			texture2D.LoadImage(entry.Data, markNonReadable: false);
			return texture2D;
		}

		public void Add(byte[] jpgData, string name)
		{
			if (jpgData == null || jpgData.Length == 0)
			{
				return;
			}
			if (Count >= 100)
			{
				RemoveAt(0);
			}
			for (int i = 0; i < m_Chunks.Count; i++)
			{
				if (m_Chunks[i].Count < 20)
				{
					m_Chunks[i].Add(new ScreenshotEntry
					{
						Name = name,
						Data = jpgData
					});
					m_DirtyChunks.Add(i);
					m_IsDirty = true;
					return;
				}
			}
			List<ScreenshotEntry> list = new List<ScreenshotEntry>();
			list.Add(new ScreenshotEntry
			{
				Name = name,
				Data = jpgData
			});
			m_Chunks.Add(list);
			int item = m_Chunks.Count - 1;
			m_DirtyChunks.Add(item);
			m_IsDirty = true;
		}

		public void RemoveAt(int index)
		{
			if (index < 0)
			{
				return;
			}
			int num = index / 20;
			int num2 = index % 20;
			if (num >= m_Chunks.Count)
			{
				return;
			}
			List<ScreenshotEntry> list = m_Chunks[num];
			if (num2 >= list.Count)
			{
				return;
			}
			list.RemoveAt(num2);
			for (int i = num; i < m_Chunks.Count - 1; i++)
			{
				List<ScreenshotEntry> list2 = m_Chunks[i];
				List<ScreenshotEntry> list3 = m_Chunks[i + 1];
				if (list3.Count > 0)
				{
					list2.Add(list3[0]);
					list3.RemoveAt(0);
				}
			}
			if (m_Chunks[m_Chunks.Count - 1].Count == 0)
			{
				m_Chunks.RemoveAt(m_Chunks.Count - 1);
			}
			for (int j = num; j < m_Chunks.Count; j++)
			{
				m_DirtyChunks.Add(j);
			}
			m_IsDirty = true;
		}

		public void Clear()
		{
			m_Chunks.Clear();
			m_DirtyChunks.Clear();
			m_IsDirty = false;
		}

		public void LoadAll()
		{
			Clear();
			int num = 0;
			while (true)
			{
				string chunkFileName = GetChunkFileName(num);
				byte[] array = _loader(chunkFileName);
				if (array == null || array.Length == 0)
				{
					break;
				}
				List<ScreenshotEntry> item = ParseChunk(array);
				m_Chunks.Add(item);
				num++;
			}
			Debug.Log($"[ScreenshotStorage] LoadAll DONE, total chunks: {m_Chunks.Count}");
		}

		private List<ScreenshotEntry> ParseChunk(byte[] data)
		{
			List<ScreenshotEntry> list = new List<ScreenshotEntry>();
			using MemoryStream input = new MemoryStream(data);
			using BinaryReader binaryReader = new BinaryReader(input);
			int num = binaryReader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				string name = binaryReader.ReadString();
				int count = binaryReader.ReadInt32();
				byte[] data2 = binaryReader.ReadBytes(count);
				list.Add(new ScreenshotEntry
				{
					Name = name,
					Data = data2
				});
			}
			return list;
		}

		public void Flush()
		{
			if (!m_IsDirty)
			{
				return;
			}
			List<int> list = new List<int>();
			foreach (int dirtyChunk in m_DirtyChunks)
			{
				if (dirtyChunk >= 0)
				{
					list.Add(dirtyChunk);
				}
			}
			if (list.Count == 0)
			{
				m_DirtyChunks.Clear();
				m_IsDirty = false;
			}
			else
			{
				list.Sort();
				SaveChunkSequential(list, 0);
			}
		}

		private void SaveChunkSequential(List<int> chunks, int index)
		{
			if (index >= chunks.Count)
			{
				m_DirtyChunks.Clear();
				m_IsDirty = false;
				return;
			}
			int chunkIndex = chunks[index];
			byte[] arg = BuildChunk(chunkIndex);
			string chunkFileName = GetChunkFileName(chunkIndex);
			_saver(chunkFileName, arg, (bool ok) =>
			{
				SaveChunkSequential(chunks, index + 1);
			});
		}

		private byte[] BuildChunk(int chunkIndex)
		{
			List<ScreenshotEntry> list = ((chunkIndex < 0 || chunkIndex >= m_Chunks.Count) ? new List<ScreenshotEntry>() : m_Chunks[chunkIndex]);
			using MemoryStream memoryStream = new MemoryStream();
			using BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter.Write(list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				ScreenshotEntry screenshotEntry = list[i];
				binaryWriter.Write(screenshotEntry.Name);
				binaryWriter.Write(screenshotEntry.Data.Length);
				binaryWriter.Write(screenshotEntry.Data);
			}
			return memoryStream.ToArray();
		}

		private ScreenshotEntry GetEntry(int index)
		{
			if (index < 0)
			{
				Debug.LogWarning("[ScreenshotStorage] GetEntry invalid index < 0");
				return null;
			}
			int num = index / 20;
			int num2 = index % 20;
			if (num >= m_Chunks.Count)
			{
				Debug.LogWarning("[ScreenshotStorage] GetEntry chunkIndex out of range");
				return null;
			}
			List<ScreenshotEntry> list = m_Chunks[num];
			if (num2 >= list.Count)
			{
				Debug.LogWarning("[ScreenshotStorage] GetEntry localIndex out of range");
				return null;
			}
			return list[num2];
		}

		private string GetChunkFileName(int chunkIndex)
		{
			return string.Format("{0}_{1}", "Screenshots", chunkIndex);
		}

		private void DebugDeleteAllScreenshots()
		{
			m_Chunks.Clear();
			m_DirtyChunks.Clear();
			for (int i = 0; i < 5; i++)
			{
				m_DirtyChunks.Add(i);
			}
			m_IsDirty = true;
			Flush();
		}
	}
}
