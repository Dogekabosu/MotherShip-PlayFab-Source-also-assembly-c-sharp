using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200022D RID: 557
public class SetPrimaryAccountLinkCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003A83 RID: 14979 RVA: 0x00058E50 File Offset: 0x00057050
	internal SetPrimaryAccountLinkCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.SetPrimaryAccountLinkCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003A84 RID: 14980 RVA: 0x00058E6C File Offset: 0x0005706C
	internal static HandleRef getCPtr(SetPrimaryAccountLinkCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003A85 RID: 14981 RVA: 0x00058E83 File Offset: 0x00057083
	internal static HandleRef swigRelease(SetPrimaryAccountLinkCompleteDelegateWrapper obj)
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

	// Token: 0x06003A86 RID: 14982 RVA: 0x00058EBC File Offset: 0x000570BC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SetPrimaryAccountLinkCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003A87 RID: 14983 RVA: 0x00058F3C File Offset: 0x0005713C
	public SetPrimaryAccountLinkCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_SetPrimaryAccountLinkCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003A88 RID: 14984 RVA: 0x00058F5D File Offset: 0x0005715D
	private void SwigDirectorConnect()
	{
		SetPrimaryAccountLinkCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", SetPrimaryAccountLinkCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new SetPrimaryAccountLinkCompleteDelegateWrapper.SwigDelegateSetPrimaryAccountLinkCompleteDelegateWrapper_0(SetPrimaryAccountLinkCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.SetPrimaryAccountLinkCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003A89 RID: 14985 RVA: 0x00058F9C File Offset: 0x0005719C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(SetPrimaryAccountLinkCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003A8A RID: 14986 RVA: 0x00059069 File Offset: 0x00057269
	[MonoPInvokeCallback(typeof(SetPrimaryAccountLinkCompleteDelegateWrapper.SwigDelegateSetPrimaryAccountLinkCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		SetPrimaryAccountLinkCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040004FC RID: 1276
	private HandleRef swigCPtr;

	// Token: 0x040004FD RID: 1277
	protected static SetPrimaryAccountLinkCompleteDelegateWrapper selfInstance;

	// Token: 0x040004FE RID: 1278
	private SetPrimaryAccountLinkCompleteDelegateWrapper.SwigDelegateSetPrimaryAccountLinkCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040004FF RID: 1279
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003BF RID: 959
	// (Invoke) Token: 0x0600485D RID: 18525
	public delegate void SwigDelegateSetPrimaryAccountLinkCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
