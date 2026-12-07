using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000DA RID: 218
public class GetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060009F1 RID: 2545 RVA: 0x00020048 File Offset: 0x0001E248
	internal GetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060009F2 RID: 2546 RVA: 0x00020064 File Offset: 0x0001E264
	internal static HandleRef getCPtr(GetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060009F3 RID: 2547 RVA: 0x0002007B File Offset: 0x0001E27B
	internal static HandleRef swigRelease(GetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper obj)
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

	// Token: 0x060009F4 RID: 2548 RVA: 0x000200B4 File Offset: 0x0001E2B4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060009F5 RID: 2549 RVA: 0x00020134 File Offset: 0x0001E334
	public GetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper() : this(MothershipApiPINVOKE.new_GetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060009F6 RID: 2550 RVA: 0x00020155 File Offset: 0x0001E355
	private void SwigDirectorConnect()
	{
		GetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper.SwigDelegateGetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper_0(GetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060009F7 RID: 2551 RVA: 0x00020194 File Offset: 0x0001E394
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060009F8 RID: 2552 RVA: 0x00020261 File Offset: 0x0001E461
	[MonoPInvokeCallback(typeof(GetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper.SwigDelegateGetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000207 RID: 519
	private HandleRef swigCPtr;

	// Token: 0x04000208 RID: 520
	protected static GetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper selfInstance;

	// Token: 0x04000209 RID: 521
	private GetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper.SwigDelegateGetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400020A RID: 522
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000348 RID: 840
	// (Invoke) Token: 0x06004622 RID: 17954
	public delegate void SwigDelegateGetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
