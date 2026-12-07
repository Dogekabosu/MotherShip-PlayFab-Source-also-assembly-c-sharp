using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000145 RID: 325
public class ListOfferCatalogItemsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000F76 RID: 3958 RVA: 0x0003042C File Offset: 0x0002E62C
	internal ListOfferCatalogItemsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListOfferCatalogItemsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000F77 RID: 3959 RVA: 0x00030448 File Offset: 0x0002E648
	internal static HandleRef getCPtr(ListOfferCatalogItemsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000F78 RID: 3960 RVA: 0x0003045F File Offset: 0x0002E65F
	internal static HandleRef swigRelease(ListOfferCatalogItemsCompleteDelegateWrapper obj)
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

	// Token: 0x06000F79 RID: 3961 RVA: 0x00030498 File Offset: 0x0002E698
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListOfferCatalogItemsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000F7A RID: 3962 RVA: 0x00030518 File Offset: 0x0002E718
	public ListOfferCatalogItemsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ListOfferCatalogItemsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000F7B RID: 3963 RVA: 0x00030539 File Offset: 0x0002E739
	private void SwigDirectorConnect()
	{
		ListOfferCatalogItemsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListOfferCatalogItemsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListOfferCatalogItemsCompleteDelegateWrapper.SwigDelegateListOfferCatalogItemsCompleteDelegateWrapper_0(ListOfferCatalogItemsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListOfferCatalogItemsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000F7C RID: 3964 RVA: 0x00030578 File Offset: 0x0002E778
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListOfferCatalogItemsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000F7D RID: 3965 RVA: 0x00030645 File Offset: 0x0002E845
	[MonoPInvokeCallback(typeof(ListOfferCatalogItemsCompleteDelegateWrapper.SwigDelegateListOfferCatalogItemsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListOfferCatalogItemsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040002F1 RID: 753
	private HandleRef swigCPtr;

	// Token: 0x040002F2 RID: 754
	protected static ListOfferCatalogItemsCompleteDelegateWrapper selfInstance;

	// Token: 0x040002F3 RID: 755
	private ListOfferCatalogItemsCompleteDelegateWrapper.SwigDelegateListOfferCatalogItemsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040002F4 RID: 756
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000372 RID: 882
	// (Invoke) Token: 0x060046DA RID: 18138
	public delegate void SwigDelegateListOfferCatalogItemsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
