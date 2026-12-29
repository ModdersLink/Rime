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
	/// UIDebugWidgetData, declared in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, Jupiter, PVZGW1, PVZGW2, Talladega, Warsaw.<br/>
	/// </remarks>
	public interface IUIDebugWidgetData :
		IUIWidgetEntityData
	{
		/// <remarks>
		/// Template: 'UIWidgetBlueprint' in PVZGW2, Talladega.<br/>
		/// Flags: none in PVZGW2, Talladega.<br/>
		/// </remarks>
		IUIWidgetBlueprint? Template
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Positions: 'Vec2[]' in PVZGW2, Talladega.<br/>
		/// Flags: none in PVZGW2, Talladega.<br/>
		/// </remarks>
		IList<IVec2> Positions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
