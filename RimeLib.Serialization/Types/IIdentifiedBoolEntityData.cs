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
	/// IdentifiedBoolEntityData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IIdentifiedBoolEntityData :
		IEntityData,
		IParticipantSetEntityData
	{
		/// <summary>
		/// The type of IdentifiedBoolEntityData.BoolIdentifier, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIdentifiedBoolAsset?: 'IdentifiedBoolAsset' from Genesis.<br/>
		/// IGameplayTag?: 'GameplayTag' from Roboto.<br/>
		/// </remarks>
		public union BoolIdentifierUnion(IIdentifiedBoolAsset?, IGameplayTag?);

		/// <remarks>
		/// BoolIdentifier: 'IdentifiedBoolAsset' in Genesis, 'GameplayTag' in Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		BoolIdentifierUnion BoolIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
