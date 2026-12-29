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
	/// StringToItemConversionMap, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IStringToItemConversionMap
	{
		/// <summary>
		/// The type of StringToItemConversionMap.LoadoutSlot, which differs between games.
		/// </summary>
		/// <remarks>
		/// LoadoutSlot_DBE: 'LoadoutSlot_DBE' from Madden25.<br/>
		/// LoadoutSlotEnum: 'LoadoutSlotEnum' from Madden26.<br/>
		/// </remarks>
		public union LoadoutSlotUnion(LoadoutSlot_DBE, LoadoutSlotEnum);

		/// <remarks>
		/// ConvertToAsset: 'FootballCharacterItemBase' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFootballCharacterItemBase? ConvertToAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConvertFromAssetName: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string ConvertFromAssetName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadoutSlot: 'LoadoutSlot_DBE' in Madden25, 'LoadoutSlotEnum' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		LoadoutSlotUnion LoadoutSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
