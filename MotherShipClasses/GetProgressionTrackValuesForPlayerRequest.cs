using System;
using System.Runtime.InteropServices;

// Token: 0x020000DC RID: 220
public class GetProgressionTrackValuesForPlayerRequest : MothershipRequestShared
{
	// Token: 0x06000A03 RID: 2563 RVA: 0x00020550 File Offset: 0x0001E750
	internal GetProgressionTrackValuesForPlayerRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000A04 RID: 2564 RVA: 0x0002056C File Offset: 0x0001E76C
	internal static HandleRef getCPtr(GetProgressionTrackValuesForPlayerRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000A05 RID: 2565 RVA: 0x00020583 File Offset: 0x0001E783
	internal static HandleRef swigRelease(GetProgressionTrackValuesForPlayerRequest obj)
	{
		if (obj == null)
		{
			return new HandleRef(null, IntPtr.Zero);
		}
		if (!obj.swigCMemOwn)
		{
			throw new ApplicationException("Cannot release ownership as memory is not owned");
		}
		HandleRef result = obj.swigCPtr;
		obj.swigCMemOwn = false;
		obj.Dispose();
		return result;
	}

	// Token: 0x06000A06 RID: 2566 RVA: 0x000205BC File Offset: 0x0001E7BC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetProgressionTrackValuesForPlayerRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700016C RID: 364
	// (get) Token: 0x06000A08 RID: 2568 RVA: 0x00020657 File Offset: 0x0001E857
	// (set) Token: 0x06000A07 RID: 2567 RVA: 0x0002063C File Offset: 0x0001E83C
	public string playerId
	{
		get
		{
			string progressionTrackValuesForPlayerRequest_playerId_get = MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerRequest_playerId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return progressionTrackValuesForPlayerRequest_playerId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerRequest_playerId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700016D RID: 365
	// (get) Token: 0x06000A0A RID: 2570 RVA: 0x0002068C File Offset: 0x0001E88C
	// (set) Token: 0x06000A09 RID: 2569 RVA: 0x00020671 File Offset: 0x0001E871
	public string titleId
	{
		get
		{
			string progressionTrackValuesForPlayerRequest_titleId_get = MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return progressionTrackValuesForPlayerRequest_titleId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700016E RID: 366
	// (get) Token: 0x06000A0C RID: 2572 RVA: 0x000206C1 File Offset: 0x0001E8C1
	// (set) Token: 0x06000A0B RID: 2571 RVA: 0x000206A6 File Offset: 0x0001E8A6
	public string envId
	{
		get
		{
			string progressionTrackValuesForPlayerRequest_envId_get = MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return progressionTrackValuesForPlayerRequest_envId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700016F RID: 367
	// (get) Token: 0x06000A0E RID: 2574 RVA: 0x000206F6 File Offset: 0x0001E8F6
	// (set) Token: 0x06000A0D RID: 2573 RVA: 0x000206DB File Offset: 0x0001E8DB
	public string deploymentId
	{
		get
		{
			string progressionTrackValuesForPlayerRequest_deploymentId_get = MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerRequest_deploymentId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return progressionTrackValuesForPlayerRequest_deploymentId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerRequest_deploymentId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000A0F RID: 2575 RVA: 0x00020710 File Offset: 0x0001E910
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000A10 RID: 2576 RVA: 0x00020730 File Offset: 0x0001E930
	public GetProgressionTrackValuesForPlayerRequest() : this(MothershipApiPINVOKE.new_GetProgressionTrackValuesForPlayerRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400020F RID: 527
	private HandleRef swigCPtr;
}
