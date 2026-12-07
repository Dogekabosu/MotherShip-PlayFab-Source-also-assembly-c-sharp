using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000102 RID: 258
public class GetUserInventoryCompleteClientDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000B79 RID: 2937 RVA: 0x000251BC File Offset: 0x000233BC
	internal GetUserInventoryCompleteClientDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetUserInventoryCompleteClientDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000B7A RID: 2938 RVA: 0x000251D8 File Offset: 0x000233D8
	internal static HandleRef getCPtr(GetUserInventoryCompleteClientDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000B7B RID: 2939 RVA: 0x000251EF File Offset: 0x000233EF
	internal static HandleRef swigRelease(GetUserInventoryCompleteClientDelegateWrapper obj)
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

	// Token: 0x06000B7C RID: 2940 RVA: 0x00025228 File Offset: 0x00023428
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetUserInventoryCompleteClientDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000B7D RID: 2941 RVA: 0x000252A8 File Offset: 0x000234A8
	public GetUserInventoryCompleteClientDelegateWrapper() : this(MothershipApiPINVOKE.new_GetUserInventoryCompleteClientDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000B7E RID: 2942 RVA: 0x000252C9 File Offset: 0x000234C9
	private void SwigDirectorConnect()
	{
		GetUserInventoryCompleteClientDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetUserInventoryCompleteClientDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetUserInventoryCompleteClientDelegateWrapper.SwigDelegateGetUserInventoryCompleteClientDelegateWrapper_0(GetUserInventoryCompleteClientDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetUserInventoryCompleteClientDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000B7F RID: 2943 RVA: 0x00025308 File Offset: 0x00023508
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetUserInventoryCompleteClientDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000B80 RID: 2944 RVA: 0x000253D5 File Offset: 0x000235D5
	[MonoPInvokeCallback(typeof(GetUserInventoryCompleteClientDelegateWrapper.SwigDelegateGetUserInventoryCompleteClientDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetUserInventoryCompleteClientDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000263 RID: 611
	private HandleRef swigCPtr;

	// Token: 0x04000264 RID: 612
	protected static GetUserInventoryCompleteClientDelegateWrapper selfInstance;

	// Token: 0x04000265 RID: 613
	private GetUserInventoryCompleteClientDelegateWrapper.SwigDelegateGetUserInventoryCompleteClientDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000266 RID: 614
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000358 RID: 856
	// (Invoke) Token: 0x06004662 RID: 18018
	public delegate void SwigDelegateGetUserInventoryCompleteClientDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
