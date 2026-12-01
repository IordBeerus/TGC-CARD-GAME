using System;
using System.Collections.Generic;
using UnityEngine;

namespace GA.AnimationInstancing
{
	[AddComponentMenu("GA/Animation Instancing/Character Anim Driver")]
	[DefaultExecutionOrder(100)]
	public class CharacterAnimDriver : MonoBehaviour
	{
		[Serializable]
		public struct ClipFadeOverride
		{
			public string clipName;

			[Tooltip("Fade-in duration in seconds. 0 = snap.")]
			public float fadeIn;
		}

		[Tooltip("Render instance this driver controls. Auto-found in Awake if left null.")]
		public CharacterRenderInstance renderInstance;

		[Tooltip("Animator whose parameter values the driver mirrors into clip selection. Customer.cs / Worker.cs continue to call SetBool/SetTrigger on this Animator.")]
		public Animator paramSource;

		[Tooltip("Default crossfade duration between continuous (looping) clips. Used when the target clip is not listed in clipFadeOverrides.")]
		public float defaultCrossfadeDuration = 0.2f;

		[Tooltip("Crossfade into a one-shot clip (e.g. GrabItem). Slightly snappier.")]
		public float oneshotCrossfadeDuration = 0.1f;

		[Tooltip("Playback speed for GrabItem / GrabItemHigh / ScanItem one-shots. Default 1.75 tightens the take-item reach so items don't finish their lerp into the bag before the grab motion completes.")]
		public float grabItemPlaySpeed = 1.75f;

		[Tooltip("Playback speed for SwatBug (matches the original Animator state's m_Speed = 1.35).")]
		public float swatBugPlaySpeed = 1.35f;

		[Tooltip("Per-target-clip crossfade durations. Short into Walk (snappy stride start, no sliding), longer into Sit/Play (smooth settle). Anything not listed uses defaultCrossfadeDuration.")]
		public ClipFadeOverride[] clipFadeOverrides = new ClipFadeOverride[20]
		{
			new ClipFadeOverride
			{
				clipName = "HumanWalk",
				fadeIn = 0.05f
			},
			new ClipFadeOverride
			{
				clipName = "HumanWalk_HoldBox",
				fadeIn = 0.05f
			},
			new ClipFadeOverride
			{
				clipName = "HumanWalk_ShakeHead",
				fadeIn = 0.05f
			},
			new ClipFadeOverride
			{
				clipName = "HumanWalk_SwatBug",
				fadeIn = 0.05f
			},
			new ClipFadeOverride
			{
				clipName = "SitIdle_SwatBug",
				fadeIn = 0.1f
			},
			new ClipFadeOverride
			{
				clipName = "PlayGameIdle_SwatBug",
				fadeIn = 0.1f
			},
			new ClipFadeOverride
			{
				clipName = "WinnerHoldItem_High_Held",
				fadeIn = 0.15f
			},
			new ClipFadeOverride
			{
				clipName = "WinnerHoldItem_Big_Held",
				fadeIn = 0.15f
			},
			new ClipFadeOverride
			{
				clipName = "WinnerHoldItem_Low_Held",
				fadeIn = 0.15f
			},
			new ClipFadeOverride
			{
				clipName = "WinnerHoldItem_High_R",
				fadeIn = 0.2f
			},
			new ClipFadeOverride
			{
				clipName = "WinnerHoldItem_Big_R",
				fadeIn = 0.2f
			},
			new ClipFadeOverride
			{
				clipName = "WinnerHoldItem_Low_R",
				fadeIn = 0.2f
			},
			new ClipFadeOverride
			{
				clipName = "WinnerHoldItem_High_R_Held",
				fadeIn = 0.15f
			},
			new ClipFadeOverride
			{
				clipName = "WinnerHoldItem_Big_R_Held",
				fadeIn = 0.15f
			},
			new ClipFadeOverride
			{
				clipName = "WinnerHoldItem_Low_R_Held",
				fadeIn = 0.15f
			},
			new ClipFadeOverride
			{
				clipName = "SitIdle",
				fadeIn = 0.4f
			},
			new ClipFadeOverride
			{
				clipName = "PlayGameIdle",
				fadeIn = 0.4f
			},
			new ClipFadeOverride
			{
				clipName = "HoldBoxIdle",
				fadeIn = 0.2f
			},
			new ClipFadeOverride
			{
				clipName = "IdleHolding",
				fadeIn = 0.2f
			},
			new ClipFadeOverride
			{
				clipName = "HandOverLoop",
				fadeIn = 0.3f
			}
		};

		private Dictionary<string, float> m_FadeByClip;

		[Tooltip("MoveSpeed at which HumanWalk plays at 1x. Matches the original Animator's Walk state m_Speed (0.85).")]
		public float walkSpeedReference = 0.85f;

		public float walkSpeedMin = 0.5f;

		public float walkSpeedMax = 2f;

		[Tooltip("Grace period (s) treating the customer as still walking after MoveSpeed drops. Prevents a one-frame flicker to idle on waypoint dips. Keep small (~0.1s) -- longer values make the walk loop persist visibly after the character stops, which reads as 'still walking' on arrival at counters/rest/etc.")]
		public float walkingHysteresis = 0.1f;

		[Tooltip("Crossfade SitIdle/PlayGameIdle → HumanWalk. ~0.4s reads as 'standing up' (matches the original Animator transition); the default snap is too fast and reads as teleporting upright.")]
		public float sitToWalkCrossfadeDuration = 0.4f;

		[Tooltip("Crossfade out of any SwatBug variant. ~0.25s reads as recovery before walking on; the default ~0.05s snap-blends the flinch into mid-stride.")]
		public float swatBugExitCrossfadeDuration = 0.25f;

		[Tooltip("Crossfade out of HumanWalk_ShakeHead / ShakeHead. ~0.25s lets the head settle; the default ~0.05s HumanWalk fade snaps the head into place mid-shake.")]
		public float shakeHeadExitCrossfadeDuration = 0.25f;

		[Tooltip("After IsSitting goes 1->0, hold the customer in postStandUpIdleClip for this many seconds while MoveSpeed is still 0. Bridges the gap before NavMesh sets MoveSpeed > threshold; without it the customer briefly falls into defaultIdleClip (sit-on-air pose).")]
		public float postStandUpWalkGrace = 2f;

		[Tooltip("Clip used during the post-standup grace window. Stationary standing-idle pose.")]
		public string postStandUpIdleClip = "IdleHolding";

		private float m_LastWalkingTime;

		private bool m_PrevIsSitting;

		private float m_StandUpTime = -999f;

		private bool m_WinnerHoldActive;

		private float m_WinnerHoldEnterTime;

		[Tooltip("Fraction of the walk clip's length to start at when transitioning idle→walk (0..1). Frame 0 is a near-static loop point — entering there foot-slides for ~50ms. ~0.25 puts legs mid-stride from frame 1. Applies to clips named HumanWalk*.")]
		[Range(0f, 1f)]
		public float walkEntryNormalizedTime = 0.25f;

		[Tooltip("Clip to play when no other condition matches.")]
		public string defaultIdleClip = "Unreal Take";

		[Tooltip("Read-only: name of the clip currently selected. Inspector diagnostic.")]
		[SerializeField]
		private string m_CurrentClipReadOnly = "(none)";

		[Tooltip("Log every clip transition to the console (per-instance).")]
		public bool verboseLogging;

		private static readonly int Hash_MoveSpeed = Animator.StringToHash("MoveSpeed");

		private static readonly int Hash_HoldingBag = Animator.StringToHash("HoldingBag");

		private static readonly int Hash_HandingOverCash = Animator.StringToHash("HandingOverCash");

		private static readonly int Hash_IsSitting = Animator.StringToHash("IsSitting");

		private static readonly int Hash_IsPlaying = Animator.StringToHash("IsPlaying");

		private static readonly int Hash_IsHoldingBox = Animator.StringToHash("IsHoldingBox");

		private static readonly int Hash_IsBeingSprayed = Animator.StringToHash("IsBeingSprayed");

		private static readonly int Hash_WinnerHoldItemL = Animator.StringToHash("WinnerHoldItemL");

		private static readonly int Hash_WinnerHoldItemR = Animator.StringToHash("WinnerHoldItemR");

		private static readonly int Hash_WinnerHoldBigItemL = Animator.StringToHash("WinnerHoldBigItemL");

		private static readonly int Hash_WinnerHoldBigItemR = Animator.StringToHash("WinnerHoldBigItemR");

		private static readonly int Hash_WinnerHoldItemLowL = Animator.StringToHash("WinnerHoldItemLowL");

		private static readonly int Hash_WinnerHoldItemLowR = Animator.StringToHash("WinnerHoldItemLowR");

		private static readonly int Hash_RandomPlayIndex = Animator.StringToHash("RandomPlayIndex");

		private string m_OneshotClip;

		private float m_OneshotEndTime;

		private string m_LastDesiredClip;

		public string CurrentClip => m_CurrentClipReadOnly;

		private void Awake()
		{
			if (renderInstance == null)
			{
				renderInstance = GetComponent<CharacterRenderInstance>();
			}
			BuildFadeTable();
		}

		private void BuildFadeTable()
		{
			ClipFadeOverride[] array = clipFadeOverrides;
			m_FadeByClip = new Dictionary<string, float>((array != null) ? array.Length : 0);
			if (clipFadeOverrides == null)
			{
				return;
			}
			for (int i = 0; i < clipFadeOverrides.Length; i++)
			{
				ClipFadeOverride clipFadeOverride = clipFadeOverrides[i];
				if (!string.IsNullOrEmpty(clipFadeOverride.clipName))
				{
					m_FadeByClip[clipFadeOverride.clipName] = Mathf.Max(0f, clipFadeOverride.fadeIn);
				}
			}
		}

		private float ResolveFadeDuration(string targetClip)
		{
			if (m_FadeByClip != null && targetClip != null && m_FadeByClip.TryGetValue(targetClip, out var value))
			{
				return value;
			}
			return defaultCrossfadeDuration;
		}

		private float ResolveEntryFrame(string clipName, float normalizedTime)
		{
			if (renderInstance == null || renderInstance.animSet == null)
			{
				return 0f;
			}
			BakedClip[] clips = renderInstance.animSet.clips;
			for (int i = 0; i < clips.Length; i++)
			{
				if (clips[i].name == clipName)
				{
					return Mathf.Clamp01(normalizedTime) * (float)Mathf.Max(0, clips[i].totalFrame - 1);
				}
			}
			return 0f;
		}

		private bool GetBool(int hash)
		{
			if (paramSource != null)
			{
				return paramSource.GetBool(hash);
			}
			return false;
		}

		private float GetFloat(int hash)
		{
			if (!(paramSource != null))
			{
				return 0f;
			}
			return paramSource.GetFloat(hash);
		}

		private int GetInteger(int hash)
		{
			if (!(paramSource != null))
			{
				return 0;
			}
			return paramSource.GetInteger(hash);
		}

		private bool ConsumeTrigger(string name)
		{
			if (paramSource == null)
			{
				return false;
			}
			if (!paramSource.GetBool(name))
			{
				return false;
			}
			paramSource.ResetTrigger(name);
			return true;
		}

		private void LateUpdate()
		{
			if (renderInstance == null)
			{
				return;
			}
			UpdateOneshot();
			string text = SelectClip();
			if (text == null || text == m_LastDesiredClip)
			{
				return;
			}
			float duration = ((m_OneshotClip == text) ? oneshotCrossfadeDuration : ResolveFadeDuration(text));
			bool flag = m_LastDesiredClip == "SitIdle" || m_LastDesiredClip == "PlayGameIdle";
			bool flag2 = text?.StartsWith("HumanWalk", StringComparison.Ordinal) ?? false;
			if (flag & flag2)
			{
				duration = sitToWalkCrossfadeDuration;
			}
			bool num = m_LastDesiredClip != null && m_LastDesiredClip.EndsWith("SwatBug", StringComparison.Ordinal);
			bool flag3 = text?.EndsWith("SwatBug", StringComparison.Ordinal) ?? false;
			if (num && !flag3)
			{
				duration = swatBugExitCrossfadeDuration;
			}
			bool num2 = m_LastDesiredClip != null && m_LastDesiredClip.EndsWith("ShakeHead", StringComparison.Ordinal);
			bool flag4 = text?.EndsWith("ShakeHead", StringComparison.Ordinal) ?? false;
			if (num2 && !flag4)
			{
				duration = shakeHeadExitCrossfadeDuration;
			}
			float entryFrame = 0f;
			if (((walkEntryNormalizedTime > 0f) & flag2) && !flag)
			{
				entryFrame = ResolveEntryFrame(text, walkEntryNormalizedTime);
			}
			if (renderInstance.CrossFadeClip(text, duration, entryFrame))
			{
				if (verboseLogging)
				{
					Debug.Log("[CharacterAnimDriver:" + base.name + "] " + (m_LastDesiredClip ?? "(none)") + " -> " + text, this);
				}
				m_LastDesiredClip = text;
				m_CurrentClipReadOnly = text;
			}
			if (text != null && text.StartsWith("HumanWalk", StringComparison.Ordinal))
			{
				renderInstance.playSpeed = walkSpeedReference;
				return;
			}
			switch (text)
			{
			case "GrabItem":
			case "GrabItemHigh":
				renderInstance.playSpeed = grabItemPlaySpeed;
				break;
			case "SwatBug":
			case "SitIdle_SwatBug":
			case "PlayGameIdle_SwatBug":
				renderInstance.playSpeed = swatBugPlaySpeed;
				break;
			default:
				renderInstance.playSpeed = 1f;
				break;
			}
		}

		private void UpdateOneshot()
		{
			if (m_OneshotClip != null && Time.time >= m_OneshotEndTime)
			{
				m_OneshotClip = null;
			}
			if (m_OneshotClip != null)
			{
				return;
			}
			float num = Mathf.Max(0.01f, grabItemPlaySpeed);
			if (ConsumeTrigger("GrabItemHigh"))
			{
				StartOneshot("GrabItemHigh", ClipDuration("GrabItemHigh", 1.5f) / num);
			}
			else if (ConsumeTrigger("GrabItem"))
			{
				StartOneshot("GrabItem", ClipDuration("GrabItem", 1.5f) / num);
			}
			else if (ConsumeTrigger("ScanItem"))
			{
				StartOneshot("GrabItem", ClipDuration("GrabItem", 1.5f) / num);
			}
			else if (ConsumeTrigger("ShakeHead"))
			{
				StartOneshot("ShakeHead", ClipDuration("ShakeHead", 1.8f));
			}
			else if (ConsumeTrigger("PlayGameEmote"))
			{
				string text = GetInteger(Hash_RandomPlayIndex) switch
				{
					1 => "PlayingGameEmote_Cheer", 
					2 => "PlayingGameEmote_Disbelief", 
					3 => "PlayingGameEmote_ThrowDice", 
					4 => "PlayingGameEmote_Victory", 
					_ => null, 
				};
				if (text != null)
				{
					StartOneshot(text, ClipDuration(text, 4f));
				}
			}
		}

		private void StartOneshot(string clipName, float duration)
		{
			m_OneshotClip = clipName;
			m_OneshotEndTime = Time.time + duration;
			if (m_LastDesiredClip == clipName)
			{
				m_LastDesiredClip = null;
			}
		}

		private float ClipDuration(string clipName, float fallback)
		{
			if (renderInstance == null || renderInstance.animSet == null)
			{
				return fallback;
			}
			BakedClip[] clips = renderInstance.animSet.clips;
			for (int i = 0; i < clips.Length; i++)
			{
				if (clips[i].name == clipName)
				{
					int num = ((clips[i].fps > 0) ? clips[i].fps : 30);
					return (float)(clips[i].totalFrame - 1) / (float)num;
				}
			}
			return fallback;
		}

		private string SelectClip()
		{
			bool flag = GetBool(Hash_IsSitting);
			if (flag && !m_PrevIsSitting)
			{
				m_LastWalkingTime = -999f;
			}
			else if (!flag && m_PrevIsSitting)
			{
				m_LastWalkingTime = Time.time;
				m_StandUpTime = Time.time;
				m_OneshotClip = null;
				m_OneshotEndTime = 0f;
			}
			m_PrevIsSitting = flag;
			if (flag)
			{
				if (GetBool(Hash_IsBeingSprayed))
				{
					if (GetBool(Hash_IsPlaying) && renderInstance.HasClip("PlayGameIdle_SwatBug"))
					{
						return "PlayGameIdle_SwatBug";
					}
					if (renderInstance.HasClip("SitIdle_SwatBug"))
					{
						return "SitIdle_SwatBug";
					}
				}
				if (m_OneshotClip != null && m_OneshotClip.StartsWith("PlayingGameEmote_", StringComparison.Ordinal) && renderInstance.HasClip(m_OneshotClip))
				{
					return m_OneshotClip;
				}
				if (GetBool(Hash_IsPlaying))
				{
					return "PlayGameIdle";
				}
				return "SitIdle";
			}
			float num = GetFloat(Hash_MoveSpeed);
			if (num > 0.1f)
			{
				m_LastWalkingTime = Time.time;
			}
			bool flag2 = num > 0.1f;
			if (postStandUpWalkGrace > 0f && Time.time - m_StandUpTime < postStandUpWalkGrace && !flag2)
			{
				if (!string.IsNullOrEmpty(postStandUpIdleClip))
				{
					return postStandUpIdleClip;
				}
				return defaultIdleClip;
			}
			bool num2 = flag2 || (walkingHysteresis > 0f && Time.time - m_LastWalkingTime < walkingHysteresis);
			bool flag3 = false;
			if (num2 && !flag2 && m_OneshotClip != null)
			{
				string clipName = "HumanWalk_" + m_OneshotClip;
				if (!renderInstance.HasClip(clipName))
				{
					flag3 = true;
				}
			}
			if (num2 && !flag3)
			{
				if (m_OneshotClip != null)
				{
					string text = "HumanWalk_" + m_OneshotClip;
					if (renderInstance.HasClip(text))
					{
						return text;
					}
				}
				if (GetBool(Hash_IsBeingSprayed) && renderInstance.HasClip("HumanWalk_SwatBug"))
				{
					return "HumanWalk_SwatBug";
				}
				if (GetBool(Hash_IsHoldingBox) && renderInstance.HasClip("HumanWalk_HoldBox"))
				{
					return "HumanWalk_HoldBox";
				}
				return "HumanWalk";
			}
			if (m_OneshotClip != null)
			{
				return m_OneshotClip;
			}
			if (GetBool(Hash_IsBeingSprayed))
			{
				return "SwatBug";
			}
			string text2 = null;
			bool flag4 = false;
			if (GetBool(Hash_WinnerHoldItemL))
			{
				text2 = "WinnerHoldItem_High";
				flag4 = false;
			}
			else if (GetBool(Hash_WinnerHoldItemR))
			{
				text2 = "WinnerHoldItem_High";
				flag4 = true;
			}
			else if (GetBool(Hash_WinnerHoldBigItemL))
			{
				text2 = "WinnerHoldItem_Big";
				flag4 = false;
			}
			else if (GetBool(Hash_WinnerHoldBigItemR))
			{
				text2 = "WinnerHoldItem_Big";
				flag4 = true;
			}
			else if (GetBool(Hash_WinnerHoldItemLowL))
			{
				text2 = "WinnerHoldItem_Low";
				flag4 = false;
			}
			else if (GetBool(Hash_WinnerHoldItemLowR))
			{
				text2 = "WinnerHoldItem_Low";
				flag4 = true;
			}
			if (text2 != null)
			{
				if (!m_WinnerHoldActive)
				{
					m_WinnerHoldEnterTime = Time.time;
					m_WinnerHoldActive = true;
				}
				string text3 = (flag4 ? (text2 + "_R") : text2);
				if (flag4 && !renderInstance.HasClip(text3))
				{
					text3 = text2;
				}
				float num3 = ClipDuration(text3, 1.27f);
				if (Time.time - m_WinnerHoldEnterTime > num3)
				{
					string text4 = (flag4 ? (text2 + "_R_Held") : (text2 + "_Held"));
					if (renderInstance.HasClip(text4))
					{
						return text4;
					}
					if (flag4 && renderInstance.HasClip(text2 + "_Held"))
					{
						return text2 + "_Held";
					}
				}
				return text3;
			}
			if (m_WinnerHoldActive)
			{
				m_WinnerHoldActive = false;
			}
			if (GetBool(Hash_HandingOverCash))
			{
				return "HandOverLoop";
			}
			if (GetBool(Hash_IsHoldingBox))
			{
				return "HoldBoxIdle";
			}
			if (GetBool(Hash_HoldingBag))
			{
				return "IdleHolding";
			}
			return defaultIdleClip;
		}
	}
}
