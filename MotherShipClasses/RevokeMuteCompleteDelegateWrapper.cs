using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200020D RID: 525
public class RevokeMuteCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600393F RID: 14655 RVA: 0x00054CFE File Offset: 0x00052EFE
	internal RevokeMuteCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RevokeMuteCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003940 RID: 14656 RVA: 0x00054D1A File Offset: 0x00052F1A
	internal static HandleRef getCPtr(RevokeMuteCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003941 RID: 14657 RVA: 0x00054D31 File Offset: 0x00052F31
	internal static HandleRef swigRelease(RevokeMuteCompleteDelegateWrapper obj)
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

	// Token: 0x06003942 RID: 14658 RVA: 0x00054D68 File Offset: 0x00052F68
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RevokeMuteCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003943 RID: 14659 RVA: 0x00054DE8 File Offset: 0x00052FE8
	public RevokeMuteCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_RevokeMuteCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003944 RID: 14660 RVA: 0x00054E09 File Offset: 0x00053009
	private void SwigDirectorConnect()
	{
		RevokeMuteCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", RevokeMuteCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new RevokeMuteCompleteDelegateWrapper.SwigDelegateRevokeMuteCompleteDelegateWrapper_0(RevokeMuteCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.RevokeMuteCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003945 RID: 14661 RVA: 0x00054E48 File Offset: 0x00053048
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(RevokeMuteCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003946 RID: 14662 RVA: 0x00054F15 File Offset: 0x00053115
	[MonoPInvokeCallback(typeof(RevokeMuteCompleteDelegateWrapper.SwigDelegateRevokeMuteCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		RevokeMuteCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040004B7 RID: 1207
	private HandleRef swigCPtr;

	// Token: 0x040004B8 RID: 1208
	protected static RevokeMuteCompleteDelegateWrapper selfInstance;

	// Token: 0x040004B9 RID: 1209
	private RevokeMuteCompleteDelegateWrapper.SwigDelegateRevokeMuteCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040004BA RID: 1210
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003B3 RID: 947
	// (Invoke) Token: 0x0600482D RID: 18477
	public delegate void SwigDelegateRevokeMuteCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
