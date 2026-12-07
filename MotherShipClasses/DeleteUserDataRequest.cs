using System;
using System.Runtime.InteropServices;

// Token: 0x0200009F RID: 159
public class DeleteUserDataRequest : MothershipRequestShared
{
	// Token: 0x06000785 RID: 1925 RVA: 0x000187F9 File Offset: 0x000169F9
	internal DeleteUserDataRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteUserDataRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000786 RID: 1926 RVA: 0x00018815 File Offset: 0x00016A15
	internal static HandleRef getCPtr(DeleteUserDataRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000787 RID: 1927 RVA: 0x0001882C File Offset: 0x00016A2C
	internal static HandleRef swigRelease(DeleteUserDataRequest obj)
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

	// Token: 0x06000788 RID: 1928 RVA: 0x00018864 File Offset: 0x00016A64
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteUserDataRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000789 RID: 1929 RVA: 0x000188E4 File Offset: 0x00016AE4
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.DeleteUserDataRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000120 RID: 288
	// (get) Token: 0x0600078B RID: 1931 RVA: 0x0001891F File Offset: 0x00016B1F
	// (set) Token: 0x0600078A RID: 1930 RVA: 0x00018904 File Offset: 0x00016B04
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteUserDataRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteUserDataRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000121 RID: 289
	// (get) Token: 0x0600078D RID: 1933 RVA: 0x00018954 File Offset: 0x00016B54
	// (set) Token: 0x0600078C RID: 1932 RVA: 0x00018939 File Offset: 0x00016B39
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteUserDataRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteUserDataRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000122 RID: 290
	// (get) Token: 0x0600078F RID: 1935 RVA: 0x00018989 File Offset: 0x00016B89
	// (set) Token: 0x0600078E RID: 1934 RVA: 0x0001896E File Offset: 0x00016B6E
	public string key_name
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteUserDataRequest_key_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteUserDataRequest_key_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000123 RID: 291
	// (get) Token: 0x06000791 RID: 1937 RVA: 0x000189BE File Offset: 0x00016BBE
	// (set) Token: 0x06000790 RID: 1936 RVA: 0x000189A3 File Offset: 0x00016BA3
	public string metadata_id
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteUserDataRequest_metadata_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteUserDataRequest_metadata_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000124 RID: 292
	// (get) Token: 0x06000793 RID: 1939 RVA: 0x000189F3 File Offset: 0x00016BF3
	// (set) Token: 0x06000792 RID: 1938 RVA: 0x000189D8 File Offset: 0x00016BD8
	public string user_id
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteUserDataRequest_user_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteUserDataRequest_user_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000794 RID: 1940 RVA: 0x00018A0D File Offset: 0x00016C0D
	public DeleteUserDataRequest() : this(MothershipApiPINVOKE.new_DeleteUserDataRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000181 RID: 385
	private HandleRef swigCPtr;
}
