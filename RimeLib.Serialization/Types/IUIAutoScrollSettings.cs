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
	/// UIAutoScrollSettings, declared in Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Warsaw.<br/>
	/// </remarks>
	public interface IUIAutoScrollSettings :
		IDataContainer
	{
		/// <remarks>
		/// AutoScrollSettings: 'UIAutoScrollTextSettings' in Warsaw.<br/>
		/// Flags: Blittable in Warsaw.<br/>
		/// Default: { NoScrollWaitTime: 1.0, FullyScrolledWaitTime: 0.5, MaxScrollTime: 2.0, PixelsPerSecond: 0.2, ScrollbackMultiplier: 0.5 } in Warsaw.<br/>
		/// </remarks>
		IUIAutoScrollTextSettings AutoScrollSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
