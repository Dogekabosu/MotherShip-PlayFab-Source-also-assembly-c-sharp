using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000F0 RID: 240
public class GetTitleCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000ACE RID: 2766 RVA: 0x00022E30 File Offset: 0x00021030
	internal GetTitleCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetTitleCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000ACF RID: 2767 RVA: 0x00022E4C File Offset: 0x0002104C
	internal static HandleRef getCPtr(GetTitleCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000AD0 RID: 2768 RVA: 0x00022E63 File Offset: 0x00021063
	internal static HandleRef swigRelease(GetTitleCompleteDelegateWrapper obj)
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

	// Token: 0x06000AD1 RID: 2769 RVA: 0x00022E9C File Offset: 0x0002109C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetTitleCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000AD2 RID: 2770 RVA: 0x00022F1C File Offset: 0x0002111C
	public GetTitleCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_GetTitleCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000AD3 RID: 2771 RVA: 0x00022F3D File Offset: 0x0002113D
	private void SwigDirectorConnect()
	{
		GetTitleCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetTitleCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetTitleCompleteDelegateWrapper.SwigDelegateGetTitleCompleteDelegateWrapper_0(GetTitleCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetTitleCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000AD4 RID: 2772 RVA: 0x00022F7C File Offset: 0x0002117C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetTitleCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000AD5 RID: 2773 RVA: 0x00023049 File Offset: 0x00021249
	[MonoPInvokeCallback(typeof(GetTitleCompleteDelegateWrapper.SwigDelegateGetTitleCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetTitleCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400023C RID: 572
	private HandleRef swigCPtr;

	// Token: 0x0400023D RID: 573
	protected static GetTitleCompleteDelegateWrapper selfInstance;

	// Token: 0x0400023E RID: 574
	private GetTitleCompleteDelegateWrapper.SwigDelegateGetTitleCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400023F RID: 575
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000351 RID: 849
	// (Invoke) Token: 0x06004646 RID: 17990
	public delegate void SwigDelegateGetTitleCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
