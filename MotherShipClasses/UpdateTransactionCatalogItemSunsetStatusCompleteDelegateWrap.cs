using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020002B6 RID: 694
public class UpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06004209 RID: 16905 RVA: 0x0006D41C File Offset: 0x0006B61C
	internal UpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600420A RID: 16906 RVA: 0x0006D438 File Offset: 0x0006B638
	internal static HandleRef getCPtr(UpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600420B RID: 16907 RVA: 0x0006D44F File Offset: 0x0006B64F
	internal static HandleRef swigRelease(UpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper obj)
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

	// Token: 0x0600420C RID: 16908 RVA: 0x0006D488 File Offset: 0x0006B688
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600420D RID: 16909 RVA: 0x0006D508 File Offset: 0x0006B708
	public UpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600420E RID: 16910 RVA: 0x0006D529 File Offset: 0x0006B729
	private void SwigDirectorConnect()
	{
		UpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper.SwigDelegateUpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper_0(UpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600420F RID: 16911 RVA: 0x0006D568 File Offset: 0x0006B768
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06004210 RID: 16912 RVA: 0x0006D635 File Offset: 0x0006B835
	[MonoPInvokeCallback(typeof(UpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper.SwigDelegateUpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040005FC RID: 1532
	private HandleRef swigCPtr;

	// Token: 0x040005FD RID: 1533
	protected static UpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper selfInstance;

	// Token: 0x040005FE RID: 1534
	private UpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper.SwigDelegateUpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040005FF RID: 1535
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003ED RID: 1005
	// (Invoke) Token: 0x06004931 RID: 18737
	public delegate void SwigDelegateUpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
