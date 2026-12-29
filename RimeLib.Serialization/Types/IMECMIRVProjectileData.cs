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
	/// MECMIRVProjectileData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMECMIRVProjectileData :
		IMIRVProjectileData
	{
		/// <remarks>
		/// CollisionPackage: 'MEImpactPackage' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEImpactPackage? CollisionPackage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetonationPackage: 'MEImpactPackage' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEImpactPackage? DetonationPackage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
