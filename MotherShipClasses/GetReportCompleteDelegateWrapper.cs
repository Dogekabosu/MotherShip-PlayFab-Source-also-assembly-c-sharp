using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000E4 RID: 228
public class GetReportCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000A5C RID: 2652 RVA: 0x00021668 File Offset: 0x0001F868
	internal GetReportCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetReportCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000A5D RID: 2653 RVA: 0x00021684 File Offset: 0x0001F884
	internal static HandleRef getCPtr(GetReportCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000A5E RID: 2654 RVA: 0x0002169B File Offset: 0x0001F89B
	internal static HandleRef swigRelease(GetReportCompleteDelegateWrapper obj)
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

	// Token: 0x06000A5F RID: 2655 RVA: 0x000216D4 File Offset: 0x0001F8D4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetReportCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000A60 RID: 2656 RVA: 0x00021754 File Offset: 0x0001F954
	public GetReportCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_GetReportCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000A61 RID: 2657 RVA: 0x00021775 File Offset: 0x0001F975
	private void SwigDirectorConnect()
	{
		GetReportCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetReportCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetReportCompleteDelegateWrapper.SwigDelegateGetReportCompleteDelegateWrapper_0(GetReportCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetReportCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000A62 RID: 2658 RVA: 0x000217B4 File Offset: 0x0001F9B4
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetReportCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000A63 RID: 2659 RVA: 0x00021881 File Offset: 0x0001FA81
	[MonoPInvokeCallback(typeof(GetReportCompleteDelegateWrapper.SwigDelegateGetReportCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetReportCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000222 RID: 546
	private HandleRef swigCPtr;

	// Token: 0x04000223 RID: 547
	protected static GetReportCompleteDelegateWrapper selfInstance;

	// Token: 0x04000224 RID: 548
	private GetReportCompleteDelegateWrapper.SwigDelegateGetReportCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000225 RID: 549
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200034D RID: 845
	// (Invoke) Token: 0x06004636 RID: 17974
	public delegate void SwigDelegateGetReportCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
