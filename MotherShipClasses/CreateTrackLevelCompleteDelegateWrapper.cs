using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200006F RID: 111
public class CreateTrackLevelCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000585 RID: 1413 RVA: 0x000122A6 File Offset: 0x000104A6
	internal CreateTrackLevelCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateTrackLevelCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000586 RID: 1414 RVA: 0x000122C2 File Offset: 0x000104C2
	internal static HandleRef getCPtr(CreateTrackLevelCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000587 RID: 1415 RVA: 0x000122D9 File Offset: 0x000104D9
	internal static HandleRef swigRelease(CreateTrackLevelCompleteDelegateWrapper obj)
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

	// Token: 0x06000588 RID: 1416 RVA: 0x00012310 File Offset: 0x00010510
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateTrackLevelCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000589 RID: 1417 RVA: 0x00012390 File Offset: 0x00010590
	public CreateTrackLevelCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateTrackLevelCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600058A RID: 1418 RVA: 0x000123B1 File Offset: 0x000105B1
	private void SwigDirectorConnect()
	{
		CreateTrackLevelCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateTrackLevelCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateTrackLevelCompleteDelegateWrapper.SwigDelegateCreateTrackLevelCompleteDelegateWrapper_0(CreateTrackLevelCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateTrackLevelCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600058B RID: 1419 RVA: 0x000123F0 File Offset: 0x000105F0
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateTrackLevelCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600058C RID: 1420 RVA: 0x000124BD File Offset: 0x000106BD
	[MonoPInvokeCallback(typeof(CreateTrackLevelCompleteDelegateWrapper.SwigDelegateCreateTrackLevelCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateTrackLevelCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000114 RID: 276
	private HandleRef swigCPtr;

	// Token: 0x04000115 RID: 277
	protected static CreateTrackLevelCompleteDelegateWrapper selfInstance;

	// Token: 0x04000116 RID: 278
	private CreateTrackLevelCompleteDelegateWrapper.SwigDelegateCreateTrackLevelCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000117 RID: 279
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000321 RID: 801
	// (Invoke) Token: 0x06004584 RID: 17796
	public delegate void SwigDelegateCreateTrackLevelCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
