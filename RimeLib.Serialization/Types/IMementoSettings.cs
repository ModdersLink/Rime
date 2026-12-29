///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// MementoSettings, declared in Casablanca, Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Walrus, Whiteshark.<br/>
	/// Default of SystemSettings.Name: "MementoSettings" in Whiteshark.<br/>
	/// Default of SystemSettings.Platform: 1 in Whiteshark.<br/>
	/// </remarks>
	public interface IMementoSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Url: 'CString' in Casablanca.<br/>
		/// Flags: LayoutImmutable in Casablanca.<br/>
		/// Default: "" in Casablanca.<br/>
		/// </remarks>
		string Url
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SSL: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool SSL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GzipCompression: 'Boolean' in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool GzipCompression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
