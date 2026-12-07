using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000120 RID: 288
public class ListBansCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000D81 RID: 3457 RVA: 0x0002A91A File Offset: 0x00028B1A
	internal ListBansCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListBansCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000D82 RID: 3458 RVA: 0x0002A936 File Offset: 0x00028B36
	internal static HandleRef getCPtr(ListBansCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000D83 RID: 3459 RVA: 0x0002A94D File Offset: 0x00028B4D
	internal static HandleRef swigRelease(ListBansCompleteDelegateWrapper obj)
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

	// Token: 0x06000D84 RID: 3460 RVA: 0x0002A984 File Offset: 0x00028B84
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListBansCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000D85 RID: 3461 RVA: 0x0002AA04 File Offset: 0x00028C04
	public ListBansCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ListBansCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000D86 RID: 3462 RVA: 0x0002AA25 File Offset: 0x00028C25
	private void SwigDirectorConnect()
	{
		ListBansCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListBansCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListBansCompleteDelegateWrapper.SwigDelegateListBansCompleteDelegateWrapper_0(ListBansCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListBansCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000D87 RID: 3463 RVA: 0x0002AA64 File Offset: 0x00028C64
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListBansCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000D88 RID: 3464 RVA: 0x0002AB31 File Offset: 0x00028D31
	[MonoPInvokeCallback(typeof(ListBansCompleteDelegateWrapper.SwigDelegateListBansCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListBansCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040002A7 RID: 679
	private HandleRef swigCPtr;

	// Token: 0x040002A8 RID: 680
	protected static ListBansCompleteDelegateWrapper selfInstance;

	// Token: 0x040002A9 RID: 681
	private ListBansCompleteDelegateWrapper.SwigDelegateListBansCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040002AA RID: 682
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000364 RID: 868
	// (Invoke) Token: 0x0600469C RID: 18076
	public delegate void SwigDelegateListBansCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
