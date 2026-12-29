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
	/// MaterialRelationTerrainDestructionData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IMaterialRelationTerrainDestructionData :
		IPhysicsPropertyRelationPropertyData
	{
		/// <remarks>
		/// DynamicDecalTemplate: 'TerrainDynamicDecalTemplateData' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ITerrainDynamicDecalTemplateData? DynamicDecalTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Width: 'Float32' in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Default: 2.0 in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		float Width
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RelativeWidthDeviation: 'Float32' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: 0.2 in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		float RelativeWidthDeviation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Depth: 'Float32' in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Default: 0.5 in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		float Depth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RelativeDepthDeviation: 'Float32' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: 0.2 in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		float RelativeDepthDeviation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicDecals: 'DynamicDecalRange' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IDynamicDecalRange? DynamicDecals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
