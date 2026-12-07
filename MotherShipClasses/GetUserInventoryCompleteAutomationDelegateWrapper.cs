using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000101 RID: 257
public class GetUserInventoryCompleteAutomationDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000B70 RID: 2928 RVA: 0x00024F38 File Offset: 0x00023138
	internal GetUserInventoryCompleteAutomationDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetUserInventoryCompleteAutomationDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000B71 RID: 2929 RVA: 0x00024F54 File Offset: 0x00023154
	internal static HandleRef getCPtr(GetUserInventoryCompleteAutomationDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000B72 RID: 2930 RVA: 0x00024F6B File Offset: 0x0002316B
	internal static HandleRef swigRelease(GetUserInventoryCompleteAutomationDelegateWrapper obj)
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

	// Token: 0x06000B73 RID: 2931 RVA: 0x00024FA4 File Offset: 0x000231A4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetUserInventoryCompleteAutomationDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000B74 RID: 2932 RVA: 0x00025024 File Offset: 0x00023224
	public GetUserInventoryCompleteAutomationDelegateWrapper() : this(MothershipApiPINVOKE.new_GetUserInventoryCompleteAutomationDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000B75 RID: 2933 RVA: 0x00025045 File Offset: 0x00023245
	private void SwigDirectorConnect()
	{
		GetUserInventoryCompleteAutomationDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetUserInventoryCompleteAutomationDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetUserInventoryCompleteAutomationDelegateWrapper.SwigDelegateGetUserInventoryCompleteAutomationDelegateWrapper_0(GetUserInventoryCompleteAutomationDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetUserInventoryCompleteAutomationDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000B76 RID: 2934 RVA: 0x00025084 File Offset: 0x00023284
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetUserInventoryCompleteAutomationDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000B77 RID: 2935 RVA: 0x00025151 File Offset: 0x00023351
	[MonoPInvokeCallback(typeof(GetUserInventoryCompleteAutomationDelegateWrapper.SwigDelegateGetUserInventoryCompleteAutomationDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetUserInventoryCompleteAutomationDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400025F RID: 607
	private HandleRef swigCPtr;

	// Token: 0x04000260 RID: 608
	protected static GetUserInventoryCompleteAutomationDelegateWrapper selfInstance;

	// Token: 0x04000261 RID: 609
	private GetUserInventoryCompleteAutomationDelegateWrapper.SwigDelegateGetUserInventoryCompleteAutomationDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000262 RID: 610
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000357 RID: 855
	// (Invoke) Token: 0x0600465E RID: 18014
	public delegate void SwigDelegateGetUserInventoryCompleteAutomationDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
