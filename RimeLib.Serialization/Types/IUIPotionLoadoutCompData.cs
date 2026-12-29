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
	/// UIPotionLoadoutCompData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUIPotionLoadoutCompData :
		IUITacticalMenuCompBaseData
	{
		/// <remarks>
		/// HerbCostString: 'LocalizedStringReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { StringId: 0 } in DAI.<br/>
		/// </remarks>
		ILocalizedStringReference HerbCostString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisabledPotionPopupDurationSec: 'Float64' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 2.0 in DAI.<br/>
		/// </remarks>
		double DisabledPotionPopupDurationSec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
