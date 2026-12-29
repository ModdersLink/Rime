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
	/// TerrainAndWaterLevelChannelsAsset, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ITerrainAndWaterLevelChannelsAsset :
		IAsset
	{
		/// <summary>
		/// The type of TerrainAndWaterLevelChannelsAsset.DistanceToTerrain, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicFloatChannelData?: 'MotionMachinePublicFloatChannelData' from Glacier.<br/>
		/// ICharacterStatePublicFloatChannelData?: 'CharacterStatePublicFloatChannelData' from Kingston.<br/>
		/// </remarks>
		public union DistanceToTerrainUnion(IMotionMachinePublicFloatChannelData?, ICharacterStatePublicFloatChannelData?);

		/// <summary>
		/// The type of TerrainAndWaterLevelChannelsAsset.WaterLevel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicFloatChannelData?: 'MotionMachinePublicFloatChannelData' from Glacier.<br/>
		/// ICharacterStatePublicFloatChannelData?: 'CharacterStatePublicFloatChannelData' from Kingston.<br/>
		/// </remarks>
		public union WaterLevelUnion(IMotionMachinePublicFloatChannelData?, ICharacterStatePublicFloatChannelData?);

		/// <summary>
		/// The type of TerrainAndWaterLevelChannelsAsset.DistanceToTerrainOrWater, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicFloatChannelData?: 'MotionMachinePublicFloatChannelData' from Glacier.<br/>
		/// ICharacterStatePublicFloatChannelData?: 'CharacterStatePublicFloatChannelData' from Kingston.<br/>
		/// </remarks>
		public union DistanceToTerrainOrWaterUnion(IMotionMachinePublicFloatChannelData?, ICharacterStatePublicFloatChannelData?);

		/// <summary>
		/// The type of TerrainAndWaterLevelChannelsAsset.DistanceToWater, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicFloatChannelData?: 'MotionMachinePublicFloatChannelData' from Glacier.<br/>
		/// ICharacterStatePublicFloatChannelData?: 'CharacterStatePublicFloatChannelData' from Kingston.<br/>
		/// </remarks>
		public union DistanceToWaterUnion(IMotionMachinePublicFloatChannelData?, ICharacterStatePublicFloatChannelData?);

		/// <summary>
		/// The type of TerrainAndWaterLevelChannelsAsset.TerrainLevel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicFloatChannelData?: 'MotionMachinePublicFloatChannelData' from Glacier.<br/>
		/// ICharacterStatePublicFloatChannelData?: 'CharacterStatePublicFloatChannelData' from Kingston.<br/>
		/// </remarks>
		public union TerrainLevelUnion(IMotionMachinePublicFloatChannelData?, ICharacterStatePublicFloatChannelData?);

		/// <remarks>
		/// DistanceToTerrain: 'MotionMachinePublicFloatChannelData' in Glacier, 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		DistanceToTerrainUnion DistanceToTerrain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaterLevel: 'MotionMachinePublicFloatChannelData' in Glacier, 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		WaterLevelUnion WaterLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToTerrainOrWater: 'MotionMachinePublicFloatChannelData' in Glacier, 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		DistanceToTerrainOrWaterUnion DistanceToTerrainOrWater
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToWater: 'MotionMachinePublicFloatChannelData' in Glacier, 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		DistanceToWaterUnion DistanceToWater
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainLevel: 'MotionMachinePublicFloatChannelData' in Glacier, 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		TerrainLevelUnion TerrainLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
