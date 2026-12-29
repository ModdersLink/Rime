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
	/// AIEntryData, declared in Havana, MOHW, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, MOHW, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IAIEntryData :
		IGameAIEntryData
	{
		/// <summary>
		/// The type of AIEntryData.EquipmentType, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IAIVehicleBehaviourData?: 'AIVehicleBehaviourData' from Venice.<br/>
		/// </remarks>
		public union EquipmentTypeUnion(IDataContainer?, IAIVehicleBehaviourData?);

		/// <summary>
		/// The type of AIEntryData.Armament, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IArmamentData?: 'ArmamentData' from Venice.<br/>
		/// </remarks>
		public union ArmamentUnion(IDataContainer?, IArmamentData?);

		/// <summary>
		/// The type of AIEntryData.Mobility, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IMobilityData: 'MobilityData' from Venice.<br/>
		/// </remarks>
		public union MobilityUnion(IDataContainer?, IMobilityData);

		/// <remarks>
		/// EquipmentType: 'DataContainer' in MOHW, 'AIVehicleBehaviourData' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		EquipmentTypeUnion EquipmentType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Armament: 'DataContainer' in MOHW, 'ArmamentData' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		ArmamentUnion Armament
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mobility: 'DataContainer' in MOHW, 'MobilityData' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		MobilityUnion Mobility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrengthType: 'StrengthType' in MOHW, Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// Default: 0 in Venice.<br/>
		/// </remarks>
		StrengthType StrengthType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReuseTime: 'Float32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 0.0 in Venice.<br/>
		/// </remarks>
		float ReuseTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Forbidden: 'Boolean' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: false in Venice.<br/>
		/// </remarks>
		bool Forbidden
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasExposedSoldier: 'Boolean' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: false in Venice.<br/>
		/// </remarks>
		bool HasExposedSoldier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterludeOnly: 'Boolean' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: false in Venice.<br/>
		/// </remarks>
		bool InterludeOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvalidForAI: 'Boolean' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: false in Venice.<br/>
		/// </remarks>
		bool InvalidForAI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
