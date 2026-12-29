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
	/// ZoneStreamerQueryEntityData, declared in Casablanca, Excalibur, Genesis, Pamplona, Roboto, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Excalibur, Genesis, Pamplona, Roboto, Tunguska.<br/>
	/// Default of ZoneStreamerLogicEntityData.Realm: 1 in Pamplona.<br/>
	/// </remarks>
	public interface IZoneStreamerQueryEntityData :
		IZoneStreamerLogicEntityData
	{
		/// <remarks>
		/// FocusPoint: 'LinearTransform' in Casablanca, Excalibur, Genesis, Pamplona, Roboto, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Excalibur, Genesis, Pamplona, Roboto, Tunguska.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Excalibur, Genesis, Pamplona, Roboto, Tunguska.<br/>
		/// </remarks>
		ILinearTransform FocusPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mode: 'ZoneStreamerQueryEntityMode' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: 0 in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		ZoneStreamerQueryEntityMode Mode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeNeighbours: 'Boolean' in Casablanca, Excalibur, Genesis, Pamplona, Roboto, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Genesis, Pamplona, Roboto, Tunguska.<br/>
		/// Default: true in Casablanca, Excalibur, Genesis, Pamplona, Roboto, Tunguska.<br/>
		/// </remarks>
		bool IncludeNeighbours
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaitForEntityCreation: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: true in Excalibur, Roboto.<br/>
		/// </remarks>
		bool WaitForEntityCreation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
