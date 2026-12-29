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
	/// AIDirectiveData, declared in PVZGW1, Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, Pamplona.<br/>
	/// </remarks>
	public interface IAIDirectiveData :
		IEntityData
	{
		/// <remarks>
		/// Priority: 'DirectivePriority' in PVZGW1, Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Pamplona.<br/>
		/// Default: 0 in PVZGW1, 1 in Pamplona.<br/>
		/// </remarks>
		DirectivePriority Priority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
