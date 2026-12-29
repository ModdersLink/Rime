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
	/// SectorJamActionData, declared in PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, Tunguska, Warsaw.<br/>
	/// Default of CommanderActionBaseData.ActionType: 1 in PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ISectorJamActionData :
		ICommanderActionBaseData
	{
		/// <remarks>
		/// JamRadius: 'Float32' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 50.0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float JamRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamagePulseFrequency: 'Float32' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 1.0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float DamagePulseFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EMPDamagePerSecond: 'Float32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 1000.0 in PVZGW1.<br/>
		/// </remarks>
		float EMPDamagePerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EMPDronePrefabBlueprint: 'PrefabBlueprint' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IPrefabBlueprint? EMPDronePrefabBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EMPGunshipDamagePerSecond: 'Float32' in Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska, Warsaw.<br/>
		/// Default: 1000.0 in Tunguska, Warsaw.<br/>
		/// </remarks>
		float EMPGunshipDamagePerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EMPTomahawkDamagePerSecond: 'Float32' in Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska, Warsaw.<br/>
		/// Default: 1000.0 in Tunguska, Warsaw.<br/>
		/// </remarks>
		float EMPTomahawkDamagePerSecond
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
