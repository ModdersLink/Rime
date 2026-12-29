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
	/// MECSMAction_Jump, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMECSMAction_Jump :
		IMECSMAction
	{
		/// <remarks>
		/// JumpCurve: 'VelocityCurve' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IVelocityCurve? JumpCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Impulse: 'Vector3Provider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IVector3Provider? Impulse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
