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
	/// HeroMenuItemLockEntry, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI.<br/>
	/// </remarks>
	public interface IHeroMenuItemLockEntry
	{
		/// <remarks>
		/// Reason: 'MenuItemLock' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		MenuItemLock Reason
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Text: 'LocalizedStringReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { StringId: 0 } in DAI.<br/>
		/// </remarks>
		ILocalizedStringReference Text
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlotFlag: 'PlotFlagReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } in DAI.<br/>
		/// </remarks>
		IPlotFlagReference PlotFlag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
