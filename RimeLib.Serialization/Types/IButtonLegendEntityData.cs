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
	/// ButtonLegendEntityData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IButtonLegendEntityData :
		IEntityData,
		IUIWidgetsContainerDataProviderBaseData
	{
		/// <remarks>
		/// Buttons: 'ButtonLegendRecord[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<IButtonLegendRecord?> Buttons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
