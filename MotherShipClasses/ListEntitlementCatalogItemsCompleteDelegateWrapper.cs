using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000129 RID: 297
public class ListEntitlementCatalogItemsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000E00 RID: 3584 RVA: 0x0002BF8F File Offset: 0x0002A18F
	internal ListEntitlementCatalogItemsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListEntitlementCatalogItemsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000E01 RID: 3585 RVA: 0x0002BFAB File Offset: 0x0002A1AB
	internal static HandleRef getCPtr(ListEntitlementCatalogItemsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000E02 RID: 3586 RVA: 0x0002BFC2 File Offset: 0x0002A1C2
	internal static HandleRef swigRelease(ListEntitlementCatalogItemsCompleteDelegateWrapper obj)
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

	// Token: 0x06000E03 RID: 3587 RVA: 0x0002BFFC File Offset: 0x0002A1FC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListEntitlementCatalogItemsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000E04 RID: 3588 RVA: 0x0002C07C File Offset: 0x0002A27C
	public ListEntitlementCatalogItemsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ListEntitlementCatalogItemsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000E05 RID: 3589 RVA: 0x0002C09D File Offset: 0x0002A29D
	private void SwigDirectorConnect()
	{
		ListEntitlementCatalogItemsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListEntitlementCatalogItemsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListEntitlementCatalogItemsCompleteDelegateWrapper.SwigDelegateListEntitlementCatalogItemsCompleteDelegateWrapper_0(ListEntitlementCatalogItemsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListEntitlementCatalogItemsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000E06 RID: 3590 RVA: 0x0002C0DC File Offset: 0x0002A2DC
	private bool SwigDerivedClassHasMethod(string methodName, Type[] methodTypes)
	{
		foreach (MethodInfo methodInfo in base.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
		{
			if (!(methodInfo.DeclaringType == null) && !(methodInfo.Name != methodName))
			{
				ParameterInfo[] parameters = methodInfo.GetParameters();
				if (parameters.Length == methodTypes.Length)
				{
					bool flag = true;
					for (int j = 0; j < parameters.Length; j++)
					{
						if (parameters[j].ParameterType != methodTypes[j])
						{
							flag = false;
							break;
						}
					}
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListEntitlementCatalogItemsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000E07 RID: 3591 RVA: 0x0002C1A9 File Offset: 0x0002A3A9
	[MonoPInvokeCallback(typeof(ListEntitlementCatalogItemsCompleteDelegateWrapper.SwigDelegateListEntitlementCatalogItemsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListEntitlementCatalogItemsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040002B7 RID: 695
	private HandleRef swigCPtr;

	// Token: 0x040002B8 RID: 696
	protected static ListEntitlementCatalogItemsCompleteDelegateWrapper selfInstance;

	// Token: 0x040002B9 RID: 697
	private ListEntitlementCatalogItemsCompleteDelegateWrapper.SwigDelegateListEntitlementCatalogItemsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040002BA RID: 698
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000367 RID: 871
	// (Invoke) Token: 0x060046AA RID: 18090
	public delegate void SwigDelegateListEntitlementCatalogItemsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
