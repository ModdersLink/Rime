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
	/// SectorScanActionData, declared in PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ISectorScanActionData :
		ICommanderActionBaseData
	{
		/// <remarks>
		/// ScanFrequency: 'Float32' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 2.0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float ScanFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScanRadius: 'Float32' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 50.0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float ScanRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UAVDronePrefabBlueprint: 'PrefabBlueprint' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IPrefabBlueprint? UAVDronePrefabBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrefabSpawnHeightOffset: 'Float32' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: 0.0 in Warsaw.<br/>
		/// </remarks>
		float PrefabSpawnHeightOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
