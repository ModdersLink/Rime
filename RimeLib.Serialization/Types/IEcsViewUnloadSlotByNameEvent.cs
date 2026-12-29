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
	/// EcsViewUnloadSlotByNameEvent, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IEcsViewUnloadSlotByNameEvent
	{
		/// <remarks>
		/// Params: 'UnloadSlotByNameParams' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { Slot: "", View: "", Direction: 2117993826, SkipTransition: false } in FC25, FC26.<br/>
		/// </remarks>
		IUnloadSlotByNameParams Params
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
