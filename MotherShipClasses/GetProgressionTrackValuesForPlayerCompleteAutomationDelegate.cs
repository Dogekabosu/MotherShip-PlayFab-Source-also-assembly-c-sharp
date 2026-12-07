using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000D9 RID: 217
public class GetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060009E8 RID: 2536 RVA: 0x0001FDC4 File Offset: 0x0001DFC4
	internal GetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060009E9 RID: 2537 RVA: 0x0001FDE0 File Offset: 0x0001DFE0
	internal static HandleRef getCPtr(GetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060009EA RID: 2538 RVA: 0x0001FDF7 File Offset: 0x0001DFF7
	internal static HandleRef swigRelease(GetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper obj)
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

	// Token: 0x060009EB RID: 2539 RVA: 0x0001FE30 File Offset: 0x0001E030
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060009EC RID: 2540 RVA: 0x0001FEB0 File Offset: 0x0001E0B0
	public GetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper() : this(MothershipApiPINVOKE.new_GetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060009ED RID: 2541 RVA: 0x0001FED1 File Offset: 0x0001E0D1
	private void SwigDirectorConnect()
	{
		GetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper.SwigDelegateGetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper_0(GetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060009EE RID: 2542 RVA: 0x0001FF10 File Offset: 0x0001E110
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060009EF RID: 2543 RVA: 0x0001FFDD File Offset: 0x0001E1DD
	[MonoPInvokeCallback(typeof(GetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper.SwigDelegateGetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000203 RID: 515
	private HandleRef swigCPtr;

	// Token: 0x04000204 RID: 516
	protected static GetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper selfInstance;

	// Token: 0x04000205 RID: 517
	private GetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper.SwigDelegateGetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000206 RID: 518
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000347 RID: 839
	// (Invoke) Token: 0x0600461E RID: 17950
	public delegate void SwigDelegateGetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
