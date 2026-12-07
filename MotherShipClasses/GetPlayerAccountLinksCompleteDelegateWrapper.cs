using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000D1 RID: 209
public class GetPlayerAccountLinksCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000991 RID: 2449 RVA: 0x0001ECE3 File Offset: 0x0001CEE3
	internal GetPlayerAccountLinksCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetPlayerAccountLinksCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000992 RID: 2450 RVA: 0x0001ECFF File Offset: 0x0001CEFF
	internal static HandleRef getCPtr(GetPlayerAccountLinksCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000993 RID: 2451 RVA: 0x0001ED16 File Offset: 0x0001CF16
	internal static HandleRef swigRelease(GetPlayerAccountLinksCompleteDelegateWrapper obj)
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

	// Token: 0x06000994 RID: 2452 RVA: 0x0001ED50 File Offset: 0x0001CF50
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetPlayerAccountLinksCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000995 RID: 2453 RVA: 0x0001EDD0 File Offset: 0x0001CFD0
	public GetPlayerAccountLinksCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_GetPlayerAccountLinksCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000996 RID: 2454 RVA: 0x0001EDF1 File Offset: 0x0001CFF1
	private void SwigDirectorConnect()
	{
		GetPlayerAccountLinksCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetPlayerAccountLinksCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetPlayerAccountLinksCompleteDelegateWrapper.SwigDelegateGetPlayerAccountLinksCompleteDelegateWrapper_0(GetPlayerAccountLinksCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetPlayerAccountLinksCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000997 RID: 2455 RVA: 0x0001EE30 File Offset: 0x0001D030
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetPlayerAccountLinksCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000998 RID: 2456 RVA: 0x0001EEFD File Offset: 0x0001D0FD
	[MonoPInvokeCallback(typeof(GetPlayerAccountLinksCompleteDelegateWrapper.SwigDelegateGetPlayerAccountLinksCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetPlayerAccountLinksCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040001F0 RID: 496
	private HandleRef swigCPtr;

	// Token: 0x040001F1 RID: 497
	protected static GetPlayerAccountLinksCompleteDelegateWrapper selfInstance;

	// Token: 0x040001F2 RID: 498
	private GetPlayerAccountLinksCompleteDelegateWrapper.SwigDelegateGetPlayerAccountLinksCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040001F3 RID: 499
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000344 RID: 836
	// (Invoke) Token: 0x06004612 RID: 17938
	public delegate void SwigDelegateGetPlayerAccountLinksCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
