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
	/// TrafficInteractableComponentData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface ITrafficInteractableComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Interactions: 'TrafficInteractions' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous in Roboto.<br/>
		/// Default: { TrafficAvoidsEntity: false, TrafficCollidesWithEntity: true } in Roboto.<br/>
		/// </remarks>
		ITrafficInteractions Interactions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsEnabled: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: true in Roboto.<br/>
		/// </remarks>
		bool IsEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
