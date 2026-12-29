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
	/// SpeedLimitCommandEntityData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface ISpeedLimitCommandEntityData :
		IAiCommandEntityData
	{
		/// <remarks>
		/// SpeedLimit: 'Float32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 1000.0 in Genesis, 150.0 in Roboto.<br/>
		/// </remarks>
		float SpeedLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RespectPersonalityMaxSpeed: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: true in Roboto.<br/>
		/// </remarks>
		bool RespectPersonalityMaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
