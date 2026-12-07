using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200005D RID: 93
public class CreateProgressionTreeTrackCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060004DA RID: 1242 RVA: 0x0001005E File Offset: 0x0000E25E
	internal CreateProgressionTreeTrackCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateProgressionTreeTrackCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060004DB RID: 1243 RVA: 0x0001007A File Offset: 0x0000E27A
	internal static HandleRef getCPtr(CreateProgressionTreeTrackCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060004DC RID: 1244 RVA: 0x00010091 File Offset: 0x0000E291
	internal static HandleRef swigRelease(CreateProgressionTreeTrackCompleteDelegateWrapper obj)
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

	// Token: 0x060004DD RID: 1245 RVA: 0x000100C8 File Offset: 0x0000E2C8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateProgressionTreeTrackCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060004DE RID: 1246 RVA: 0x00010148 File Offset: 0x0000E348
	public CreateProgressionTreeTrackCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateProgressionTreeTrackCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060004DF RID: 1247 RVA: 0x00010169 File Offset: 0x0000E369
	private void SwigDirectorConnect()
	{
		CreateProgressionTreeTrackCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateProgressionTreeTrackCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateProgressionTreeTrackCompleteDelegateWrapper.SwigDelegateCreateProgressionTreeTrackCompleteDelegateWrapper_0(CreateProgressionTreeTrackCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateProgressionTreeTrackCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060004E0 RID: 1248 RVA: 0x000101A8 File Offset: 0x0000E3A8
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateProgressionTreeTrackCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060004E1 RID: 1249 RVA: 0x00010275 File Offset: 0x0000E475
	[MonoPInvokeCallback(typeof(CreateProgressionTreeTrackCompleteDelegateWrapper.SwigDelegateCreateProgressionTreeTrackCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateProgressionTreeTrackCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040000F0 RID: 240
	private HandleRef swigCPtr;

	// Token: 0x040000F1 RID: 241
	protected static CreateProgressionTreeTrackCompleteDelegateWrapper selfInstance;

	// Token: 0x040000F2 RID: 242
	private CreateProgressionTreeTrackCompleteDelegateWrapper.SwigDelegateCreateProgressionTreeTrackCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040000F3 RID: 243
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200031B RID: 795
	// (Invoke) Token: 0x0600456C RID: 17772
	public delegate void SwigDelegateCreateProgressionTreeTrackCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
