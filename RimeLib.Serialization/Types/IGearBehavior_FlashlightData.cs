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
	/// GearBehavior_FlashlightData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IGearBehavior_FlashlightData :
		IGearBehaviorData
	{
		/// <remarks>
		/// Lights: 'FlashlightAttachmentData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IFlashlightAttachmentData> Lights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
