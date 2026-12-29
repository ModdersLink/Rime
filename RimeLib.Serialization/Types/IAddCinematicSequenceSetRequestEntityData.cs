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
	/// AddCinematicSequenceSetRequestEntityData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IAddCinematicSequenceSetRequestEntityData :
		IEntityData
	{
		/// <remarks>
		/// SetRequestData: 'CinematicSequenceSetRequestData' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { RequestBlockingSetting: 1, SetForRequest: 0, RequestType: 9 } in FC26.<br/>
		/// </remarks>
		ICinematicSequenceSetRequestData SetRequestData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideRequestBlockingSetting: 'SetRequestBlockingSetting' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		SetRequestBlockingSetting OverrideRequestBlockingSetting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
