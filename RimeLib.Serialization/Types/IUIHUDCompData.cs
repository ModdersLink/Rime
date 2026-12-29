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
	/// UIHUDCompData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUIHUDCompData :
		IUIComponentData
	{
		/// <remarks>
		/// QuickAccessLockData: 'UIHUDQuickAccessLockData[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IUIHUDQuickAccessLockData> QuickAccessLockData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
