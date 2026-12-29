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
	/// SetupAsteroids, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ISetupAsteroids :
		IOperation
	{
		/// <remarks>
		/// Asteroids: 'AsteroidsArray[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IAsteroidsArray> Asteroids
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistImpulse: 'Distribution3D' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IDistribution3D? DistImpulse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
