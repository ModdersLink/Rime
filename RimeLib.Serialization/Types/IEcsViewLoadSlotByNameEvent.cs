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
	/// EcsViewLoadSlotByNameEvent, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IEcsViewLoadSlotByNameEvent
	{
		/// <remarks>
		/// Params: 'LoadSlotByNameParams' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { Slot: "", View: "", Db: "", Direction: 2117993826, SkipTransition: false } in FC25, FC26.<br/>
		/// </remarks>
		ILoadSlotByNameParams Params
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
