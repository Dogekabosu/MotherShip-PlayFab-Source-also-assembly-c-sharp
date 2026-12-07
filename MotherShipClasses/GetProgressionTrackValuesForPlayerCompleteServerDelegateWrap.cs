using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000DB RID: 219
public class GetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060009FA RID: 2554 RVA: 0x000202CC File Offset: 0x0001E4CC
	internal GetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060009FB RID: 2555 RVA: 0x000202E8 File Offset: 0x0001E4E8
	internal static HandleRef getCPtr(GetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060009FC RID: 2556 RVA: 0x000202FF File Offset: 0x0001E4FF
	internal static HandleRef swigRelease(GetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper obj)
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

	// Token: 0x060009FD RID: 2557 RVA: 0x00020338 File Offset: 0x0001E538
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060009FE RID: 2558 RVA: 0x000203B8 File Offset: 0x0001E5B8
	public GetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_GetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060009FF RID: 2559 RVA: 0x000203D9 File Offset: 0x0001E5D9
	private void SwigDirectorConnect()
	{
		GetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper.SwigDelegateGetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper_0(GetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000A00 RID: 2560 RVA: 0x00020418 File Offset: 0x0001E618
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000A01 RID: 2561 RVA: 0x000204E5 File Offset: 0x0001E6E5
	[MonoPInvokeCallback(typeof(GetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper.SwigDelegateGetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400020B RID: 523
	private HandleRef swigCPtr;

	// Token: 0x0400020C RID: 524
	protected static GetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper selfInstance;

	// Token: 0x0400020D RID: 525
	private GetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper.SwigDelegateGetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400020E RID: 526
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000349 RID: 841
	// (Invoke) Token: 0x06004626 RID: 17958
	public delegate void SwigDelegateGetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
