using System.Collections;
using System.Collections.Generic;
using GA;
using UnityEngine;

public class InteractablePackagingBox : InteractableObject
{
	public Collider m_Collider;

	public Rigidbody m_Rigidbody;

	public Animation m_BoxAnim;

	public Vector3 m_BoxPhysicsDimension;

	public Color m_MoveBoxPreviewColor;

	protected Vector3 m_OriginalScale_ShelfWorldUIGrp;

	private Vector3 m_LastSyncedPos;

	private Quaternion m_LastSyncedRot;

	private float m_LastSyncedLossyX = float.NaN;

	private float m_SettleAfterSleepingFor = 3f;

	private float m_MaxAwakeTime = 1f;

	private float m_MaxAwakeSettleVelocity = 0.5f;

	private float m_PlayerWakeRadius = 1f;

	private float m_SleepStartTime = -1f;

	private float m_AwakeStartTime;

	private bool m_IsSettled;

	private bool m_IsAutoWoken;

	private static int s_AutoWokenCount = 0;

	private static readonly Collider[] s_OverlapBuffer = new Collider[16];

	private static readonly Stack<InteractablePackagingBox> s_CascadeStack = new Stack<InteractablePackagingBox>();

	protected override void Awake()
	{
		base.Awake();
		m_OriginalParent = base.transform.parent;
		m_OriginalScale = base.transform.localScale;
		m_AwakeStartTime = Time.time;
	}

	private void FixedUpdate()
	{
		if (m_IsBeingHold || m_IsMovingObject || m_Rigidbody == null)
		{
			return;
		}
		PlatformManager instance = PlatformManager.Instance;
		if (instance == null || !instance.ShouldSettlePackagingBoxes())
		{
			return;
		}
		if (m_IsSettled)
		{
			if (CanProximityWake() && IsPlayerWithinWakeRadius())
			{
				ProximityWake();
			}
		}
		else
		{
			if (m_Rigidbody.isKinematic)
			{
				return;
			}
			if (Time.time - m_AwakeStartTime >= m_MaxAwakeTime && m_Rigidbody.linearVelocity.sqrMagnitude < m_MaxAwakeSettleVelocity * m_MaxAwakeSettleVelocity)
			{
				if (!IsPlayerWithinWakeRadius())
				{
					SettleNow();
				}
			}
			else if (m_Rigidbody.IsSleeping())
			{
				if (m_SleepStartTime < 0f)
				{
					m_SleepStartTime = Time.time;
				}
				else if (Time.time - m_SleepStartTime >= m_SettleAfterSleepingFor && !IsPlayerWithinWakeRadius())
				{
					SettleNow();
				}
			}
			else
			{
				m_SleepStartTime = -1f;
			}
		}
	}

	private bool CanProximityWake()
	{
		int maxConcurrentPushablePackagingBoxes = PlatformManager.Instance.MaxConcurrentPushablePackagingBoxes;
		if (maxConcurrentPushablePackagingBoxes <= 0)
		{
			return false;
		}
		if (maxConcurrentPushablePackagingBoxes == int.MaxValue)
		{
			return true;
		}
		return s_AutoWokenCount < maxConcurrentPushablePackagingBoxes;
	}

	private void ProximityWake()
	{
		s_AutoWokenCount++;
		m_IsAutoWoken = true;
		m_Rigidbody.isKinematic = false;
		m_IsSettled = false;
		m_SleepStartTime = -1f;
		m_AwakeStartTime = Time.time;
		CascadeWakeUnsupportedAbove();
	}

	private void CascadeWakeUnsupportedAbove()
	{
		s_CascadeStack.Push(this);
		WalkCascadeStack();
	}

	public static void WakeSettledBoxesAbove(Bounds supportBounds)
	{
		WakeAboveBounds(supportBounds);
		WalkCascadeStack();
	}

	private static void WakeAboveBounds(Bounds bounds)
	{
		Vector3 center = new Vector3(bounds.center.x, bounds.max.y + 0.05f, bounds.center.z);
		Vector3 halfExtents = new Vector3(bounds.extents.x * 0.9f, 0.05f, bounds.extents.z * 0.9f);
		int num = Physics.OverlapBoxNonAlloc(center, halfExtents, s_OverlapBuffer, Quaternion.identity);
		for (int i = 0; i < num; i++)
		{
			InteractablePackagingBox componentInParent = s_OverlapBuffer[i].GetComponentInParent<InteractablePackagingBox>();
			if (!(componentInParent == null) && componentInParent.m_IsSettled)
			{
				componentInParent.m_Rigidbody.isKinematic = false;
				componentInParent.m_Rigidbody.linearVelocity = Vector3.zero;
				componentInParent.m_Rigidbody.angularVelocity = Vector3.zero;
				componentInParent.m_IsSettled = false;
				componentInParent.m_SleepStartTime = -1f;
				componentInParent.m_AwakeStartTime = Time.time;
				s_CascadeStack.Push(componentInParent);
			}
		}
	}

	private static void WalkCascadeStack()
	{
		while (s_CascadeStack.Count > 0)
		{
			InteractablePackagingBox interactablePackagingBox = s_CascadeStack.Pop();
			if (!(interactablePackagingBox.m_Collider == null))
			{
				WakeAboveBounds(interactablePackagingBox.m_Collider.bounds);
			}
		}
	}

	private void SettleNow()
	{
		m_Rigidbody.isKinematic = true;
		m_IsSettled = true;
		if (m_IsAutoWoken)
		{
			s_AutoWokenCount--;
			m_IsAutoWoken = false;
		}
	}

	private bool IsPlayerWithinWakeRadius()
	{
		InteractionPlayerController instance = CSingleton<InteractionPlayerController>.Instance;
		if (instance == null || instance.m_PlayerRigidbody == null)
		{
			return false;
		}
		return (instance.m_PlayerRigidbody.position - base.transform.position).sqrMagnitude <= m_PlayerWakeRadius * m_PlayerWakeRadius;
	}

	private void Unsettle()
	{
		m_IsSettled = false;
		m_SleepStartTime = -1f;
		m_AwakeStartTime = Time.time;
		if (m_IsAutoWoken)
		{
			s_AutoWokenCount--;
			m_IsAutoWoken = false;
		}
	}

	private void OnDestroy()
	{
		if (m_IsAutoWoken)
		{
			s_AutoWokenCount--;
			m_IsAutoWoken = false;
		}
	}

	public override void OnMouseButtonUp()
	{
		StartHoldBox(isPlayer: true, CSingleton<InteractionPlayerController>.Instance.m_HoldItemPos);
	}

	protected override void Update()
	{
		base.Update();
		if (m_IsMovingObject)
		{
			base.transform.position = Vector3.Lerp(base.transform.position, m_TargetMoveObjectPosition, Time.deltaTime * 7.5f);
			if ((bool)m_MoveStateValidArea)
			{
				m_IsMovingObjectValidState = true;
			}
		}
	}

	protected override void LateUpdate()
	{
		base.LateUpdate();
		if ((bool)m_Shelf_WorldUIGrp && (!m_IsSettled || m_IsBeingHold || m_IsMovingObject))
		{
			Vector3 position = base.transform.position;
			Quaternion rotation = base.transform.rotation;
			float x = base.transform.lossyScale.x;
			if (!(position == m_LastSyncedPos) || !(rotation == m_LastSyncedRot) || x != m_LastSyncedLossyX)
			{
				m_Shelf_WorldUIGrp.SetPositionAndRotation(position, rotation);
				m_Shelf_WorldUIGrp.localScale = m_OriginalScale_ShelfWorldUIGrp * x;
				m_LastSyncedPos = position;
				m_LastSyncedRot = rotation;
				m_LastSyncedLossyX = x;
			}
		}
	}

	public override void StartMoveObject()
	{
		CSingleton<InteractionPlayerController>.Instance.OnEnterMoveBoxMode(m_BoxPhysicsDimension);
		OnRaycastEnded();
		m_IsMovingObject = true;
		m_IsMovingObjectValidState = false;
		m_OriginalLayer = base.gameObject.layer;
		base.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
		if (m_Collider != null && m_Collider.enabled)
		{
			WakeSettledBoxesAbove(m_Collider.bounds);
		}
		m_BoxCollider.enabled = false;
		m_Rigidbody.isKinematic = true;
		OnStartMoveObject();
		SoundManager.PlayAudio("SFX_WhipSoft", 0.6f);
		Quaternion rotation = CSingleton<InteractionPlayerController>.Instance.m_CameraController.transform.rotation;
		Vector3 eulerAngles = rotation.eulerAngles;
		eulerAngles.x = 0f;
		rotation.eulerAngles = eulerAngles;
		base.transform.rotation = rotation;
	}

	protected override void OnPlacedMovedObject()
	{
		CSingleton<InteractionPlayerController>.Instance.OnExitMoveObjectMode();
		m_IsMovingObject = false;
		base.gameObject.layer = m_OriginalLayer;
		m_BoxCollider.enabled = true;
		m_Rigidbody.isKinematic = false;
		Unsettle();
	}

	protected override void PlayPlaceMoveObjectSFX()
	{
		SoundManager.PlayAudio("SFX_Throw", 0.3f);
	}

	public virtual void StartHoldBox(bool isPlayer, Transform holdItemPos)
	{
		if (!m_IsBeingHold)
		{
			if (isPlayer)
			{
				CSingleton<InteractionPlayerController>.Instance.OnEnterHoldBoxMode(this);
				SoundManager.PlayAudio("SFX_WhipSoft", 0.6f);
			}
			OnRaycastEnded();
			if (m_Collider != null && m_Collider.enabled)
			{
				WakeSettledBoxesAbove(m_Collider.bounds);
			}
			SetPhysicsEnabled(isEnable: false);
			LerpToTransform(holdItemPos, holdItemPos);
			m_MoveStateValidArea.gameObject.SetActive(value: true);
			m_IsBeingHold = true;
		}
	}

	public virtual void OnPressOpenBox()
	{
	}

	public virtual void OnHoldStateLeftMousePress(bool isPlayer, ShelfCompartment targetItemCompartment)
	{
	}

	public virtual void OnHoldStateRightMousePress(bool isPlayer, ShelfCompartment targetItemCompartment)
	{
	}

	protected virtual void SpawnPriceTag()
	{
		m_Shelf_WorldUIGrp = PriceTagUISpawner.SpawnShelfWorldUIGrp(base.transform);
		m_OriginalScale_ShelfWorldUIGrp = m_Shelf_WorldUIGrp.localScale;
	}

	protected virtual void SetPriceTagVisibility(bool isVisible)
	{
	}

	protected IEnumerator DelaySetPriceTagVisibility(float delayTime, bool isVisible)
	{
		yield return new WaitForSeconds(delayTime);
		SetPriceTagVisibility(isVisible);
	}

	public virtual void ThrowBox(bool isPlayer)
	{
		if (isPlayer)
		{
			CSingleton<InteractionPlayerController>.Instance.OnExitHoldBoxMode();
			SoundManager.PlayAudio("SFX_Throw", 0.6f);
		}
		SetPhysicsEnabled(isEnable: true);
		base.transform.SetParent(m_OriginalParent.transform, true);
		base.transform.localScale = m_OriginalScale;
		m_Rigidbody.AddForce(base.transform.forward * 450f);
		m_IsBeingHold = false;
	}

	public virtual void DropBox(bool isPlayer)
	{
		if (isPlayer)
		{
			CSingleton<InteractionPlayerController>.Instance.OnExitHoldBoxMode();
		}
		SetPhysicsEnabled(isEnable: true);
		base.transform.SetParent(m_OriginalParent.transform, true);
		base.transform.localScale = m_OriginalScale;
		m_IsBeingHold = false;
	}

	public virtual bool IsBoxOpened()
	{
		return false;
	}

	public void SetPhysicsEnabled(bool isEnable)
	{
		if (isEnable)
		{
			m_Collider.enabled = true;
			m_Rigidbody.isKinematic = false;
			Unsettle();
		}
		else
		{
			m_Collider.enabled = false;
			m_Rigidbody.isKinematic = true;
			Unsettle();
		}
	}
}
