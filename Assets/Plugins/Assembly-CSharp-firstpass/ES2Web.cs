using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using System.Buffers;using System.Text;using MoodkieSecurity;
public class ES2Web
{
	public enum HashType
	{
		MD5 = 0,
		None = 1
	}

	[CompilerGenerated]
	private sealed class _003CDelete_003Ed__51 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ES2Web _003C_003E4__this;

		object IEnumerator<object>.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		object IEnumerator.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		[DebuggerHidden]
		public _003CDelete_003Ed__51(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CDownload_003Ed__50 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ES2Web _003C_003E4__this;

		object IEnumerator<object>.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		object IEnumerator.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		[DebuggerHidden]
		public _003CDownload_003Ed__50(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CDownloadFilenames_003Ed__48 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ES2Web _003C_003E4__this;

		object IEnumerator<object>.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		object IEnumerator.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		[DebuggerHidden]
		public _003CDownloadFilenames_003Ed__48(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CUpload_003Ed__18<T> : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ES2Web _003C_003E4__this;

		public T param;

		private ES2Writer _003Cwriter_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CUpload_003Ed__18(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CUpload_003Ed__19<T> : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ES2Web _003C_003E4__this;

		public T[] param;

		private ES2Writer _003Cwriter_003E5__2;

		object IEnumerator<object>.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		object IEnumerator.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		[DebuggerHidden]
		public _003CUpload_003Ed__19(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CUpload_003Ed__20<T> : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ES2Web _003C_003E4__this;

		public T[,] param;

		private ES2Writer _003Cwriter_003E5__2;

		object IEnumerator<object>.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		object IEnumerator.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		[DebuggerHidden]
		public _003CUpload_003Ed__20(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CUpload_003Ed__21<T> : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ES2Web _003C_003E4__this;

		public T[,,] param;

		private ES2Writer _003Cwriter_003E5__2;

		object IEnumerator<object>.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		object IEnumerator.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		[DebuggerHidden]
		public _003CUpload_003Ed__21(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CUpload_003Ed__22<TKey, TValue> : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ES2Web _003C_003E4__this;

		public Dictionary<TKey, TValue> param;

		private ES2Writer _003Cwriter_003E5__2;

		object IEnumerator<object>.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		object IEnumerator.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		[DebuggerHidden]
		public _003CUpload_003Ed__22(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CUpload_003Ed__23<T> : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ES2Web _003C_003E4__this;

		public List<T> param;

		private ES2Writer _003Cwriter_003E5__2;

		object IEnumerator<object>.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		object IEnumerator.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		[DebuggerHidden]
		public _003CUpload_003Ed__23(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CUpload_003Ed__24<T> : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ES2Web _003C_003E4__this;

		public HashSet<T> param;

		private ES2Writer _003Cwriter_003E5__2;

		object IEnumerator<object>.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		object IEnumerator.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		[DebuggerHidden]
		public _003CUpload_003Ed__24(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CUpload_003Ed__25<T> : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ES2Web _003C_003E4__this;

		public Queue<T> param;

		private ES2Writer _003Cwriter_003E5__2;

		object IEnumerator<object>.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		object IEnumerator.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		[DebuggerHidden]
		public _003CUpload_003Ed__25(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CUpload_003Ed__26<T> : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ES2Web _003C_003E4__this;

		public Stack<T> param;

		private ES2Writer _003Cwriter_003E5__2;

		object IEnumerator<object>.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		object IEnumerator.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		[DebuggerHidden]
		public _003CUpload_003Ed__26(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CUploadFile_003Ed__30 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ES2Web _003C_003E4__this;

		public string file;

		object IEnumerator<object>.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		object IEnumerator.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		[DebuggerHidden]
		public _003CUploadFile_003Ed__30(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CUploadImage_003Ed__29 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ES2Web _003C_003E4__this;

		public Texture2D tex;

		object IEnumerator<object>.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		object IEnumerator.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		[DebuggerHidden]
		public _003CUploadImage_003Ed__29(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CUploadRaw_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ES2Web _003C_003E4__this;

		public byte[] data;

		object IEnumerator<object>.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		object IEnumerator.Current
{			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
}
		[DebuggerHidden]
		public _003CUploadRaw_003Ed__28(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public bool isDone;

	public bool isError;

	public string error;

	public string errorCode;

	public HashType hashType;

	public ES2Settings settings;

	public WWW www;

	public byte[] data 	{
		get
		{
			if (www != null)
			{
				return www.bytes;
			}
			return (byte[])(object)new NullReferenceException();
		}
	}

	public string text 	{
		get
		{
			if (www != null)
			{
				return www.text;
			}
			return (string)(object)new NullReferenceException();
		}
	}

	public float progress 	{
		get
		{
			return www.progress;
		}
	}

	public float uploadProgress 	{
		get
		{
			return www.uploadProgress;
		}
	}

	public ES2Web(string identifier)
	{
	}

	public ES2Web(string identifier, ES2Settings settings)
	{
	}

	[IteratorStateMachine(typeof(_003CUpload_003Ed__18<>))]
	public IEnumerator Upload<T>(T param)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CUpload_003Ed__19<>))]
	public IEnumerator Upload<T>(T[] param)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CUpload_003Ed__20<>))]
	public IEnumerator Upload<T>(T[,] param)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CUpload_003Ed__21<>))]
	public IEnumerator Upload<T>(T[,,] param)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CUpload_003Ed__22<, >))]
	public IEnumerator Upload<TKey, TValue>(Dictionary<TKey, TValue> param)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CUpload_003Ed__23<>))]
	public IEnumerator Upload<T>(List<T> param)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CUpload_003Ed__24<>))]
	public IEnumerator Upload<T>(HashSet<T> param)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CUpload_003Ed__25<>))]
	public IEnumerator Upload<T>(Queue<T> param)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CUpload_003Ed__26<>))]
	public IEnumerator Upload<T>(Stack<T> param)
	{
		return null;
	}

	public IEnumerator UploadRaw(string data)
	{
		Encoding uTF = Encoding.UTF8;
		if (uTF != null)
		{
			byte[] bytes = uTF.GetBytes(data);
			return UploadRaw(bytes);
		}
		return (IEnumerator)new NullReferenceException();
	}

	[IteratorStateMachine(typeof(_003CUploadRaw_003Ed__28))]
	public IEnumerator UploadRaw(byte[] data)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CUploadImage_003Ed__29))]
	public IEnumerator UploadImage(Texture2D tex)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CUploadFile_003Ed__30))]
	public IEnumerator UploadFile(string file)
	{
		return null;
	}

	public Texture2D LoadImage()
	{
		CheckWWWUsage();
		CheckDownloadUsage();
		if (www != null)
		{
			byte[] bytes = www.bytes;
			return ES2.LoadImage(bytes);
		}
		return (Texture2D)(object)new NullReferenceException();
	}

	public byte[] LoadRaw()
	{
		CheckWWWUsage();
		CheckDownloadUsage();
		if (www != null)
		{
			return www.bytes;
		}
		return (byte[])(object)new NullReferenceException();
	}

	public T Load<T>(string tag)
	{
		return default;
	}

	public void Load<T>(string tag, T c) where T : class
	{
	}

	public T[] LoadArray<T>(string tag)
	{
		return null;
	}

	public void LoadArray<T>(string tag, T[] c) where T : class
	{
	}

	public T[,] Load2DArray<T>(string tag)
	{
		return null;
	}

	public T[,,] Load3DArray<T>(string tag)
	{
		return null;
	}

	public Dictionary<TKey, TValue> LoadDictionary<TKey, TValue>(string tag)
	{
		return null;
	}

	public List<T> LoadList<T>(string tag)
	{
		return null;
	}

	public HashSet<T> LoadHashSet<T>(string tag)
	{
		return null;
	}

	public Queue<T> LoadQueue<T>(string tag)
	{
		return null;
	}

	public Stack<T> LoadStack<T>(string tag)
	{
		return null;
	}

	public void SaveToFile(string identifier)
	{
		ES2.Delete(identifier);
		byte[] bytes = www.bytes;
		ES2.SaveRaw(bytes, identifier);
	}

	public void SaveToFile(string identifier, ES2Settings settings)
	{
		ES2.Delete(identifier);
		byte[] bytes = www.bytes;
		ES2Settings eS2Settings = settings.Clone(identifier);
		ES2.SaveRaw(bytes, identifier, eS2Settings);
	}

	public void AppendToFile(string identifier)
	{
		byte[] bytes = www.bytes;
		ES2.AppendRaw(bytes, identifier);
	}

	public void AppendToFile(string identifier, ES2Settings settings)
	{
		byte[] bytes = www.bytes;
		ES2Settings eS2Settings = settings.Clone(identifier);
		ES2.AppendRaw(bytes, identifier, eS2Settings);
	}

	[IteratorStateMachine(typeof(_003CDownloadFilenames_003Ed__48))]
	public IEnumerator DownloadFilenames()
	{
		return null;
	}

	public string[] GetFilenames()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CDownload_003Ed__50))]
	public IEnumerator Download()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CDelete_003Ed__51))]
	public IEnumerator Delete()
	{
		return null;
	}

	private WWWForm CreateUploadForm(byte[] data)
	{
		return null;
	}

	private WWWForm CreateDownloadForm()
	{
		return null;
	}

	private WWWForm CreateGetFilesForm()
	{
		return null;
	}

	private void CheckWWWUsage()
	{
	}

	private void CheckDownloadUsage()
	{
	}

	private bool getError()
	{
		return false;
	}

	private WWWForm CreateForm()
	{
		return null;
	}

	private static string StringToMD5(string str)
	{
		return null;
	}
}
