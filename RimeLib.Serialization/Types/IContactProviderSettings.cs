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
	/// ContactProviderSettings, declared in Casablanca, Excalibur, Incom, PVZGW2, PVZGW3, Talladega, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Class in Excalibur, Incom, PVZGW2, PVZGW3, Talladega, Walrus, Whiteshark.<br/>
	/// Default of SystemSettings.Name: "Snitch.ContactProvider" in PVZGW2, Whiteshark.<br/>
	/// Default of SystemSettings.Platform: 1 in PVZGW2, Whiteshark.<br/>
	/// </remarks>
	public interface IContactProviderSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Url: 'CString' in Casablanca, Excalibur, Incom, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Excalibur, Incom, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Default: "" in Casablanca, Excalibur, Incom, PVZGW3, Talladega, Walrus, "metrics" in PVZGW2.<br/>
		/// </remarks>
		string Url
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapshotRefreshFrequency: 'Float32' in Casablanca, Excalibur, Incom, PVZGW2, PVZGW3, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Incom, PVZGW2, PVZGW3, Talladega, Walrus, Whiteshark.<br/>
		/// Default: 10.0 in Casablanca, Excalibur, Incom, PVZGW2, PVZGW3, Talladega, Walrus, Whiteshark.<br/>
		/// </remarks>
		float SnapshotRefreshFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Excalibur, Incom, PVZGW2, PVZGW3, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Incom, PVZGW2, PVZGW3, Talladega, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Excalibur, Incom, PVZGW2, PVZGW3, Talladega, Walrus, Whiteshark.<br/>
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

		/// <remarks>
		/// GzipCompression: 'Boolean' in Casablanca, Excalibur, Incom, PVZGW2, PVZGW3, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Incom, PVZGW2, PVZGW3, Talladega, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Excalibur, Incom, PVZGW2, PVZGW3, Talladega, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool GzipCompression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeyConflictDetection: 'Boolean' in Excalibur, PVZGW2, Talladega, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, PVZGW2, Talladega, Whiteshark.<br/>
		/// Default: true in Excalibur, PVZGW2, Talladega, Whiteshark.<br/>
		/// </remarks>
		bool KeyConflictDetection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
