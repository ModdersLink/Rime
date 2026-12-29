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
	/// WSTelemetrySettings, declared in Incom, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Whiteshark.<br/>
	/// Default of SystemSettings.Name: "WSTelemetry" in Whiteshark.<br/>
	/// </remarks>
	public interface IWSTelemetrySettings :
		ISystemSettings
	{
		/// <remarks>
		/// DataMajorVersion: 'UInt32' in Incom, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Whiteshark.<br/>
		/// Default: 1 in Incom, Whiteshark.<br/>
		/// </remarks>
		uint DataMajorVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlazeMetricValues: 'CString[]' in Incom, Whiteshark.<br/>
		/// Flags: none in Incom, Whiteshark.<br/>
		/// </remarks>
		IList<string> BlazeMetricValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataMinorVersion: 'UInt32' in Incom, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Whiteshark.<br/>
		/// Default: 0 in Incom, Whiteshark.<br/>
		/// </remarks>
		uint DataMinorVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientFileVariationCount: 'UInt32' in Incom, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Whiteshark.<br/>
		/// Default: 10 in Incom, Whiteshark.<br/>
		/// </remarks>
		uint ClientFileVariationCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientTelemetryUpdateInterval: 'Float32' in Incom, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Whiteshark.<br/>
		/// Default: 1.0 in Incom, Whiteshark.<br/>
		/// </remarks>
		float ClientTelemetryUpdateInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerbosityLevel: 'Int32' in Incom, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Whiteshark.<br/>
		/// Default: -1 in Incom, Whiteshark.<br/>
		/// </remarks>
		int VerbosityLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableClientTelemetry: 'Boolean' in Incom, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Whiteshark.<br/>
		/// Default: true in Incom, Whiteshark.<br/>
		/// </remarks>
		bool EnableClientTelemetry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableServerTelemetry: 'Boolean' in Incom, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Whiteshark.<br/>
		/// Default: true in Incom, Whiteshark.<br/>
		/// </remarks>
		bool EnableServerTelemetry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientOutputFile: 'Boolean' in Incom, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Whiteshark.<br/>
		/// Default: false in Incom, Whiteshark.<br/>
		/// </remarks>
		bool ClientOutputFile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackedPlayerLicenses: 'CString[]' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IList<string> TrackedPlayerLicenses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
