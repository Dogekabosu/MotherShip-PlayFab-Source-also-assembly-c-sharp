using System;
using System.Runtime.InteropServices;

// Token: 0x020001E2 RID: 482
public class PlayerLookupEntry : IDisposable
{
	// Token: 0x06003660 RID: 13920 RVA: 0x0004D483 File Offset: 0x0004B683
	internal PlayerLookupEntry(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003661 RID: 13921 RVA: 0x0004D49F File Offset: 0x0004B69F
	internal static HandleRef getCPtr(PlayerLookupEntry obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003662 RID: 13922 RVA: 0x0004D4B6 File Offset: 0x0004B6B6
	internal static HandleRef swigRelease(PlayerLookupEntry obj)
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

	// Token: 0x06003663 RID: 13923 RVA: 0x0004D4F0 File Offset: 0x0004B6F0
	~PlayerLookupEntry()
	{
		this.Dispose(false);
	}

	// Token: 0x06003664 RID: 13924 RVA: 0x0004D520 File Offset: 0x0004B720
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003665 RID: 13925 RVA: 0x0004D530 File Offset: 0x0004B730
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_PlayerLookupEntry(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x1700044F RID: 1103
	// (get) Token: 0x06003667 RID: 13927 RVA: 0x0004D5C3 File Offset: 0x0004B7C3
	// (set) Token: 0x06003666 RID: 13926 RVA: 0x0004D5A8 File Offset: 0x0004B7A8
	public string ExternalServiceName
	{
		get
		{
			string result = MothershipApiPINVOKE.PlayerLookupEntry_ExternalServiceName_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.PlayerLookupEntry_ExternalServiceName_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000450 RID: 1104
	// (get) Token: 0x06003669 RID: 13929 RVA: 0x0004D5F8 File Offset: 0x0004B7F8
	// (set) Token: 0x06003668 RID: 13928 RVA: 0x0004D5DD File Offset: 0x0004B7DD
	public string ExternalId
	{
		get
		{
			string result = MothershipApiPINVOKE.PlayerLookupEntry_ExternalId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.PlayerLookupEntry_ExternalId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000451 RID: 1105
	// (get) Token: 0x0600366B RID: 13931 RVA: 0x0004D62D File Offset: 0x0004B82D
	// (set) Token: 0x0600366A RID: 13930 RVA: 0x0004D612 File Offset: 0x0004B812
	public bool IsOrgScoped
	{
		get
		{
			bool result = MothershipApiPINVOKE.PlayerLookupEntry_IsOrgScoped_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.PlayerLookupEntry_IsOrgScoped_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600366C RID: 13932 RVA: 0x0004D647 File Offset: 0x0004B847
	public PlayerLookupEntry() : this(MothershipApiPINVOKE.new_PlayerLookupEntry(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000464 RID: 1124
	private HandleRef swigCPtr;

	// Token: 0x04000465 RID: 1125
	protected bool swigCMemOwn;
}
