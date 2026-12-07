using System;
using System.Runtime.InteropServices;

// Token: 0x02000056 RID: 86
public class CreateProgressionTrackRequest : MothershipRequest
{
	// Token: 0x06000487 RID: 1159 RVA: 0x0000F0BC File Offset: 0x0000D2BC
	internal CreateProgressionTrackRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateProgressionTrackRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000488 RID: 1160 RVA: 0x0000F0D8 File Offset: 0x0000D2D8
	internal static HandleRef getCPtr(CreateProgressionTrackRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000489 RID: 1161 RVA: 0x0000F0EF File Offset: 0x0000D2EF
	internal static HandleRef swigRelease(CreateProgressionTrackRequest obj)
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

	// Token: 0x0600048A RID: 1162 RVA: 0x0000F128 File Offset: 0x0000D328
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateProgressionTrackRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600048B RID: 1163 RVA: 0x0000F1A8 File Offset: 0x0000D3A8
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateProgressionTrackRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000B1 RID: 177
	// (get) Token: 0x0600048D RID: 1165 RVA: 0x0000F1E3 File Offset: 0x0000D3E3
	// (set) Token: 0x0600048C RID: 1164 RVA: 0x0000F1C8 File Offset: 0x0000D3C8
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateProgressionTrackRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTrackRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000B2 RID: 178
	// (get) Token: 0x0600048F RID: 1167 RVA: 0x0000F218 File Offset: 0x0000D418
	// (set) Token: 0x0600048E RID: 1166 RVA: 0x0000F1FD File Offset: 0x0000D3FD
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateProgressionTrackRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTrackRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000B3 RID: 179
	// (get) Token: 0x06000491 RID: 1169 RVA: 0x0000F24D File Offset: 0x0000D44D
	// (set) Token: 0x06000490 RID: 1168 RVA: 0x0000F232 File Offset: 0x0000D432
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateProgressionTrackRequest_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTrackRequest_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000B4 RID: 180
	// (get) Token: 0x06000493 RID: 1171 RVA: 0x0000F282 File Offset: 0x0000D482
	// (set) Token: 0x06000492 RID: 1170 RVA: 0x0000F267 File Offset: 0x0000D467
	public int maximum
	{
		get
		{
			int result = MothershipApiPINVOKE.CreateProgressionTrackRequest_maximum_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTrackRequest_maximum_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000494 RID: 1172 RVA: 0x0000F29C File Offset: 0x0000D49C
	public CreateProgressionTrackRequest() : this(MothershipApiPINVOKE.new_CreateProgressionTrackRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040000E0 RID: 224
	private HandleRef swigCPtr;
}
