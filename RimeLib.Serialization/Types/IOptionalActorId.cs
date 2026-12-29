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
	/// OptionalActorId, declared in FC25.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25.<br/>
	/// </remarks>
	public interface IOptionalActorId
	{
		/// <remarks>
		/// Value: 'ActorId' in FC25.<br/>
		/// Flags: Blittable in FC25.<br/>
		/// Default: { Id: -1 } in FC25.<br/>
		/// </remarks>
		IActorId Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Engaged: 'Boolean' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: false in FC25.<br/>
		/// </remarks>
		bool Engaged
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
