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
	/// AIVehicleTypes, declared in Havana, MOHW, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, MOHW, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IAIVehicleTypes :
		IAsset
	{
		/// <summary>
		/// The type of AIVehicleTypes.VehicleTypes, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// IList&lt;IAIVehicleBehaviourData?&gt;: 'AIVehicleBehaviourData[]' from Venice.<br/>
		/// </remarks>
		public union VehicleTypesUnion(IList<IDataContainer?>, IList<IAIVehicleBehaviourData?>);

		/// <summary>
		/// The type of AIVehicleTypes.Goals, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// IList&lt;IBehaviourData?&gt;: 'BehaviourData[]' from Venice.<br/>
		/// </remarks>
		public union GoalsUnion(IList<IDataContainer?>, IList<IBehaviourData?>);

		/// <summary>
		/// The type of AIVehicleTypes.Intents, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// IList&lt;IBehaviourData?&gt;: 'BehaviourData[]' from Venice.<br/>
		/// </remarks>
		public union IntentsUnion(IList<IDataContainer?>, IList<IBehaviourData?>);

		/// <remarks>
		/// VehicleTypes: 'DataContainer[]' in MOHW, 'AIVehicleBehaviourData[]' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		VehicleTypesUnion VehicleTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Goals: 'DataContainer[]' in MOHW, 'BehaviourData[]' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		GoalsUnion Goals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Intents: 'DataContainer[]' in MOHW, 'BehaviourData[]' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		IntentsUnion Intents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
