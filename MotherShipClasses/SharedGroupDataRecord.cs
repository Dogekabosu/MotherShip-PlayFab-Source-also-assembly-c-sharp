using System;
using System.Runtime.InteropServices;

// Token: 0x02000239 RID: 569
public class SharedGroupDataRecord : IDisposable
{
	// Token: 0x06003B25 RID: 15141 RVA: 0x0005AAA4 File Offset: 0x00058CA4
	internal SharedGroupDataRecord(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003B26 RID: 15142 RVA: 0x0005AAC0 File Offset: 0x00058CC0
	internal static HandleRef getCPtr(SharedGroupDataRecord obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003B27 RID: 15143 RVA: 0x0005AAD7 File Offset: 0x00058CD7
	internal static HandleRef swigRelease(SharedGroupDataRecord obj)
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

	// Token: 0x06003B28 RID: 15144 RVA: 0x0005AB10 File Offset: 0x00058D10
	~SharedGroupDataRecord()
	{
		this.Dispose(false);
	}

	// Token: 0x06003B29 RID: 15145 RVA: 0x0005AB40 File Offset: 0x00058D40
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003B2A RID: 15146 RVA: 0x0005AB50 File Offset: 0x00058D50
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SharedGroupDataRecord(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003B2B RID: 15147 RVA: 0x0005ABC8 File Offset: 0x00058DC8
	public SharedGroupDataRecord() : this(MothershipApiPINVOKE.new_SharedGroupDataRecord(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x17000515 RID: 1301
	// (get) Token: 0x06003B2D RID: 15149 RVA: 0x0005ABFE File Offset: 0x00058DFE
	// (set) Token: 0x06003B2C RID: 15148 RVA: 0x0005ABE3 File Offset: 0x00058DE3
	public string LastUpdated
	{
		get
		{
			string result = MothershipApiPINVOKE.SharedGroupDataRecord_LastUpdated_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SharedGroupDataRecord_LastUpdated_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000516 RID: 1302
	// (get) Token: 0x06003B2F RID: 15151 RVA: 0x0005AC33 File Offset: 0x00058E33
	// (set) Token: 0x06003B2E RID: 15150 RVA: 0x0005AC18 File Offset: 0x00058E18
	public string LastUpdatedBy
	{
		get
		{
			string result = MothershipApiPINVOKE.SharedGroupDataRecord_LastUpdatedBy_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SharedGroupDataRecord_LastUpdatedBy_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000517 RID: 1303
	// (get) Token: 0x06003B31 RID: 15153 RVA: 0x0005AC68 File Offset: 0x00058E68
	// (set) Token: 0x06003B30 RID: 15152 RVA: 0x0005AC4D File Offset: 0x00058E4D
	public string Permission
	{
		get
		{
			string result = MothershipApiPINVOKE.SharedGroupDataRecord_Permission_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SharedGroupDataRecord_Permission_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000518 RID: 1304
	// (get) Token: 0x06003B33 RID: 15155 RVA: 0x0005AC9D File Offset: 0x00058E9D
	// (set) Token: 0x06003B32 RID: 15154 RVA: 0x0005AC82 File Offset: 0x00058E82
	public string Value
	{
		get
		{
			string result = MothershipApiPINVOKE.SharedGroupDataRecord_Value_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SharedGroupDataRecord_Value_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x04000517 RID: 1303
	private HandleRef swigCPtr;

	// Token: 0x04000518 RID: 1304
	protected bool swigCMemOwn;
}
