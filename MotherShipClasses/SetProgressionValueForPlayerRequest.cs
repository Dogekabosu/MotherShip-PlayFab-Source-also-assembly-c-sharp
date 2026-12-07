using System;
using System.Runtime.InteropServices;

// Token: 0x02000230 RID: 560
public class SetProgressionValueForPlayerRequest : MothershipRequestShared
{
	// Token: 0x06003AA5 RID: 15013 RVA: 0x000594B0 File Offset: 0x000576B0
	internal SetProgressionValueForPlayerRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.SetProgressionValueForPlayerRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003AA6 RID: 15014 RVA: 0x000594CC File Offset: 0x000576CC
	internal static HandleRef getCPtr(SetProgressionValueForPlayerRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003AA7 RID: 15015 RVA: 0x000594E3 File Offset: 0x000576E3
	internal static HandleRef swigRelease(SetProgressionValueForPlayerRequest obj)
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

	// Token: 0x06003AA8 RID: 15016 RVA: 0x0005951C File Offset: 0x0005771C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SetProgressionValueForPlayerRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170004F7 RID: 1271
	// (get) Token: 0x06003AAA RID: 15018 RVA: 0x000595B7 File Offset: 0x000577B7
	// (set) Token: 0x06003AA9 RID: 15017 RVA: 0x0005959C File Offset: 0x0005779C
	public string trackId
	{
		get
		{
			string result = MothershipApiPINVOKE.SetProgressionValueForPlayerRequest_trackId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetProgressionValueForPlayerRequest_trackId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004F8 RID: 1272
	// (get) Token: 0x06003AAC RID: 15020 RVA: 0x000595EC File Offset: 0x000577EC
	// (set) Token: 0x06003AAB RID: 15019 RVA: 0x000595D1 File Offset: 0x000577D1
	public string playerId
	{
		get
		{
			string result = MothershipApiPINVOKE.SetProgressionValueForPlayerRequest_playerId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetProgressionValueForPlayerRequest_playerId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004F9 RID: 1273
	// (get) Token: 0x06003AAE RID: 15022 RVA: 0x00059621 File Offset: 0x00057821
	// (set) Token: 0x06003AAD RID: 15021 RVA: 0x00059606 File Offset: 0x00057806
	public int progress
	{
		get
		{
			int result = MothershipApiPINVOKE.SetProgressionValueForPlayerRequest_progress_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetProgressionValueForPlayerRequest_progress_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004FA RID: 1274
	// (get) Token: 0x06003AB0 RID: 15024 RVA: 0x00059656 File Offset: 0x00057856
	// (set) Token: 0x06003AAF RID: 15023 RVA: 0x0005963B File Offset: 0x0005783B
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.SetProgressionValueForPlayerRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetProgressionValueForPlayerRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004FB RID: 1275
	// (get) Token: 0x06003AB2 RID: 15026 RVA: 0x0005968B File Offset: 0x0005788B
	// (set) Token: 0x06003AB1 RID: 15025 RVA: 0x00059670 File Offset: 0x00057870
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.SetProgressionValueForPlayerRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SetProgressionValueForPlayerRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003AB3 RID: 15027 RVA: 0x000596A5 File Offset: 0x000578A5
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.SetProgressionValueForPlayerRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003AB4 RID: 15028 RVA: 0x000596C5 File Offset: 0x000578C5
	public SetProgressionValueForPlayerRequest() : this(MothershipApiPINVOKE.new_SetProgressionValueForPlayerRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000505 RID: 1285
	private HandleRef swigCPtr;
}
