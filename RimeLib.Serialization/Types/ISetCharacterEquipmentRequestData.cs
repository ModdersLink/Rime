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
	/// SetCharacterEquipmentRequestData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface ISetCharacterEquipmentRequestData
	{
		/// <remarks>
		/// parameters: 'SetCharacterEquipmentQueryParameters' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { characterId: "" } in Contact.<br/>
		/// </remarks>
		ISetCharacterEquipmentQueryParameters parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// payload: 'LoadoutSlotCollectionDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ILoadoutSlotCollectionDto? payload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
