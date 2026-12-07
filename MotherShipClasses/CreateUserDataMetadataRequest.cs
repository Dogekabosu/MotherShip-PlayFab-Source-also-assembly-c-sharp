using System;
using System.Runtime.InteropServices;

// Token: 0x02000078 RID: 120
public class CreateUserDataMetadataRequest : MothershipRequest
{
	// Token: 0x060005EF RID: 1519 RVA: 0x00013714 File Offset: 0x00011914
	internal CreateUserDataMetadataRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateUserDataMetadataRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060005F0 RID: 1520 RVA: 0x00013730 File Offset: 0x00011930
	internal static HandleRef getCPtr(CreateUserDataMetadataRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060005F1 RID: 1521 RVA: 0x00013747 File Offset: 0x00011947
	internal static HandleRef swigRelease(CreateUserDataMetadataRequest obj)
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

	// Token: 0x060005F2 RID: 1522 RVA: 0x00013780 File Offset: 0x00011980
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateUserDataMetadataRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060005F3 RID: 1523 RVA: 0x00013800 File Offset: 0x00011A00
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateUserDataMetadataRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000E7 RID: 231
	// (get) Token: 0x060005F5 RID: 1525 RVA: 0x0001383B File Offset: 0x00011A3B
	// (set) Token: 0x060005F4 RID: 1524 RVA: 0x00013820 File Offset: 0x00011A20
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateUserDataMetadataRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateUserDataMetadataRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000E8 RID: 232
	// (get) Token: 0x060005F7 RID: 1527 RVA: 0x00013870 File Offset: 0x00011A70
	// (set) Token: 0x060005F6 RID: 1526 RVA: 0x00013855 File Offset: 0x00011A55
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateUserDataMetadataRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateUserDataMetadataRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000E9 RID: 233
	// (get) Token: 0x060005F9 RID: 1529 RVA: 0x000138A5 File Offset: 0x00011AA5
	// (set) Token: 0x060005F8 RID: 1528 RVA: 0x0001388A File Offset: 0x00011A8A
	public string key_name
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateUserDataMetadataRequest_key_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateUserDataMetadataRequest_key_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000EA RID: 234
	// (get) Token: 0x060005FB RID: 1531 RVA: 0x000138DA File Offset: 0x00011ADA
	// (set) Token: 0x060005FA RID: 1530 RVA: 0x000138BF File Offset: 0x00011ABF
	public string key_permissions
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateUserDataMetadataRequest_key_permissions_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateUserDataMetadataRequest_key_permissions_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000EB RID: 235
	// (get) Token: 0x060005FD RID: 1533 RVA: 0x0001390F File Offset: 0x00011B0F
	// (set) Token: 0x060005FC RID: 1532 RVA: 0x000138F4 File Offset: 0x00011AF4
	public string privacy_notes
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateUserDataMetadataRequest_privacy_notes_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateUserDataMetadataRequest_privacy_notes_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060005FE RID: 1534 RVA: 0x00013929 File Offset: 0x00011B29
	public CreateUserDataMetadataRequest() : this(MothershipApiPINVOKE.new_CreateUserDataMetadataRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000129 RID: 297
	private HandleRef swigCPtr;
}
