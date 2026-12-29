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
	/// HealthTransitionSet, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IHealthTransitionSet :
		IGameObjectData
	{
		/// <remarks>
		/// Part: 'PartData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IPartData? Part
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthTransitions: 'HealthTransition[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IHealthTransition?> HealthTransitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Health: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 100 in Contact.<br/>
		/// </remarks>
		uint Health
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
