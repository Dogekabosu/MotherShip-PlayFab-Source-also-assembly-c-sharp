using System;
using System.Runtime.InteropServices;

// Token: 0x0200029F RID: 671
public class UpdateProgressionTreeNodeRequest : MothershipRequest
{
	// Token: 0x06004104 RID: 16644 RVA: 0x0006A398 File Offset: 0x00068598
	internal UpdateProgressionTreeNodeRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateProgressionTreeNodeRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004105 RID: 16645 RVA: 0x0006A3B4 File Offset: 0x000685B4
	internal static HandleRef getCPtr(UpdateProgressionTreeNodeRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004106 RID: 16646 RVA: 0x0006A3CB File Offset: 0x000685CB
	internal static HandleRef swigRelease(UpdateProgressionTreeNodeRequest obj)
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

	// Token: 0x06004107 RID: 16647 RVA: 0x0006A404 File Offset: 0x00068604
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateProgressionTreeNodeRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004108 RID: 16648 RVA: 0x0006A484 File Offset: 0x00068684
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UpdateProgressionTreeNodeRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005F7 RID: 1527
	// (get) Token: 0x0600410A RID: 16650 RVA: 0x0006A4BF File Offset: 0x000686BF
	// (set) Token: 0x06004109 RID: 16649 RVA: 0x0006A4A4 File Offset: 0x000686A4
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateProgressionTreeNodeRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTreeNodeRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005F8 RID: 1528
	// (get) Token: 0x0600410C RID: 16652 RVA: 0x0006A4F4 File Offset: 0x000686F4
	// (set) Token: 0x0600410B RID: 16651 RVA: 0x0006A4D9 File Offset: 0x000686D9
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateProgressionTreeNodeRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTreeNodeRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005F9 RID: 1529
	// (get) Token: 0x0600410E RID: 16654 RVA: 0x0006A529 File Offset: 0x00068729
	// (set) Token: 0x0600410D RID: 16653 RVA: 0x0006A50E File Offset: 0x0006870E
	public string treeId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateProgressionTreeNodeRequest_treeId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTreeNodeRequest_treeId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005FA RID: 1530
	// (get) Token: 0x06004110 RID: 16656 RVA: 0x0006A564 File Offset: 0x00068764
	// (set) Token: 0x0600410F RID: 16655 RVA: 0x0006A543 File Offset: 0x00068743
	public TreeNodeDefinition nodeDefinition
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdateProgressionTreeNodeRequest_nodeDefinition_get(this.swigCPtr);
			TreeNodeDefinition result = (intPtr == IntPtr.Zero) ? null : new TreeNodeDefinition(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTreeNodeRequest_nodeDefinition_set(this.swigCPtr, TreeNodeDefinition.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06004111 RID: 16657 RVA: 0x0006A5A1 File Offset: 0x000687A1
	public UpdateProgressionTreeNodeRequest() : this(MothershipApiPINVOKE.new_UpdateProgressionTreeNodeRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005D0 RID: 1488
	private HandleRef swigCPtr;
}
