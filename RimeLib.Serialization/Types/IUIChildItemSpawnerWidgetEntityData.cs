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
	/// UIChildItemSpawnerWidgetEntityData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IUIChildItemSpawnerWidgetEntityData :
		IUIWidgetEntityData
	{
		/// <remarks>
		/// ChildItemBlueprint: 'UIWidgetBlueprint' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IUIWidgetBlueprint? ChildItemBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemInitEventName: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "onCreate" in Contact.<br/>
		/// </remarks>
		string ItemInitEventName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
