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
	/// SwarmShadowAppearanceItem, declared in FC25, FC26, Glacier, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Glacier, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface ISwarmShadowAppearanceItem
	{
		/// <remarks>
		/// OutfitSlotName: 'CString' in FC25, FC26, Glacier, Madden25, Madden26, Talladega.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, Talladega, none in FC26, Glacier, Madden26.<br/>
		/// Default: "" in FC25, FC26, Glacier, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		string OutfitSlotName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Part: 'SwarmAppearanceItemAsset' in FC25, FC26, Glacier, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		ISwarmAppearanceItemAsset? Part
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
