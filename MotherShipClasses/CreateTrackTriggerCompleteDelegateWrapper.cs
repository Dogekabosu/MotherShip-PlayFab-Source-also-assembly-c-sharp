using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000071 RID: 113
public class CreateTrackTriggerCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600059E RID: 1438 RVA: 0x00012758 File Offset: 0x00010958
	internal CreateTrackTriggerCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateTrackTriggerCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600059F RID: 1439 RVA: 0x00012774 File Offset: 0x00010974
	internal static HandleRef getCPtr(CreateTrackTriggerCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060005A0 RID: 1440 RVA: 0x0001278B File Offset: 0x0001098B
	internal static HandleRef swigRelease(CreateTrackTriggerCompleteDelegateWrapper obj)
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

	// Token: 0x060005A1 RID: 1441 RVA: 0x000127C4 File Offset: 0x000109C4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateTrackTriggerCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060005A2 RID: 1442 RVA: 0x00012844 File Offset: 0x00010A44
	public CreateTrackTriggerCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateTrackTriggerCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060005A3 RID: 1443 RVA: 0x00012865 File Offset: 0x00010A65
	private void SwigDirectorConnect()
	{
		CreateTrackTriggerCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateTrackTriggerCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateTrackTriggerCompleteDelegateWrapper.SwigDelegateCreateTrackTriggerCompleteDelegateWrapper_0(CreateTrackTriggerCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateTrackTriggerCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060005A4 RID: 1444 RVA: 0x000128A4 File Offset: 0x00010AA4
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateTrackTriggerCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060005A5 RID: 1445 RVA: 0x00012971 File Offset: 0x00010B71
	[MonoPInvokeCallback(typeof(CreateTrackTriggerCompleteDelegateWrapper.SwigDelegateCreateTrackTriggerCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateTrackTriggerCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000119 RID: 281
	private HandleRef swigCPtr;

	// Token: 0x0400011A RID: 282
	protected static CreateTrackTriggerCompleteDelegateWrapper selfInstance;

	// Token: 0x0400011B RID: 283
	private CreateTrackTriggerCompleteDelegateWrapper.SwigDelegateCreateTrackTriggerCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400011C RID: 284
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000322 RID: 802
	// (Invoke) Token: 0x06004588 RID: 17800
	public delegate void SwigDelegateCreateTrackTriggerCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
