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
	/// MEUIButtonLegendWidgetEntityData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMEUIButtonLegendWidgetEntityData :
		IUIButtonLegendWidgetEntityData
	{
		/// <remarks>
		/// UIActionsToIntents: 'ButtonLegendActionToIntent[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IButtonLegendActionToIntent> UIActionsToIntents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
