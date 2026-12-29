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
	/// SystemJumpDestinationLocatorEntityData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ISystemJumpDestinationLocatorEntityData :
		ISystemDestinationLocatorEntityData
	{
		/// <remarks>
		/// JumpToSystem: 'SystemData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ISystemData? JumpToSystem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FuelCost: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1 in Contact.<br/>
		/// </remarks>
		int FuelCost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
