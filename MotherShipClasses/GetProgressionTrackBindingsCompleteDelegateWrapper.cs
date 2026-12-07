using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000D6 RID: 214
public class GetProgressionTrackBindingsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060009C7 RID: 2503 RVA: 0x0001F777 File Offset: 0x0001D977
	internal GetProgressionTrackBindingsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetProgressionTrackBindingsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060009C8 RID: 2504 RVA: 0x0001F793 File Offset: 0x0001D993
	internal static HandleRef getCPtr(GetProgressionTrackBindingsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060009C9 RID: 2505 RVA: 0x0001F7AA File Offset: 0x0001D9AA
	internal static HandleRef swigRelease(GetProgressionTrackBindingsCompleteDelegateWrapper obj)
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

	// Token: 0x060009CA RID: 2506 RVA: 0x0001F7E4 File Offset: 0x0001D9E4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetProgressionTrackBindingsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060009CB RID: 2507 RVA: 0x0001F864 File Offset: 0x0001DA64
	public GetProgressionTrackBindingsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_GetProgressionTrackBindingsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060009CC RID: 2508 RVA: 0x0001F885 File Offset: 0x0001DA85
	private void SwigDirectorConnect()
	{
		GetProgressionTrackBindingsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetProgressionTrackBindingsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetProgressionTrackBindingsCompleteDelegateWrapper.SwigDelegateGetProgressionTrackBindingsCompleteDelegateWrapper_0(GetProgressionTrackBindingsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetProgressionTrackBindingsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060009CD RID: 2509 RVA: 0x0001F8C4 File Offset: 0x0001DAC4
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetProgressionTrackBindingsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060009CE RID: 2510 RVA: 0x0001F991 File Offset: 0x0001DB91
	[MonoPInvokeCallback(typeof(GetProgressionTrackBindingsCompleteDelegateWrapper.SwigDelegateGetProgressionTrackBindingsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetProgressionTrackBindingsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040001FC RID: 508
	private HandleRef swigCPtr;

	// Token: 0x040001FD RID: 509
	protected static GetProgressionTrackBindingsCompleteDelegateWrapper selfInstance;

	// Token: 0x040001FE RID: 510
	private GetProgressionTrackBindingsCompleteDelegateWrapper.SwigDelegateGetProgressionTrackBindingsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040001FF RID: 511
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000346 RID: 838
	// (Invoke) Token: 0x0600461A RID: 17946
	public delegate void SwigDelegateGetProgressionTrackBindingsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
