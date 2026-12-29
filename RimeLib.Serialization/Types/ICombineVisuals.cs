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
	/// CombineVisuals, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface ICombineVisuals :
		IAsset
	{
		/// <summary>
		/// The type of CombineVisuals.FallbackSlots, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;LoadoutSlot_DBE&gt;: 'LoadoutSlot_DBE[]' from Madden25.<br/>
		/// IList&lt;LoadoutSlotEnum&gt;: 'LoadoutSlotEnum[]' from Madden26.<br/>
		/// </remarks>
		public union FallbackSlotsUnion(IList<LoadoutSlot_DBE>, IList<LoadoutSlotEnum>);

		/// <summary>
		/// The type of CombineVisuals.UniformSlots, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;LoadoutSlot_DBE&gt;: 'LoadoutSlot_DBE[]' from Madden25.<br/>
		/// IList&lt;LoadoutSlotEnum&gt;: 'LoadoutSlotEnum[]' from Madden26.<br/>
		/// </remarks>
		public union UniformSlotsUnion(IList<LoadoutSlot_DBE>, IList<LoadoutSlotEnum>);

		/// <remarks>
		/// FallbackSlots: 'LoadoutSlot_DBE[]' in Madden25, 'LoadoutSlotEnum[]' in Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		FallbackSlotsUnion FallbackSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombineName: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string CombineName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UniformSlots: 'LoadoutSlot_DBE[]' in Madden25, 'LoadoutSlotEnum[]' in Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		UniformSlotsUnion UniformSlots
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

		/// <remarks>
		/// FallbackInfo: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool FallbackInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UniformWins: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool UniformWins
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CulledRegions: 'CString[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<string> CulledRegions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutfitType: 'CharacterOutfitType_DBE' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0 in Madden26.<br/>
		/// </remarks>
		CharacterOutfitType_DBE OutfitType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
