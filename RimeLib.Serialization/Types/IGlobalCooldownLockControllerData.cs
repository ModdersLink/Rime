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
	/// GlobalCooldownLockControllerData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IGlobalCooldownLockControllerData :
		IEntityData
	{
		/// <remarks>
		/// AssignedGroup: 'CooldownGroup' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ICooldownGroup? AssignedGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CooldownGroups: 'CooldownAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ICooldownAsset? CooldownGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockDelay: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 10.0 in Morrison.<br/>
		/// </remarks>
		float UnlockDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventGroup: 'Int32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: -1 in Morrison.<br/>
		/// </remarks>
		int EventGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
