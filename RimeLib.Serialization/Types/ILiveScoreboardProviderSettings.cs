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
	/// LiveScoreboardProviderSettings, declared in Casablanca, Incom, PVZGW3, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Class in Incom, PVZGW3, Walrus, Whiteshark.<br/>
	/// Default of SystemSettings.Name: "Snitch.LiveScoreboardProvider" in Whiteshark.<br/>
	/// Default of SystemSettings.Platform: 1 in Whiteshark.<br/>
	/// </remarks>
	public interface ILiveScoreboardProviderSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Url: 'CString' in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// Default: "" in Casablanca, Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		string Url
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapshotRefreshFrequency: 'Float32' in Casablanca, Incom, PVZGW3, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, PVZGW3, Walrus, Whiteshark.<br/>
		/// Default: 3.0 in Casablanca, Incom, PVZGW3, Walrus, Whiteshark.<br/>
		/// </remarks>
		float SnapshotRefreshFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RolloutModulo: 'Int32' in Casablanca, Incom, PVZGW3, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, PVZGW3, Walrus, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Incom, PVZGW3, Walrus, Whiteshark.<br/>
		/// </remarks>
		int RolloutModulo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Incom, PVZGW3, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, PVZGW3, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Incom, PVZGW3, Walrus, Whiteshark.<br/>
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
		/// GzipCompression: 'Boolean' in Casablanca, Incom, PVZGW3, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, PVZGW3, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Incom, PVZGW3, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool GzipCompression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
