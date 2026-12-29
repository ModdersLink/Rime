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
	/// BT_Wait, declared in Contact, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IBT_Wait :
		IBTTaskFunc
	{
		/// <remarks>
		/// WaitTime: 'FloatProvider' in Contact, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Contact, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IFloatProvider? WaitTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaitForever: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: false in PVZGW2.<br/>
		/// </remarks>
		bool WaitForever
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
