using System.IO;
using UnityEngine;

namespace GA
{
	public class MotorVibrationEnvelope
	{
		private readonly float[] m_low;

		private readonly float[] m_high;

		public float DurationSeconds { get; }

		public float TickRateHz { get; }

		private MotorVibrationEnvelope(float[] low, float[] high, float durationSeconds, float tickRateHz)
		{
			m_low = low;
			m_high = high;
			DurationSeconds = durationSeconds;
			TickRateHz = tickRateHz;
		}

		public static MotorVibrationEnvelope FromBinary(byte[] bytes)
		{
			if (bytes == null || bytes.Length < 4)
			{
				return null;
			}
			using MemoryStream memoryStream = new MemoryStream(bytes);
			using BinaryReader binaryReader = new BinaryReader(memoryStream);
			int num = binaryReader.ReadInt32();
			if (num <= 0)
			{
				return null;
			}
			int num2 = (int)((memoryStream.Length - memoryStream.Position) / 8);
			float[] array = new float[num2];
			float[] array2 = new float[num2];
			for (int i = 0; i < num2; i++)
			{
				array[i] = binaryReader.ReadSingle();
				array2[i] = binaryReader.ReadSingle();
			}
			float durationSeconds = (float)num2 / (float)num;
			return new MotorVibrationEnvelope(array, array2, durationSeconds, num);
		}

		public void Sample(float t, bool loop, out float low, out float high)
		{
			if (m_low.Length == 0)
			{
				low = 0f;
				high = 0f;
			}
			else if (!loop && t >= DurationSeconds)
			{
				low = 0f;
				high = 0f;
			}
			else
			{
				int num = Mathf.Clamp(Mathf.FloorToInt((loop ? Mathf.Repeat(t, DurationSeconds) : t) * TickRateHz), 0, m_low.Length - 1);
				low = m_low[num];
				high = m_high[num];
			}
		}
	}
}
