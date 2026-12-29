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
	/// BWSMAction_CameraShake, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IBWSMAction_CameraShake :
		IMECSMClientAction
	{
		/// <remarks>
		/// Shake: 'ShakeData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IShakeData? Shake
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPlayerOnly: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool LocalPlayerOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
