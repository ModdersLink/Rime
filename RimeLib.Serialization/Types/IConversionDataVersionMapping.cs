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
	/// ConversionDataVersionMapping, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IConversionDataVersionMapping
	{
		/// <remarks>
		/// ItemConversionMap: 'ItemConversion' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { StringToStringMapping: null, ItemToItemMapping: null, StringToItemMapping: null } in Madden25, Madden26.<br/>
		/// </remarks>
		IItemConversion ItemConversionMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotConversionMap: 'SlotConversion' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { InvalidSlots: null, ValidSlots: null } in Madden25, Madden26.<br/>
		/// </remarks>
		ISlotConversion SlotConversionMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PaletteConversionMap: 'PaletteConversion' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { Mapping: null } in Madden25, Madden26.<br/>
		/// </remarks>
		IPaletteConversion PaletteConversionMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendConversionMap: 'BlendConversion' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { BlendConversionMapping: null } in Madden25, Madden26.<br/>
		/// </remarks>
		IBlendConversion BlendConversionMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformConversionMap: 'TransformConversion' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { TransformMapping: null } in Madden25, Madden26.<br/>
		/// </remarks>
		ITransformConversion TransformConversionMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MappingVersion: 'FootballCharacterVersionInfo' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFootballCharacterVersionInfo? MappingVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamFaction: 'TeamFaction_DBE' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		TeamFaction_DBE TeamFaction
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
