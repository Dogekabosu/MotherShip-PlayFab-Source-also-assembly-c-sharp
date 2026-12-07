using System;
using System.Runtime.InteropServices;

// Token: 0x0200009D RID: 157
public class DeleteUserDataMetadataRequest : MothershipRequest
{
	// Token: 0x0600076E RID: 1902 RVA: 0x00018468 File Offset: 0x00016668
	internal DeleteUserDataMetadataRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteUserDataMetadataRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600076F RID: 1903 RVA: 0x00018484 File Offset: 0x00016684
	internal static HandleRef getCPtr(DeleteUserDataMetadataRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000770 RID: 1904 RVA: 0x0001849B File Offset: 0x0001669B
	internal static HandleRef swigRelease(DeleteUserDataMetadataRequest obj)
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

	// Token: 0x06000771 RID: 1905 RVA: 0x000184D4 File Offset: 0x000166D4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteUserDataMetadataRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000772 RID: 1906 RVA: 0x00018554 File Offset: 0x00016754
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.DeleteUserDataMetadataRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700011B RID: 283
	// (get) Token: 0x06000774 RID: 1908 RVA: 0x0001858F File Offset: 0x0001678F
	// (set) Token: 0x06000773 RID: 1907 RVA: 0x00018574 File Offset: 0x00016774
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteUserDataMetadataRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteUserDataMetadataRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700011C RID: 284
	// (get) Token: 0x06000776 RID: 1910 RVA: 0x000185C4 File Offset: 0x000167C4
	// (set) Token: 0x06000775 RID: 1909 RVA: 0x000185A9 File Offset: 0x000167A9
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteUserDataMetadataRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteUserDataMetadataRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700011D RID: 285
	// (get) Token: 0x06000778 RID: 1912 RVA: 0x000185F9 File Offset: 0x000167F9
	// (set) Token: 0x06000777 RID: 1911 RVA: 0x000185DE File Offset: 0x000167DE
	public string key_name
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteUserDataMetadataRequest_key_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteUserDataMetadataRequest_key_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700011E RID: 286
	// (get) Token: 0x0600077A RID: 1914 RVA: 0x0001862E File Offset: 0x0001682E
	// (set) Token: 0x06000779 RID: 1913 RVA: 0x00018613 File Offset: 0x00016813
	public string metadata_id
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteUserDataMetadataRequest_metadata_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteUserDataMetadataRequest_metadata_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600077B RID: 1915 RVA: 0x00018648 File Offset: 0x00016848
	public DeleteUserDataMetadataRequest() : this(MothershipApiPINVOKE.new_DeleteUserDataMetadataRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400017F RID: 383
	private HandleRef swigCPtr;
}
