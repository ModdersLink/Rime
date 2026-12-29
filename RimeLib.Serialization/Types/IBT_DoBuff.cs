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
	/// BT_DoBuff, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// </remarks>
	public interface IBT_DoBuff :
		IBTTaskFunc
	{
		/// <remarks>
		/// Action: 'EBTAction' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0 in PVZGW1.<br/>
		/// </remarks>
		EBTAction Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Buff: 'BuffData' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IBuffData? Buff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
