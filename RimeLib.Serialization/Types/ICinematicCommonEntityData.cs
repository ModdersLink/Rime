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
	/// CinematicCommonEntityData, declared in FC25, FC26, Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Havana.<br/>
	/// </remarks>
	public interface ICinematicCommonEntityData :
		IEntityData
	{
		/// <remarks>
		/// Instance: 'CinematicInstance' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICinematicInstance? Instance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstanceHash: 'UInt32' in FC25, FC26, Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Havana, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26, Havana.<br/>
		/// </remarks>
		uint InstanceHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
