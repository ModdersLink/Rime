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
	/// BFAISettingsData, declared in MOHW, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, Venice.<br/>
	/// </remarks>
	public interface IBFAISettingsData :
		IAISettingsData
	{
		/// <summary>
		/// The type of BFAISettingsData.MovementConstants, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IMovementConstantData?: 'MovementConstantData' from Venice.<br/>
		/// </remarks>
		public union MovementConstantsUnion(IDataContainer?, IMovementConstantData?);

		/// <summary>
		/// The type of BFAISettingsData.TurretControlConstants, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ITurretControlConstantData?: 'TurretControlConstantData' from Venice.<br/>
		/// </remarks>
		public union TurretControlConstantsUnion(IDataContainer?, ITurretControlConstantData?);

		/// <summary>
		/// The type of BFAISettingsData.SearchAndDestroyConstants, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ISearchAndDestroyConstantData?: 'SearchAndDestroyConstantData' from Venice.<br/>
		/// </remarks>
		public union SearchAndDestroyConstantsUnion(IDataContainer?, ISearchAndDestroyConstantData?);

		/// <summary>
		/// The type of BFAISettingsData.FollowConstants, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IFollowConstantData?: 'FollowConstantData' from Venice.<br/>
		/// </remarks>
		public union FollowConstantsUnion(IDataContainer?, IFollowConstantData?);

		/// <summary>
		/// The type of BFAISettingsData.CombatConstants, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ICombatConstantData?: 'CombatConstantData' from Venice.<br/>
		/// </remarks>
		public union CombatConstantsUnion(IDataContainer?, ICombatConstantData?);

		/// <remarks>
		/// MovementConstants: 'DataContainer' in MOHW, 'MovementConstantData' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		MovementConstantsUnion MovementConstants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurretControlConstants: 'DataContainer' in MOHW, 'TurretControlConstantData' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		TurretControlConstantsUnion TurretControlConstants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SearchAndDestroyConstants: 'DataContainer' in MOHW, 'SearchAndDestroyConstantData' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		SearchAndDestroyConstantsUnion SearchAndDestroyConstants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowConstants: 'DataContainer' in MOHW, 'FollowConstantData' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		FollowConstantsUnion FollowConstants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatConstants: 'DataContainer' in MOHW, 'CombatConstantData' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		CombatConstantsUnion CombatConstants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
