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
	/// DistroProviderSettings, declared in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Class in Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
	/// Default of SystemSettings.Name: "Snitch.DistroProvider" in Genesis, PVZGW2, Whiteshark.<br/>
	/// Default of SystemSettings.Platform: 1 in PVZGW2, Whiteshark.<br/>
	/// </remarks>
	public interface IDistroProviderSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Url: 'CString' in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Default: "127.0.0.1:8183/api/gameserver/" in Casablanca, Walrus, "" in Excalibur, Genesis, Roboto, Talladega, "http://127.0.0.1:8183/api/gameserver/" in Incom, PVZGW2, PVZGW3, Whiteshark.<br/>
		/// </remarks>
		string Url
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapshotRefreshFrequency: 'Float32' in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Default: 10.0 in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// </remarks>
		float SnapshotRefreshFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SSL: 'Boolean' in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Default: false in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool SSL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GzipCompression: 'Boolean' in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool GzipCompression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameModeOverride: 'CString' in Excalibur, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, Roboto, Talladega.<br/>
		/// Default: "" in Excalibur, Roboto, Talladega.<br/>
		/// </remarks>
		string GameModeOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
