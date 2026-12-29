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
	/// TetherVolumeEntityData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// Default of TriggerEntityData.RunOnce: false in DAI.<br/>
	/// </remarks>
	public interface ITetherVolumeEntityData :
		IAreaTriggerBaseData
	{
		/// <remarks>
		/// RestrictsPerception: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool RestrictsPerception
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
