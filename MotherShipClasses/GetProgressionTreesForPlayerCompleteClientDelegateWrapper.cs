using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000E0 RID: 224
public class GetProgressionTreesForPlayerCompleteClientDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000A32 RID: 2610 RVA: 0x00020D97 File Offset: 0x0001EF97
	internal GetProgressionTreesForPlayerCompleteClientDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetProgressionTreesForPlayerCompleteClientDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000A33 RID: 2611 RVA: 0x00020DB3 File Offset: 0x0001EFB3
	internal static HandleRef getCPtr(GetProgressionTreesForPlayerCompleteClientDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000A34 RID: 2612 RVA: 0x00020DCA File Offset: 0x0001EFCA
	internal static HandleRef swigRelease(GetProgressionTreesForPlayerCompleteClientDelegateWrapper obj)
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

	// Token: 0x06000A35 RID: 2613 RVA: 0x00020E04 File Offset: 0x0001F004
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetProgressionTreesForPlayerCompleteClientDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000A36 RID: 2614 RVA: 0x00020E84 File Offset: 0x0001F084
	public GetProgressionTreesForPlayerCompleteClientDelegateWrapper() : this(MothershipApiPINVOKE.new_GetProgressionTreesForPlayerCompleteClientDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000A37 RID: 2615 RVA: 0x00020EA5 File Offset: 0x0001F0A5
	private void SwigDirectorConnect()
	{
		GetProgressionTreesForPlayerCompleteClientDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetProgressionTreesForPlayerCompleteClientDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetProgressionTreesForPlayerCompleteClientDelegateWrapper.SwigDelegateGetProgressionTreesForPlayerCompleteClientDelegateWrapper_0(GetProgressionTreesForPlayerCompleteClientDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetProgressionTreesForPlayerCompleteClientDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000A38 RID: 2616 RVA: 0x00020EE4 File Offset: 0x0001F0E4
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetProgressionTreesForPlayerCompleteClientDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000A39 RID: 2617 RVA: 0x00020FB1 File Offset: 0x0001F1B1
	[MonoPInvokeCallback(typeof(GetProgressionTreesForPlayerCompleteClientDelegateWrapper.SwigDelegateGetProgressionTreesForPlayerCompleteClientDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetProgressionTreesForPlayerCompleteClientDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000217 RID: 535
	private HandleRef swigCPtr;

	// Token: 0x04000218 RID: 536
	protected static GetProgressionTreesForPlayerCompleteClientDelegateWrapper selfInstance;

	// Token: 0x04000219 RID: 537
	private GetProgressionTreesForPlayerCompleteClientDelegateWrapper.SwigDelegateGetProgressionTreesForPlayerCompleteClientDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400021A RID: 538
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200034B RID: 843
	// (Invoke) Token: 0x0600462E RID: 17966
	public delegate void SwigDelegateGetProgressionTreesForPlayerCompleteClientDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
