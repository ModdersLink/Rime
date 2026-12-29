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
	/// GeneratePersonalizationItemEventData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IGeneratePersonalizationItemEventData :
		IUIWidgetsGenerateContainerItemEventBaseData
	{
		/// <remarks>
		/// PersonalizationDataContext: 'PersonalizationDataContext' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IPersonalizationDataContext? PersonalizationDataContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayType: 'PersonalizationDisplayType' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: -1 in Morrison.<br/>
		/// </remarks>
		PersonalizationDisplayType DisplayType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
