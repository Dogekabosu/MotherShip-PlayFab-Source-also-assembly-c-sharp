using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200010B RID: 267
public class IncrementProgressionTrackForPlayerCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000C3E RID: 3134 RVA: 0x000272AF File Offset: 0x000254AF
	internal IncrementProgressionTrackForPlayerCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.IncrementProgressionTrackForPlayerCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000C3F RID: 3135 RVA: 0x000272CB File Offset: 0x000254CB
	internal static HandleRef getCPtr(IncrementProgressionTrackForPlayerCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000C40 RID: 3136 RVA: 0x000272E2 File Offset: 0x000254E2
	internal static HandleRef swigRelease(IncrementProgressionTrackForPlayerCompleteServerDelegateWrapper obj)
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

	// Token: 0x06000C41 RID: 3137 RVA: 0x0002731C File Offset: 0x0002551C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_IncrementProgressionTrackForPlayerCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000C42 RID: 3138 RVA: 0x0002739C File Offset: 0x0002559C
	public IncrementProgressionTrackForPlayerCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_IncrementProgressionTrackForPlayerCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000C43 RID: 3139 RVA: 0x000273BD File Offset: 0x000255BD
	private void SwigDirectorConnect()
	{
		IncrementProgressionTrackForPlayerCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", IncrementProgressionTrackForPlayerCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new IncrementProgressionTrackForPlayerCompleteServerDelegateWrapper.SwigDelegateIncrementProgressionTrackForPlayerCompleteServerDelegateWrapper_0(IncrementProgressionTrackForPlayerCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.IncrementProgressionTrackForPlayerCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000C44 RID: 3140 RVA: 0x000273FC File Offset: 0x000255FC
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(IncrementProgressionTrackForPlayerCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000C45 RID: 3141 RVA: 0x000274C9 File Offset: 0x000256C9
	[MonoPInvokeCallback(typeof(IncrementProgressionTrackForPlayerCompleteServerDelegateWrapper.SwigDelegateIncrementProgressionTrackForPlayerCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		IncrementProgressionTrackForPlayerCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000276 RID: 630
	private HandleRef swigCPtr;

	// Token: 0x04000277 RID: 631
	protected static IncrementProgressionTrackForPlayerCompleteServerDelegateWrapper selfInstance;

	// Token: 0x04000278 RID: 632
	private IncrementProgressionTrackForPlayerCompleteServerDelegateWrapper.SwigDelegateIncrementProgressionTrackForPlayerCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000279 RID: 633
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200035D RID: 861
	// (Invoke) Token: 0x0600467C RID: 18044
	public delegate void SwigDelegateIncrementProgressionTrackForPlayerCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
