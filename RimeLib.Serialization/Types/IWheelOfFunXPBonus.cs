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
	/// WheelOfFunXPBonus, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IWheelOfFunXPBonus :
		IWheelOfFunBonus
	{
		/// <remarks>
		/// Bonus: 'XPBonus' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IXPBonus? Bonus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
