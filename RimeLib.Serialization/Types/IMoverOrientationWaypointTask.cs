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
	/// MoverOrientationWaypointTask, declared in Beyond, Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact.<br/>
	/// </remarks>
	public interface IMoverOrientationWaypointTask :
		IWaypointTask
	{
		/// <remarks>
		/// OrientationMode: 'MoverOrientationMode' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		MoverOrientationMode OrientationMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoverOrientation: 'MovementBehaviorOrientationType' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1 in Contact.<br/>
		/// </remarks>
		MovementBehaviorOrientationType MoverOrientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
