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
	/// AISystemAsset, declared in MOHW, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, Venice.<br/>
	/// </remarks>
	public interface IAISystemAsset :
		IGameAISystem
	{
		/// <summary>
		/// The type of AISystemAsset.Behaviours, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IAIVehicleTypes?: 'AIVehicleTypes' from Venice.<br/>
		/// </remarks>
		public union BehavioursUnion(IDataContainer?, IAIVehicleTypes?);

		/// <summary>
		/// The type of AISystemAsset.Orders, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IOrderSettings?: 'OrderSettings' from Venice.<br/>
		/// </remarks>
		public union OrdersUnion(IDataContainer?, IOrderSettings?);

		/// <summary>
		/// The type of AISystemAsset.Settings, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IAISettingsData?: 'AISettingsData' from Venice.<br/>
		/// </remarks>
		public union SettingsUnion(IDataContainer?, IAISettingsData?);

		/// <remarks>
		/// Behaviours: 'DataContainer' in MOHW, 'AIVehicleTypes' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		BehavioursUnion Behaviours
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Orders: 'DataContainer' in MOHW, 'OrderSettings' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		OrdersUnion Orders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Settings: 'DataContainer' in MOHW, 'AISettingsData' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		SettingsUnion Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
