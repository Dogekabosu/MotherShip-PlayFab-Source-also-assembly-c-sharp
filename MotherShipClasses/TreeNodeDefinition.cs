using System;
using System.Runtime.InteropServices;

// Token: 0x0200026C RID: 620
public class TreeNodeDefinition : MothershipResponse
{
	// Token: 0x06003EAA RID: 16042 RVA: 0x000631CB File Offset: 0x000613CB
	internal TreeNodeDefinition(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.TreeNodeDefinition_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003EAB RID: 16043 RVA: 0x000631E7 File Offset: 0x000613E7
	internal static HandleRef getCPtr(TreeNodeDefinition obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003EAC RID: 16044 RVA: 0x000631FE File Offset: 0x000613FE
	internal static HandleRef swigRelease(TreeNodeDefinition obj)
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

	// Token: 0x06003EAD RID: 16045 RVA: 0x00063238 File Offset: 0x00061438
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_TreeNodeDefinition(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003EAE RID: 16046 RVA: 0x000632B8 File Offset: 0x000614B8
	public static TreeNodeDefinition FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.TreeNodeDefinition_FromMothershipResponse(MothershipResponse.getCPtr(response));
		TreeNodeDefinition result = (intPtr == IntPtr.Zero) ? null : new TreeNodeDefinition(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000596 RID: 1430
	// (get) Token: 0x06003EB0 RID: 16048 RVA: 0x00063310 File Offset: 0x00061510
	// (set) Token: 0x06003EAF RID: 16047 RVA: 0x000632F5 File Offset: 0x000614F5
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.TreeNodeDefinition_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.TreeNodeDefinition_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000597 RID: 1431
	// (get) Token: 0x06003EB2 RID: 16050 RVA: 0x00063345 File Offset: 0x00061545
	// (set) Token: 0x06003EB1 RID: 16049 RVA: 0x0006332A File Offset: 0x0006152A
	public string tree_id
	{
		get
		{
			string result = MothershipApiPINVOKE.TreeNodeDefinition_tree_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.TreeNodeDefinition_tree_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000598 RID: 1432
	// (get) Token: 0x06003EB4 RID: 16052 RVA: 0x0006337A File Offset: 0x0006157A
	// (set) Token: 0x06003EB3 RID: 16051 RVA: 0x0006335F File Offset: 0x0006155F
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.TreeNodeDefinition_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.TreeNodeDefinition_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000599 RID: 1433
	// (get) Token: 0x06003EB6 RID: 16054 RVA: 0x000633B4 File Offset: 0x000615B4
	// (set) Token: 0x06003EB5 RID: 16053 RVA: 0x00063394 File Offset: 0x00061594
	public ComplexPrerequisiteNodes prerequisite_nodes
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.TreeNodeDefinition_prerequisite_nodes_get(this.swigCPtr);
			ComplexPrerequisiteNodes result = (intPtr == IntPtr.Zero) ? null : new ComplexPrerequisiteNodes(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.TreeNodeDefinition_prerequisite_nodes_set(this.swigCPtr, ComplexPrerequisiteNodes.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700059A RID: 1434
	// (get) Token: 0x06003EB8 RID: 16056 RVA: 0x00063414 File Offset: 0x00061614
	// (set) Token: 0x06003EB7 RID: 16055 RVA: 0x000633F1 File Offset: 0x000615F1
	public ListEntitlementResultsVector prerequisite_entitlements
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.TreeNodeDefinition_prerequisite_entitlements_get(this.swigCPtr);
			ListEntitlementResultsVector result = (intPtr == IntPtr.Zero) ? null : new ListEntitlementResultsVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.TreeNodeDefinition_prerequisite_entitlements_set(this.swigCPtr, ListEntitlementResultsVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700059B RID: 1435
	// (get) Token: 0x06003EBA RID: 16058 RVA: 0x00063474 File Offset: 0x00061674
	// (set) Token: 0x06003EB9 RID: 16057 RVA: 0x00063451 File Offset: 0x00061651
	public PrerequisiteLevelVector prerequisite_levels
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.TreeNodeDefinition_prerequisite_levels_get(this.swigCPtr);
			PrerequisiteLevelVector result = (intPtr == IntPtr.Zero) ? null : new PrerequisiteLevelVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.TreeNodeDefinition_prerequisite_levels_set(this.swigCPtr, PrerequisiteLevelVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700059C RID: 1436
	// (get) Token: 0x06003EBC RID: 16060 RVA: 0x000634D4 File Offset: 0x000616D4
	// (set) Token: 0x06003EBB RID: 16059 RVA: 0x000634B1 File Offset: 0x000616B1
	public HydratedProgressionNodeCost cost
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.TreeNodeDefinition_cost_get(this.swigCPtr);
			HydratedProgressionNodeCost result = (intPtr == IntPtr.Zero) ? null : new HydratedProgressionNodeCost(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.TreeNodeDefinition_cost_set(this.swigCPtr, HydratedProgressionNodeCost.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700059D RID: 1437
	// (get) Token: 0x06003EBE RID: 16062 RVA: 0x00063534 File Offset: 0x00061734
	// (set) Token: 0x06003EBD RID: 16061 RVA: 0x00063511 File Offset: 0x00061711
	public MothershipHydratedTransactionCatalogItem transaction
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.TreeNodeDefinition_transaction_get(this.swigCPtr);
			MothershipHydratedTransactionCatalogItem result = (intPtr == IntPtr.Zero) ? null : new MothershipHydratedTransactionCatalogItem(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.TreeNodeDefinition_transaction_set(this.swigCPtr, MothershipHydratedTransactionCatalogItem.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003EBF RID: 16063 RVA: 0x00063571 File Offset: 0x00061771
	public bool ParseFromString(string response)
	{
		bool result = MothershipApiPINVOKE.TreeNodeDefinition_ParseFromString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003EC0 RID: 16064 RVA: 0x0006358C File Offset: 0x0006178C
	public bool ToJson(SWIGTYPE_p_rapidjson__Value treeNode, SWIGTYPE_p_rapidjson__Document body)
	{
		bool result = MothershipApiPINVOKE.TreeNodeDefinition_ToJson(this.swigCPtr, SWIGTYPE_p_rapidjson__Value.getCPtr(treeNode), SWIGTYPE_p_rapidjson__Document.getCPtr(body));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003EC1 RID: 16065 RVA: 0x000635B2 File Offset: 0x000617B2
	public TreeNodeDefinition() : this(MothershipApiPINVOKE.new_TreeNodeDefinition(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000568 RID: 1384
	private HandleRef swigCPtr;
}
