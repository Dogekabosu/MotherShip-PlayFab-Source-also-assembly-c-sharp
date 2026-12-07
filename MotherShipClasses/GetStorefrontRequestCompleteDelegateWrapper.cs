using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000EF RID: 239
public class GetStorefrontRequestCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000AC5 RID: 2757 RVA: 0x00022BAB File Offset: 0x00020DAB
	internal GetStorefrontRequestCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetStorefrontRequestCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000AC6 RID: 2758 RVA: 0x00022BC7 File Offset: 0x00020DC7
	internal static HandleRef getCPtr(GetStorefrontRequestCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000AC7 RID: 2759 RVA: 0x00022BDE File Offset: 0x00020DDE
	internal static HandleRef swigRelease(GetStorefrontRequestCompleteDelegateWrapper obj)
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

	// Token: 0x06000AC8 RID: 2760 RVA: 0x00022C18 File Offset: 0x00020E18
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetStorefrontRequestCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000AC9 RID: 2761 RVA: 0x00022C98 File Offset: 0x00020E98
	public GetStorefrontRequestCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_GetStorefrontRequestCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000ACA RID: 2762 RVA: 0x00022CB9 File Offset: 0x00020EB9
	private void SwigDirectorConnect()
	{
		GetStorefrontRequestCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetStorefrontRequestCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetStorefrontRequestCompleteDelegateWrapper.SwigDelegateGetStorefrontRequestCompleteDelegateWrapper_0(GetStorefrontRequestCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetStorefrontRequestCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000ACB RID: 2763 RVA: 0x00022CF8 File Offset: 0x00020EF8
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetStorefrontRequestCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000ACC RID: 2764 RVA: 0x00022DC5 File Offset: 0x00020FC5
	[MonoPInvokeCallback(typeof(GetStorefrontRequestCompleteDelegateWrapper.SwigDelegateGetStorefrontRequestCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetStorefrontRequestCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000238 RID: 568
	private HandleRef swigCPtr;

	// Token: 0x04000239 RID: 569
	protected static GetStorefrontRequestCompleteDelegateWrapper selfInstance;

	// Token: 0x0400023A RID: 570
	private GetStorefrontRequestCompleteDelegateWrapper.SwigDelegateGetStorefrontRequestCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400023B RID: 571
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000350 RID: 848
	// (Invoke) Token: 0x06004642 RID: 17986
	public delegate void SwigDelegateGetStorefrontRequestCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
