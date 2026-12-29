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
	/// StatsDProviderSettings, declared in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Class in Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
	/// Default of SystemSettings.Name: "Snitch.StatsDProvider" in Genesis, PVZGW2, Whiteshark.<br/>
	/// Default of SystemSettings.Platform: 1 in PVZGW2, Whiteshark.<br/>
	/// </remarks>
	public interface IStatsDProviderSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Url: 'CString' in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Default: "127.0.0.1:8125" in Casablanca, Incom, PVZGW2, PVZGW3, Walrus, Whiteshark, "" in Excalibur, Genesis, Roboto, Talladega.<br/>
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
		/// Default: true in Casablanca, Excalibur, Genesis, Incom, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalTags: 'CString' in Excalibur, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, Roboto, Talladega.<br/>
		/// Default: "" in Excalibur, Roboto, Talladega.<br/>
		/// </remarks>
		string AdditionalTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReportIndividualClientFps: 'Boolean' in Excalibur, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto, Talladega.<br/>
		/// Default: false in Excalibur, Roboto, Talladega.<br/>
		/// </remarks>
		bool ReportIndividualClientFps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeyConflictDetection: 'Boolean' in Excalibur, Genesis, PVZGW2, Roboto, Talladega, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, PVZGW2, Roboto, Talladega, Whiteshark.<br/>
		/// Default: true in Excalibur, Genesis, PVZGW2, Roboto, Talladega, Whiteshark.<br/>
		/// </remarks>
		bool KeyConflictDetection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
