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
	/// PointEnvelopeNodeConfigData, declared in Havana, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPointEnvelopeNodeConfigData :
		IAudioGraphNodeConfigData
	{
		/// <remarks>
		/// Envelope: 'MultiPointLine' in Havana, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Havana, PVZGW2, PVZGW3.<br/>
		/// Default: { Points: null } in Havana, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IMultiPointLine Envelope
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
