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
	/// LogTransmitterProviderSettings, declared in Casablanca, Incom, PVZGW2, PVZGW3, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Class in Incom, PVZGW2, PVZGW3, Walrus, Whiteshark.<br/>
	/// Default of SystemSettings.Name: "Snitch.LogTransmitterProvider" in PVZGW2, Whiteshark.<br/>
	/// Default of SystemSettings.Platform: 1 in PVZGW2, Whiteshark.<br/>
	/// </remarks>
	public interface ILogTransmitterProviderSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Url: 'CString' in Casablanca, Incom, PVZGW2, PVZGW3, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Incom, PVZGW2, PVZGW3, Walrus.<br/>
		/// Default: "" in Casablanca, Incom, PVZGW3, Walrus, "logfile" in PVZGW2.<br/>
		/// </remarks>
		string Url
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Incom, PVZGW2, PVZGW3, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, PVZGW2, PVZGW3, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Incom, PVZGW2, PVZGW3, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SSL: 'Boolean' in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Default: true in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool SSL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
