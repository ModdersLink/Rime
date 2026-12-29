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
	/// VeniceGameplayLevelDescriptionComponent, declared in Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Glacier, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IVeniceGameplayLevelDescriptionComponent :
		ILevelDescriptionComponent
	{
		/// <summary>
		/// The type of VeniceGameplayLevelDescriptionComponent.DefaultTeam1Faction, which differs between games.
		/// </summary>
		/// <remarks>
		/// BFFactionId: 'BFFactionId' from Casablanca, Tunguska.<br/>
		/// int: 'Int32' from Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		public union DefaultTeam1FactionUnion(BFFactionId, int);

		/// <summary>
		/// The type of VeniceGameplayLevelDescriptionComponent.DefaultTeam2Faction, which differs between games.
		/// </summary>
		/// <remarks>
		/// BFFactionId: 'BFFactionId' from Casablanca, Tunguska.<br/>
		/// int: 'Int32' from Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		public union DefaultTeam2FactionUnion(BFFactionId, int);

		/// <summary>
		/// The type of VeniceGameplayLevelDescriptionComponent.DefaultTeam3Faction, which differs between games.
		/// </summary>
		/// <remarks>
		/// BFFactionId: 'BFFactionId' from Casablanca, Tunguska.<br/>
		/// int: 'Int32' from Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		public union DefaultTeam3FactionUnion(BFFactionId, int);

		/// <summary>
		/// The type of VeniceGameplayLevelDescriptionComponent.DefaultTeam4Faction, which differs between games.
		/// </summary>
		/// <remarks>
		/// BFFactionId: 'BFFactionId' from Casablanca, Tunguska.<br/>
		/// int: 'Int32' from Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		public union DefaultTeam4FactionUnion(BFFactionId, int);

		/// <remarks>
		/// VehicleObjectVariationUnlockGuid: 'Guid' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		Guid VehicleObjectVariationUnlockGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllTeamsFaction: 'BFFactionId' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		BFFactionId AllTeamsFaction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultTeam1Faction: 'BFFactionId' in Casablanca, Tunguska, 'Int32' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		DefaultTeam1FactionUnion DefaultTeam1Faction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultTeam2Faction: 'BFFactionId' in Casablanca, Tunguska, 'Int32' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Tunguska, 1 in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		DefaultTeam2FactionUnion DefaultTeam2Faction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultTeam3Faction: 'BFFactionId' in Casablanca, Tunguska, 'Int32' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		DefaultTeam3FactionUnion DefaultTeam3Faction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultTeam4Faction: 'BFFactionId' in Casablanca, Tunguska, 'Int32' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Tunguska, 1 in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		DefaultTeam4FactionUnion DefaultTeam4Faction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultTeam5Faction: 'BFFactionId' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		BFFactionId DefaultTeam5Faction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultTeam6Faction: 'BFFactionId' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		BFFactionId DefaultTeam6Faction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EpisodeIndex: 'UInt32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		uint EpisodeIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowParachuteFromMobileSpawnpoint: 'Boolean' in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool AllowParachuteFromMobileSpawnpoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdaptiveCamoColor1: 'Vec4' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IVec4 AdaptiveCamoColor1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdaptiveCamoColor2: 'Vec4' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IVec4 AdaptiveCamoColor2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdaptiveCamoColor3: 'Vec4' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IVec4 AdaptiveCamoColor3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdaptiveCamoColor4: 'Vec4' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IVec4 AdaptiveCamoColor4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
