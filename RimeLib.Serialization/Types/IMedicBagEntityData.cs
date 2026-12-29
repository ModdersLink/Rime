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
	/// MedicBagEntityData, declared in NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12, Venice.<br/>
	/// </remarks>
	public interface IMedicBagEntityData :
		IExplosionPackEntityData
	{
		/// <remarks>
		/// Healer: 'HealerData' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// Default: { Radius: 4.0, Health: 20.0, HealingTime: 5.0, PickUpDelay: 3.0 } in NFS12, Venice.<br/>
		/// </remarks>
		IHealerData Healer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
