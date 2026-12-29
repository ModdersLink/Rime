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
	/// HorsePhysicsComponentData, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IHorsePhysicsComponentData :
		IVehiclePhysicsComponentData
	{
		/// <remarks>
		/// HorseMaterial: 'MaterialDecl' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Tunguska.<br/>
		/// Default: { Packed: 0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IMaterialDecl HorseMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
