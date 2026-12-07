using System;
using System.Runtime.InteropServices;

// Token: 0x02000006 RID: 6
public class AccountLinkLookupEntry : IDisposable
{
	// Token: 0x06000057 RID: 87 RVA: 0x00002C49 File Offset: 0x00000E49
	internal AccountLinkLookupEntry(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000058 RID: 88 RVA: 0x00002C65 File Offset: 0x00000E65
	internal static HandleRef getCPtr(AccountLinkLookupEntry obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000059 RID: 89 RVA: 0x00002C7C File Offset: 0x00000E7C
	internal static HandleRef swigRelease(AccountLinkLookupEntry obj)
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

	// Token: 0x0600005A RID: 90 RVA: 0x00002CB4 File Offset: 0x00000EB4
	~AccountLinkLookupEntry()
	{
		this.Dispose(false);
	}

	// Token: 0x0600005B RID: 91 RVA: 0x00002CE4 File Offset: 0x00000EE4
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600005C RID: 92 RVA: 0x00002CF4 File Offset: 0x00000EF4
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AccountLinkLookupEntry(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000014 RID: 20
	// (get) Token: 0x0600005E RID: 94 RVA: 0x00002D87 File Offset: 0x00000F87
	// (set) Token: 0x0600005D RID: 93 RVA: 0x00002D6C File Offset: 0x00000F6C
	public string ExternalServiceName
	{
		get
		{
			string result = MothershipApiPINVOKE.AccountLinkLookupEntry_ExternalServiceName_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AccountLinkLookupEntry_ExternalServiceName_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000015 RID: 21
	// (get) Token: 0x06000060 RID: 96 RVA: 0x00002DBC File Offset: 0x00000FBC
	// (set) Token: 0x0600005F RID: 95 RVA: 0x00002DA1 File Offset: 0x00000FA1
	public string PlayerId
	{
		get
		{
			string result = MothershipApiPINVOKE.AccountLinkLookupEntry_PlayerId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AccountLinkLookupEntry_PlayerId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000061 RID: 97 RVA: 0x00002DD6 File Offset: 0x00000FD6
	public AccountLinkLookupEntry() : this(MothershipApiPINVOKE.new_AccountLinkLookupEntry(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000012 RID: 18
	private HandleRef swigCPtr;

	// Token: 0x04000013 RID: 19
	protected bool swigCMemOwn;
}
