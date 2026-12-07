using System;
using System.Runtime.InteropServices;

// Token: 0x020001F9 RID: 505
public class QuestAuthProviderConfig : IDisposable
{
	// Token: 0x06003860 RID: 14432 RVA: 0x00052287 File Offset: 0x00050487
	internal QuestAuthProviderConfig(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003861 RID: 14433 RVA: 0x000522A3 File Offset: 0x000504A3
	internal static HandleRef getCPtr(QuestAuthProviderConfig obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003862 RID: 14434 RVA: 0x000522BA File Offset: 0x000504BA
	internal static HandleRef swigRelease(QuestAuthProviderConfig obj)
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

	// Token: 0x06003863 RID: 14435 RVA: 0x000522F4 File Offset: 0x000504F4
	~QuestAuthProviderConfig()
	{
		this.Dispose(false);
	}

	// Token: 0x06003864 RID: 14436 RVA: 0x00052324 File Offset: 0x00050524
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003865 RID: 14437 RVA: 0x00052334 File Offset: 0x00050534
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_QuestAuthProviderConfig(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x170004A3 RID: 1187
	// (get) Token: 0x06003867 RID: 14439 RVA: 0x000523C7 File Offset: 0x000505C7
	// (set) Token: 0x06003866 RID: 14438 RVA: 0x000523AC File Offset: 0x000505AC
	public bool isSet
	{
		get
		{
			bool result = MothershipApiPINVOKE.QuestAuthProviderConfig_isSet_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.QuestAuthProviderConfig_isSet_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004A4 RID: 1188
	// (get) Token: 0x06003869 RID: 14441 RVA: 0x000523FC File Offset: 0x000505FC
	// (set) Token: 0x06003868 RID: 14440 RVA: 0x000523E1 File Offset: 0x000505E1
	public bool enabled
	{
		get
		{
			bool result = MothershipApiPINVOKE.QuestAuthProviderConfig_enabled_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.QuestAuthProviderConfig_enabled_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004A5 RID: 1189
	// (get) Token: 0x0600386B RID: 14443 RVA: 0x00052431 File Offset: 0x00050631
	// (set) Token: 0x0600386A RID: 14442 RVA: 0x00052416 File Offset: 0x00050616
	public string app_id
	{
		get
		{
			string result = MothershipApiPINVOKE.QuestAuthProviderConfig_app_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.QuestAuthProviderConfig_app_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004A6 RID: 1190
	// (get) Token: 0x0600386D RID: 14445 RVA: 0x00052466 File Offset: 0x00050666
	// (set) Token: 0x0600386C RID: 14444 RVA: 0x0005244B File Offset: 0x0005064B
	public string app_secret
	{
		get
		{
			string result = MothershipApiPINVOKE.QuestAuthProviderConfig_app_secret_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.QuestAuthProviderConfig_app_secret_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600386E RID: 14446 RVA: 0x00052480 File Offset: 0x00050680
	public QuestAuthProviderConfig() : this(MothershipApiPINVOKE.new_QuestAuthProviderConfig(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400048D RID: 1165
	private HandleRef swigCPtr;

	// Token: 0x0400048E RID: 1166
	protected bool swigCMemOwn;
}
