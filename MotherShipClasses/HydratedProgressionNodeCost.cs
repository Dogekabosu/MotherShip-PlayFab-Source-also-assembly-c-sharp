using System;
using System.Runtime.InteropServices;

// Token: 0x02000106 RID: 262
public class HydratedProgressionNodeCost : IDisposable
{
	// Token: 0x06000BDF RID: 3039 RVA: 0x00026307 File Offset: 0x00024507
	internal HydratedProgressionNodeCost(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000BE0 RID: 3040 RVA: 0x00026323 File Offset: 0x00024523
	internal static HandleRef getCPtr(HydratedProgressionNodeCost obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000BE1 RID: 3041 RVA: 0x0002633A File Offset: 0x0002453A
	internal static HandleRef swigRelease(HydratedProgressionNodeCost obj)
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

	// Token: 0x06000BE2 RID: 3042 RVA: 0x00026374 File Offset: 0x00024574
	~HydratedProgressionNodeCost()
	{
		this.Dispose(false);
	}

	// Token: 0x06000BE3 RID: 3043 RVA: 0x000263A4 File Offset: 0x000245A4
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000BE4 RID: 3044 RVA: 0x000263B4 File Offset: 0x000245B4
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_HydratedProgressionNodeCost(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x170001A1 RID: 417
	// (get) Token: 0x06000BE6 RID: 3046 RVA: 0x0002644C File Offset: 0x0002464C
	// (set) Token: 0x06000BE5 RID: 3045 RVA: 0x0002642C File Offset: 0x0002462C
	public HydratedInventoryChangeMap items
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.HydratedProgressionNodeCost_items_get(this.swigCPtr);
			HydratedInventoryChangeMap result = (intPtr == IntPtr.Zero) ? null : new HydratedInventoryChangeMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.HydratedProgressionNodeCost_items_set(this.swigCPtr, HydratedInventoryChangeMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000BE7 RID: 3047 RVA: 0x00026489 File Offset: 0x00024689
	public bool ParseFromString(string response)
	{
		bool result = MothershipApiPINVOKE.HydratedProgressionNodeCost_ParseFromString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000BE8 RID: 3048 RVA: 0x000264A4 File Offset: 0x000246A4
	public bool ToJson(SWIGTYPE_p_rapidjson__Value nodeCost, SWIGTYPE_p_rapidjson__Document body)
	{
		bool result = MothershipApiPINVOKE.HydratedProgressionNodeCost_ToJson(this.swigCPtr, SWIGTYPE_p_rapidjson__Value.getCPtr(nodeCost), SWIGTYPE_p_rapidjson__Document.getCPtr(body));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000BE9 RID: 3049 RVA: 0x000264CA File Offset: 0x000246CA
	public bool isEmpty()
	{
		bool result = MothershipApiPINVOKE.HydratedProgressionNodeCost_isEmpty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000BEA RID: 3050 RVA: 0x000264E4 File Offset: 0x000246E4
	public HydratedProgressionNodeCost() : this(MothershipApiPINVOKE.new_HydratedProgressionNodeCost(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400026F RID: 623
	private HandleRef swigCPtr;

	// Token: 0x04000270 RID: 624
	protected bool swigCMemOwn;
}
