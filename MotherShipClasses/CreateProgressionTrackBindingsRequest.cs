using System;
using System.Runtime.InteropServices;

// Token: 0x02000054 RID: 84
public class CreateProgressionTrackBindingsRequest : MothershipRequest
{
	// Token: 0x0600046E RID: 1134 RVA: 0x0000EC08 File Offset: 0x0000CE08
	internal CreateProgressionTrackBindingsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateProgressionTrackBindingsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600046F RID: 1135 RVA: 0x0000EC24 File Offset: 0x0000CE24
	internal static HandleRef getCPtr(CreateProgressionTrackBindingsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000470 RID: 1136 RVA: 0x0000EC3B File Offset: 0x0000CE3B
	internal static HandleRef swigRelease(CreateProgressionTrackBindingsRequest obj)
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

	// Token: 0x06000471 RID: 1137 RVA: 0x0000EC74 File Offset: 0x0000CE74
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateProgressionTrackBindingsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000472 RID: 1138 RVA: 0x0000ECF4 File Offset: 0x0000CEF4
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateProgressionTrackBindingsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000AC RID: 172
	// (get) Token: 0x06000474 RID: 1140 RVA: 0x0000ED2F File Offset: 0x0000CF2F
	// (set) Token: 0x06000473 RID: 1139 RVA: 0x0000ED14 File Offset: 0x0000CF14
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateProgressionTrackBindingsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTrackBindingsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000AD RID: 173
	// (get) Token: 0x06000476 RID: 1142 RVA: 0x0000ED64 File Offset: 0x0000CF64
	// (set) Token: 0x06000475 RID: 1141 RVA: 0x0000ED49 File Offset: 0x0000CF49
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateProgressionTrackBindingsRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTrackBindingsRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000AE RID: 174
	// (get) Token: 0x06000478 RID: 1144 RVA: 0x0000ED99 File Offset: 0x0000CF99
	// (set) Token: 0x06000477 RID: 1143 RVA: 0x0000ED7E File Offset: 0x0000CF7E
	public string deploymentId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateProgressionTrackBindingsRequest_deploymentId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTrackBindingsRequest_deploymentId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000AF RID: 175
	// (get) Token: 0x0600047A RID: 1146 RVA: 0x0000EDCE File Offset: 0x0000CFCE
	// (set) Token: 0x06000479 RID: 1145 RVA: 0x0000EDB3 File Offset: 0x0000CFB3
	public string trackId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateProgressionTrackBindingsRequest_trackId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTrackBindingsRequest_trackId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000B0 RID: 176
	// (get) Token: 0x0600047C RID: 1148 RVA: 0x0000EE03 File Offset: 0x0000D003
	// (set) Token: 0x0600047B RID: 1147 RVA: 0x0000EDE8 File Offset: 0x0000CFE8
	public bool visible
	{
		get
		{
			bool result = MothershipApiPINVOKE.CreateProgressionTrackBindingsRequest_visible_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTrackBindingsRequest_visible_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600047D RID: 1149 RVA: 0x0000EE1D File Offset: 0x0000D01D
	public CreateProgressionTrackBindingsRequest() : this(MothershipApiPINVOKE.new_CreateProgressionTrackBindingsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040000DB RID: 219
	private HandleRef swigCPtr;
}
