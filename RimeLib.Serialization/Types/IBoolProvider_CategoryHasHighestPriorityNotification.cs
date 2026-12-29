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
	/// BoolProvider_CategoryHasHighestPriorityNotification, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IBoolProvider_CategoryHasHighestPriorityNotification :
		IBoolProvider
	{
		/// <remarks>
		/// CategoriesToCheck: 'UINotificationCategoryID[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<UINotificationCategoryID> CategoriesToCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategoryWithHighestPriorityNotification: 'UINotificationCategoryID' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 310691100 in Beyond.<br/>
		/// </remarks>
		UINotificationCategoryID CategoryWithHighestPriorityNotification
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
