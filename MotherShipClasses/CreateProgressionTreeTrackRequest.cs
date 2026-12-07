using System;
using System.Runtime.InteropServices;

// Token: 0x0200005E RID: 94
public class CreateProgressionTreeTrackRequest : MothershipRequest
{
	// Token: 0x060004E3 RID: 1251 RVA: 0x000102E0 File Offset: 0x0000E4E0
	internal CreateProgressionTreeTrackRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateProgressionTreeTrackRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060004E4 RID: 1252 RVA: 0x000102FC File Offset: 0x0000E4FC
	internal static HandleRef getCPtr(CreateProgressionTreeTrackRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060004E5 RID: 1253 RVA: 0x00010313 File Offset: 0x0000E513
	internal static HandleRef swigRelease(CreateProgressionTreeTrackRequest obj)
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

	// Token: 0x060004E6 RID: 1254 RVA: 0x0001034C File Offset: 0x0000E54C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateProgressionTreeTrackRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060004E7 RID: 1255 RVA: 0x000103CC File Offset: 0x0000E5CC
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateProgressionTreeTrackRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000C1 RID: 193
	// (get) Token: 0x060004E9 RID: 1257 RVA: 0x00010407 File Offset: 0x0000E607
	// (set) Token: 0x060004E8 RID: 1256 RVA: 0x000103EC File Offset: 0x0000E5EC
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateProgressionTreeTrackRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTreeTrackRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000C2 RID: 194
	// (get) Token: 0x060004EB RID: 1259 RVA: 0x0001043C File Offset: 0x0000E63C
	// (set) Token: 0x060004EA RID: 1258 RVA: 0x00010421 File Offset: 0x0000E621
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateProgressionTreeTrackRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTreeTrackRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000C3 RID: 195
	// (get) Token: 0x060004ED RID: 1261 RVA: 0x00010471 File Offset: 0x0000E671
	// (set) Token: 0x060004EC RID: 1260 RVA: 0x00010456 File Offset: 0x0000E656
	public string treeId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateProgressionTreeTrackRequest_treeId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTreeTrackRequest_treeId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000C4 RID: 196
	// (get) Token: 0x060004EF RID: 1263 RVA: 0x000104A6 File Offset: 0x0000E6A6
	// (set) Token: 0x060004EE RID: 1262 RVA: 0x0001048B File Offset: 0x0000E68B
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateProgressionTreeTrackRequest_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTreeTrackRequest_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060004F0 RID: 1264 RVA: 0x000104C0 File Offset: 0x0000E6C0
	public CreateProgressionTreeTrackRequest() : this(MothershipApiPINVOKE.new_CreateProgressionTreeTrackRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040000F4 RID: 244
	private HandleRef swigCPtr;
}
