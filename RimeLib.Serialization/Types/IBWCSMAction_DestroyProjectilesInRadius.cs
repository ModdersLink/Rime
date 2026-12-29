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
	/// BWCSMAction_DestroyProjectilesInRadius, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_DestroyProjectilesInRadius :
		IBWCSMAction
	{
		/// <remarks>
		/// SearchRadius: 'FloatProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatProvider? SearchRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SearchCenter: 'Vector3Provider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IVector3Provider? SearchCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Projectiles: 'BWProjectileBlueprint[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBWProjectileBlueprint?> Projectiles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
