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
	/// AutomaticDoorControlAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAutomaticDoorControlAsset :
		IDoorControlAsset
	{
		/// <remarks>
		/// Animation: 'DoorAnimation' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { InterpolationFunction: null, Duration: 0.0 } in Glacier.<br/>
		/// </remarks>
		IDoorAnimation Animation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerPreset: 'PhysicsShapePreset' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1421856946 in Glacier.<br/>
		/// </remarks>
		PhysicsShapePreset TriggerPreset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloseDelay: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float CloseDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
