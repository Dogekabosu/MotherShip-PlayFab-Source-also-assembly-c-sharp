using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000119 RID: 281
public class ListAccountAssociationsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000D3A RID: 3386 RVA: 0x00029A68 File Offset: 0x00027C68
	internal ListAccountAssociationsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListAccountAssociationsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000D3B RID: 3387 RVA: 0x00029A84 File Offset: 0x00027C84
	internal static HandleRef getCPtr(ListAccountAssociationsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000D3C RID: 3388 RVA: 0x00029A9B File Offset: 0x00027C9B
	internal static HandleRef swigRelease(ListAccountAssociationsCompleteDelegateWrapper obj)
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

	// Token: 0x06000D3D RID: 3389 RVA: 0x00029AD4 File Offset: 0x00027CD4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListAccountAssociationsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000D3E RID: 3390 RVA: 0x00029B54 File Offset: 0x00027D54
	public ListAccountAssociationsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ListAccountAssociationsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000D3F RID: 3391 RVA: 0x00029B75 File Offset: 0x00027D75
	private void SwigDirectorConnect()
	{
		ListAccountAssociationsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListAccountAssociationsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListAccountAssociationsCompleteDelegateWrapper.SwigDelegateListAccountAssociationsCompleteDelegateWrapper_0(ListAccountAssociationsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListAccountAssociationsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000D40 RID: 3392 RVA: 0x00029BB4 File Offset: 0x00027DB4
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListAccountAssociationsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000D41 RID: 3393 RVA: 0x00029C81 File Offset: 0x00027E81
	[MonoPInvokeCallback(typeof(ListAccountAssociationsCompleteDelegateWrapper.SwigDelegateListAccountAssociationsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListAccountAssociationsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000297 RID: 663
	private HandleRef swigCPtr;

	// Token: 0x04000298 RID: 664
	protected static ListAccountAssociationsCompleteDelegateWrapper selfInstance;

	// Token: 0x04000299 RID: 665
	private ListAccountAssociationsCompleteDelegateWrapper.SwigDelegateListAccountAssociationsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400029A RID: 666
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000361 RID: 865
	// (Invoke) Token: 0x06004690 RID: 18064
	public delegate void SwigDelegateListAccountAssociationsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
