using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000299 RID: 665
public class UpdateProgressionTrackCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060040BE RID: 16574 RVA: 0x000694F5 File Offset: 0x000676F5
	internal UpdateProgressionTrackCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateProgressionTrackCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060040BF RID: 16575 RVA: 0x00069511 File Offset: 0x00067711
	internal static HandleRef getCPtr(UpdateProgressionTrackCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060040C0 RID: 16576 RVA: 0x00069528 File Offset: 0x00067728
	internal static HandleRef swigRelease(UpdateProgressionTrackCompleteDelegateWrapper obj)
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

	// Token: 0x060040C1 RID: 16577 RVA: 0x00069560 File Offset: 0x00067760
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateProgressionTrackCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060040C2 RID: 16578 RVA: 0x000695E0 File Offset: 0x000677E0
	public UpdateProgressionTrackCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdateProgressionTrackCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060040C3 RID: 16579 RVA: 0x00069601 File Offset: 0x00067801
	private void SwigDirectorConnect()
	{
		UpdateProgressionTrackCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdateProgressionTrackCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdateProgressionTrackCompleteDelegateWrapper.SwigDelegateUpdateProgressionTrackCompleteDelegateWrapper_0(UpdateProgressionTrackCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdateProgressionTrackCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060040C4 RID: 16580 RVA: 0x00069640 File Offset: 0x00067840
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdateProgressionTrackCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060040C5 RID: 16581 RVA: 0x0006970D File Offset: 0x0006790D
	[MonoPInvokeCallback(typeof(UpdateProgressionTrackCompleteDelegateWrapper.SwigDelegateUpdateProgressionTrackCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdateProgressionTrackCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040005BE RID: 1470
	private HandleRef swigCPtr;

	// Token: 0x040005BF RID: 1471
	protected static UpdateProgressionTrackCompleteDelegateWrapper selfInstance;

	// Token: 0x040005C0 RID: 1472
	private UpdateProgressionTrackCompleteDelegateWrapper.SwigDelegateUpdateProgressionTrackCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040005C1 RID: 1473
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003E2 RID: 994
	// (Invoke) Token: 0x06004905 RID: 18693
	public delegate void SwigDelegateUpdateProgressionTrackCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
