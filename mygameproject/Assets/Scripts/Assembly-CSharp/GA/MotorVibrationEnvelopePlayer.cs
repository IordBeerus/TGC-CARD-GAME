namespace GA
{
	public class MotorVibrationEnvelopePlayer
	{
		private MotorVibrationEnvelope m_envelope;

		private bool m_loop;

		private float m_elapsed;

		private bool m_playing;

		public void Play(MotorVibrationEnvelope envelope, bool loop)
		{
			m_envelope = envelope;
			m_loop = loop;
			m_elapsed = 0f;
			m_playing = envelope != null;
		}

		public bool Tick(float deltaTime, out float low, out float high)
		{
			if (!m_playing || m_envelope == null)
			{
				low = 0f;
				high = 0f;
				return false;
			}
			m_elapsed += deltaTime;
			m_envelope.Sample(m_elapsed, m_loop, out low, out high);
			if (!m_loop && m_elapsed >= m_envelope.DurationSeconds)
			{
				m_playing = false;
				return false;
			}
			return true;
		}

		public void Stop()
		{
			m_playing = false;
			m_envelope = null;
		}
	}
}
