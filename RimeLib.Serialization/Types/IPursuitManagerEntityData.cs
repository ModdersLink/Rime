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
	/// PursuitManagerEntityData, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface IPursuitManagerEntityData :
		IGameModeLauncherEntityData
	{
		/// <remarks>
		/// GameVarPursuitStartReason: 'CString' in Genesis.<br/>
		/// Flags: LayoutImmutable in Genesis.<br/>
		/// Default: "PURSUIT_START_REASON" in Genesis.<br/>
		/// </remarks>
		string GameVarPursuitStartReason
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleVsVehicleCollisionLerp: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> VehicleVsVehicleCollisionLerp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
