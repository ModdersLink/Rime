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
	/// BFUIGetUnlockSlotData, declared in Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Tunguska.<br/>
	/// </remarks>
	public interface IBFUIGetUnlockSlotData :
		IEntityData
	{
		/// <remarks>
		/// Loadout: 'BFUILoadoutData' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IBFUILoadoutData? Loadout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Unlock: 'BFUIUnlockObject' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IBFUIUnlockObject? Unlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutomaticUpdateOnUnlockChange: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: false in Tunguska.<br/>
		/// </remarks>
		bool AutomaticUpdateOnUnlockChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
