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
	/// UniformPropCreationData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IUniformPropCreationData :
		IAsset
	{
		/// <summary>
		/// The type of UniformPropCreationData.SlotsToKeep, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;LoadoutSlot_DBE&gt;: 'LoadoutSlot_DBE[]' from Madden25.<br/>
		/// IList&lt;LoadoutSlotEnum&gt;: 'LoadoutSlotEnum[]' from Madden26.<br/>
		/// </remarks>
		public union SlotsToKeepUnion(IList<LoadoutSlot_DBE>, IList<LoadoutSlotEnum>);

		/// <remarks>
		/// PropVisuals: 'CharacterVisuals' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		ICharacterVisuals? PropVisuals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotsToKeep: 'LoadoutSlot_DBE[]' in Madden25, 'LoadoutSlotEnum[]' in Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		SlotsToKeepUnion SlotsToKeep
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterId: 'UInt32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		uint CharacterId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterKind: 'CharacterKind_DBE' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		CharacterKind_DBE CharacterKind
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterType: 'CharacterType_DBE' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		CharacterType_DBE CharacterType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
