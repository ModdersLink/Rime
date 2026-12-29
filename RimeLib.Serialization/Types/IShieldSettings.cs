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
	/// ShieldSettings, declared in Incom, Tunguska, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Tunguska, Whiteshark.<br/>
	/// Default of SystemSettings.Name: "Shield" in Tunguska, Whiteshark.<br/>
	/// </remarks>
	public interface IShieldSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Enabled: 'Boolean' in Incom, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Whiteshark.<br/>
		/// Default: false in Incom, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillSwitched: 'Boolean' in Incom, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Whiteshark.<br/>
		/// Default: false in Incom, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool KillSwitched
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackendProtocol: 'CString' in Whiteshark.<br/>
		/// Flags: LayoutImmutable in Whiteshark.<br/>
		/// Default: "https" in Whiteshark.<br/>
		/// </remarks>
		string BackendProtocol
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackendUrl: 'CString' in Whiteshark.<br/>
		/// Flags: LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		string BackendUrl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackendPort: 'UInt32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		uint BackendPort
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
