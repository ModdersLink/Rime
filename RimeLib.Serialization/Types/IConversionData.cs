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
	/// ConversionData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IConversionData
	{
		/// <remarks>
		/// DevelopmentLineMapping: 'ConversionDataVersionMapping' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { ItemConversionMap: { StringToStringMapping: null, ItemToItemMapping: null, StringToItemMapping: null }, SlotConversionMap: { InvalidSlots: null, ValidSlots: null }, PaletteConversionMap: { Mapping: null }, BlendConversionMap: { BlendConversionMapping: null }, TransformConversionMap: { TransformMapping: null }, MappingVersion: null, TeamFaction: 0, CharacterType: 0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IConversionDataVersionMapping DevelopmentLineMapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConversionDataMapping: 'ConversionDataVersionMapping[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IConversionDataVersionMapping> ConversionDataMapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
