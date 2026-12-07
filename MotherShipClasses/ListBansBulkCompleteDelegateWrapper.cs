using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200011D RID: 285
public class ListBansBulkCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000D5F RID: 3423 RVA: 0x0002A1B8 File Offset: 0x000283B8
	internal ListBansBulkCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListBansBulkCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000D60 RID: 3424 RVA: 0x0002A1D4 File Offset: 0x000283D4
	internal static HandleRef getCPtr(ListBansBulkCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000D61 RID: 3425 RVA: 0x0002A1EB File Offset: 0x000283EB
	internal static HandleRef swigRelease(ListBansBulkCompleteDelegateWrapper obj)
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

	// Token: 0x06000D62 RID: 3426 RVA: 0x0002A224 File Offset: 0x00028424
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListBansBulkCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000D63 RID: 3427 RVA: 0x0002A2A4 File Offset: 0x000284A4
	public ListBansBulkCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ListBansBulkCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000D64 RID: 3428 RVA: 0x0002A2C5 File Offset: 0x000284C5
	private void SwigDirectorConnect()
	{
		ListBansBulkCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListBansBulkCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListBansBulkCompleteDelegateWrapper.SwigDelegateListBansBulkCompleteDelegateWrapper_0(ListBansBulkCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListBansBulkCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000D65 RID: 3429 RVA: 0x0002A304 File Offset: 0x00028504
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListBansBulkCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000D66 RID: 3430 RVA: 0x0002A3D1 File Offset: 0x000285D1
	[MonoPInvokeCallback(typeof(ListBansBulkCompleteDelegateWrapper.SwigDelegateListBansBulkCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListBansBulkCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400029E RID: 670
	private HandleRef swigCPtr;

	// Token: 0x0400029F RID: 671
	protected static ListBansBulkCompleteDelegateWrapper selfInstance;

	// Token: 0x040002A0 RID: 672
	private ListBansBulkCompleteDelegateWrapper.SwigDelegateListBansBulkCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040002A1 RID: 673
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000362 RID: 866
	// (Invoke) Token: 0x06004694 RID: 18068
	public delegate void SwigDelegateListBansBulkCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
