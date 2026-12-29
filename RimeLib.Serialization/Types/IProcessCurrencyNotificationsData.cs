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
	/// ProcessCurrencyNotificationsData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IProcessCurrencyNotificationsData :
		IEntityData
	{
		/// <remarks>
		/// Adjustments: 'CurrencyAdjustments' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ICurrencyAdjustments? Adjustments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Category: 'UINotificationCategoryID' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 310691100 in Morrison.<br/>
		/// </remarks>
		UINotificationCategoryID Category
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
