using System.Runtime.InteropServices;

namespace GraphwarSFX;

public enum JNIResult
{
	OK = 0,
	ERR = -1,
	EDETACHED = -2,
	EVERSION = -3,
	ENOMEM = -4,
	EEXIST = -5,
	EINVAL = -6
}

public unsafe struct JavaVM
{
	public JNIInvokeInterface* Functions;
}
[StructLayout(LayoutKind.Sequential)]
public unsafe struct JNIEnv
{
	public void* Functions;
}

public enum JObjectRefType
{
	JNIInvalidRefType = 0,
	JNILocalRefType = 1,
	JNIGlobalRefType = 2,
	JNIWeakGlobalRefType = 3
};
[StructLayout(LayoutKind.Explicit)]
public unsafe struct JValue
{
	[FieldOffset(0)]
	public JBoolean z;
	[FieldOffset(0)]
	public JByte b;
	[FieldOffset(0)]
	public JChar c;
	[FieldOffset(0)]
	public JShort s;
	[FieldOffset(0)]
	public JInt i;
	[FieldOffset(0)]
	public JLong j;
	[FieldOffset(0)]
	public JFloat f;
	[FieldOffset(0)]
	public JDouble d;
	[FieldOffset(0)]
	public JObject l;
}
[StructLayout(LayoutKind.Sequential)]
public unsafe struct JNIInvokeInterface
{
	private void* _reserved0;
	private void* _reserved1;
	private void* _reserved2;

	public delegate* unmanaged[Stdcall]<JavaVM*, JInt> DestroyJavaVM;
	public delegate* unmanaged[Stdcall]<JavaVM*, void**, void*, JInt> AttachCurrentThread;
	public delegate* unmanaged[Stdcall]<JavaVM*, JInt> DetachCurrentThread;
	public delegate* unmanaged[Stdcall]<JavaVM*, void**, JInt, JInt> GetEnv;
	public delegate* unmanaged[Stdcall]<JavaVM*, void**, void*, JInt> AttachCurrentThreadAsDaemon;
}
