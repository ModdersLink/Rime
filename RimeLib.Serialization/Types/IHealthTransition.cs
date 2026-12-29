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
	/// HealthTransition, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IHealthTransition :
		IGameObjectData
	{
		/// <remarks>
		/// PartState: 'PartState' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IPartState? PartState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthTransitionValue: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 100 in Contact.<br/>
		/// </remarks>
		uint HealthTransitionValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Objects: 'GameObjectData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IGameObjectData?> Objects
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
